using System;
using System.Collections.Generic;
using System.Linq;
using Blackjack.Game.Services;
using Firebase.Extensions;
using Firebase.Firestore;

namespace Blackjack.Game.Firebase
{
    public sealed partial class FirebaseSocialService
    {
        public void SaveClub(string json, Action<bool> done)
        {
            var uid = Uid;
            if (!IsGoogleLinked || uid == null) { done(false); return; }
            _db.Collection("clubBackups").Document(uid).SetAsync(new Dictionary<string,object>
            {
                ["save"] = json, ["at"] = FieldValue.ServerTimestamp
            }).ContinueWithOnMainThread(t => done(t.IsCompletedSuccessfully && uid == Uid));
        }

        public void ReadClub(Action<string,DateTime> done)
        {
            var uid = Uid;
            if (!IsGoogleLinked || uid == null) { done(null,default); return; }
            _db.Collection("clubBackups").Document(uid).GetSnapshotAsync(Source.Server).ContinueWithOnMainThread(t =>
            {
                if (!t.IsCompletedSuccessfully || uid != Uid) { done(null,default); return; }
                if (!t.Result.Exists) { done("",default); return; }
                done(t.Result.GetValue<string>("save"),t.Result.GetValue<Timestamp>("at").ToDateTime());
            });
        }

        public void OpenTable(string group,string guest,int seed,Action<bool> done)
        {
            var uid = Uid;
            if (uid == null) { done(false); return; }
            _db.Collection("privateTables").Document(uid).SetAsync(new Dictionary<string,object>
            {
                ["guest"] = guest, ["group"] = group, ["seed"] = seed, ["a"] = "", ["b"] = "",
                ["joined"] = false, ["at"] = FieldValue.ServerTimestamp
            }).ContinueWithOnMainThread(t => done(t.IsCompletedSuccessfully && Uid == uid));
        }

        sealed class TableListeners : IDisposable
        {
            public IDisposable Hosted, Joined;
            public void Dispose() { Hosted?.Dispose(); Joined?.Dispose(); }
        }

        public IDisposable WatchTables(Action<LiveMatch[]> onChange)
        {
            var uid = Uid;
            var stream = new TableListeners();
            LiveMatch mine = null;
            LiveMatch[] incoming = Array.Empty<LiveMatch>();
            void Refresh()
            {
                if (Uid == uid) onChange(incoming.Append(mine).Where(m => m != null &&
                    DateTime.UtcNow < m.Started.AddMinutes(30)).ToArray());
            }
            LiveMatch Read(DocumentSnapshot doc)
            {
                if (!doc.Exists || doc.Metadata.HasPendingWrites || !doc.TryGetValue("at",out Timestamp at)) return null;
                return new LiveMatch(doc.Id,doc.GetValue<string>("guest"),doc.GetValue<int>("seed"),
                    doc.GetValue<bool>("joined"),doc.GetValue<string>("a"),doc.GetValue<string>("b"),at.ToDateTime());
            }
            var tables = _db.Collection("privateTables");
            stream.Hosted = tables.Document(uid).Listen(MetadataChanges.Include, d => { if (!d.Metadata.HasPendingWrites) { mine = Read(d); Refresh(); } });
            stream.Joined = tables.WhereEqualTo("guest",uid).Listen(MetadataChanges.Include, q => { if (!q.Metadata.HasPendingWrites) { incoming = q.Documents.Select(Read).ToArray(); Refresh(); } });
            return stream;
        }

        public void Act(LiveMatch match,char move,Action<bool> done)
        {
            var uid = Uid;
            if (uid == null || (match.Host != uid && match.Guest != uid)) { done(false); return; }
            var doc = _db.Collection("privateTables").Document(match.Host);
            _db.RunTransactionAsync(async tx =>
            {
                var d = await tx.GetSnapshotAsync(doc);
                if (!d.Exists || d.GetValue<int>("seed") != match.Seed || d.GetValue<bool>("joined") != match.Joined ||
                    d.GetValue<string>("a") != match.A || d.GetValue<string>("b") != match.B)
                    throw new InvalidOperationException("The hand has changed.");
                if (move == 'X') tx.Delete(doc);
                else if (move == 'J') tx.Update(doc,new Dictionary<string,object> { ["joined"] = true });
                else if (uid == match.Host) tx.Update(doc,new Dictionary<string,object> { ["a"] = match.A + move });
                else tx.Update(doc,new Dictionary<string,object> { ["b"] = match.B + move });
            }).ContinueWithOnMainThread(t => done(t.IsCompletedSuccessfully && Uid == uid));
        }

        public void Publish(string group, Dictionary<string, object> fields, Action<bool> done)
        {
            var uid = Uid;
            if (uid == null || string.IsNullOrEmpty(group)) { done(false); return; }
            var member = _db.Collection("groups").Document(group).Collection("players").Document(uid);
            member.UpdateAsync(fields).ContinueWithOnMainThread(t => done(t.IsCompletedSuccessfully && Uid == uid));
        }
    }
}
