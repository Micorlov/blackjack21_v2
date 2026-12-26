using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Core;
using Blackjack.Game.Services;
using Firebase.Extensions;
using Firebase.Firestore;

namespace Blackjack.Game.Firebase
{
    public sealed partial class FirebaseSocialService : ILiveRooms
    {
        private async System.Threading.Tasks.Task DeleteIncludingRooms(string uid,
            Func<Transaction,System.Threading.Tasks.Task> remove)
        {
            var mine = await _db.Collection("liveRooms").WhereArrayContains("seats",uid).GetSnapshotAsync(Source.Server);
            await _db.RunTransactionAsync(tx =>
            {
                foreach (var doc in mine.Documents) tx.Delete(doc.Reference);
                return remove(tx);
            });
        }

        private static LiveRoom ReadRoom(DocumentSnapshot doc)
        {
            if (!doc.Exists) return null;
            return new LiveRoom
            {
                Created = doc.GetValue<Timestamp>("created").ToDateTime(),
                Since = doc.GetValue<Timestamp>("since").ToDateTime(),
                Hands = doc.GetValue<int>("hands"),
                Started = doc.GetValue<bool>("started"),
                Seats = doc.GetValue<string[]>("seats"),
                Moves = doc.GetValue<Dictionary<string,string>>("moves"),
                Past = doc.GetValue<List<Dictionary<string,string>>>("past")
            };
        }

        public IDisposable ListenRoom(string code, Action<LiveRoom> receive, Action unavailable)
        {
            var uid = Uid;
            var listener = _db.Collection("liveRooms").Document(code).Listen(MetadataChanges.Include, doc =>
            {
                if (uid != Uid || doc.Metadata.HasPendingWrites) return;
                if (doc.Metadata.IsFromCache) { unavailable(); return; }
                receive(ReadRoom(doc));
            });
            listener.ListenerTask.ContinueWithOnMainThread(t =>
            {
                if (uid == Uid && t.IsFaulted) unavailable();
            });
            return listener;
        }

        // Every retry rereads the room. Parallel moves by different seats merge, stale taps do not replay.
        public void ChangeRoom(string code, LiveRoom seen, LiveAction action, char move, Action<bool> done)
        {
            var uid = Uid;
            if (uid == null) { done(false); return; }
            var doc = _db.Collection("liveRooms").Document(code);
            if (action == LiveAction.Move)
            {
                // The server checks the round timestamp and prefix. Independent field paths let
                // four simultaneous moves land without competing read-modify-write transactions.
                var run = seen?.Append(uid, move);
                if (run == null) { done(false); return; }
                doc.UpdateAsync(new Dictionary<FieldPath,object>
                {
                    [new FieldPath("moves",uid)] = run,
                    [new FieldPath("forRound")] = Timestamp.FromDateTime(seen.Since)
                }).ContinueWithOnMainThread(t => done(t.IsCompletedSuccessfully && Uid == uid));
                return;
            }
            _db.RunTransactionAsync(async tx =>
            {
                var room = ReadRoom(await tx.GetSnapshotAsync(doc));
                if (uid != Uid || room?.Created != seen?.Created || room?.Index != seen?.Index ||
                    room?.Started != seen?.Started || room?.Run(uid) != seen?.Run(uid))
                    throw new InvalidOperationException("Room changed");
                var values = new Dictionary<string, object>();
                switch (action)
                {
                    case LiveAction.Duel:
                    case LiveAction.Tournament:
                        values["hands"] = action == LiveAction.Duel ? 1 : 5;
                        values["created"] = values["since"] = FieldValue.ServerTimestamp;
                        values["seats"] = new[] { uid };
                        values["started"] = false;
                        values["moves"] = new Dictionary<string,string>();
                        values["past"] = new List<Dictionary<string,string>>();
                        break;
                    case LiveAction.Join:
                        values["seats"] = room.Seats.Append(uid).ToArray();
                        break;
                    case LiveAction.Leave:
                        values["seats"] = room.Seats.Where(id => id != uid).ToArray();
                        break;
                    case LiveAction.Start:
                        values["started"] = true;
                        values["since"] = FieldValue.ServerTimestamp;
                        break;
                    case LiveAction.Advance:
                        room.Past.Add(room.Moves);
                        values["past"] = room.Past;
                        values["moves"] = new Dictionary<string,string>();
                        values["since"] = FieldValue.ServerTimestamp;
                        break;
                    case LiveAction.Close:
                        tx.Delete(doc);
                        return;
                    default: throw new ArgumentException(nameof(action));
                }
                if (action == LiveAction.Duel || action == LiveAction.Tournament) tx.Set(doc, values);
                else tx.Update(doc, values);
            }).ContinueWithOnMainThread(t => done(t.IsCompletedSuccessfully && Uid == uid));
        }
    }
}
