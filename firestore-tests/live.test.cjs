// Uses synthetic accounts and a demo project only. Run under firebase emulators:exec.
const {test, before, beforeEach, after} = require('node:test');
const assert = require('node:assert/strict');
const { initializeTestEnvironment, assertFails } = require('@firebase/rules-unit-testing');
const {doc, getDoc, setDoc, updateDoc, deleteDoc, getDocs, collection, where, query,
  onSnapshot, FieldPath, serverTimestamp, writeBatch, Timestamp} = require('firebase/firestore');
let env, users;
const ids = ['amy','bo','cy','di','ed'];
const room = db => doc(db,'liveRooms/ABC234');
const make = (hands=5) => ({hands, created: serverTimestamp(), since: serverTimestamp(),
  seats:['amy'], started:false, past:[], moves:{}});
before(async()=>{
  const [host, port] = process.env.FIRESTORE_EMULATOR_HOST.split(':');
  assert.equal(host,'127.0.0.1');
  env=await initializeTestEnvironment({projectId:'demo-bj-live',firestore:{host,port:+port,
    rules:require('fs').readFileSync(process.env.LIVE_RULES || require('path').join(__dirname,'..','firestore.rules'),'utf8')}});
});
after(async()=>env.cleanup());
beforeEach(async()=>{
  await env.clearFirestore();
  users=ids.map(id=>env.authenticatedContext(id).firestore());
  await env.withSecurityRulesDisabled(async c=>{
    const db=c.firestore();
    await setDoc(doc(db,'groups/ABC234'),{createdBy:'amy'});
    for (const id of ids) {
      await setDoc(doc(db,'groups/ABC234/players/'+id),{name:id});
      await setDoc(doc(db,'players/'+id),{groupCode:'ABC234'});
    }
  });
});
async function launch(n=2,hands=5) {
  await setDoc(room(users[0]),make(hands));
  for(let i=1;i<n;i++) await updateDoc(room(users[i]),{seats:ids.slice(0,i+1)});
  await updateDoc(room(users[0]),{started:true,since:serverTimestamp()});
}
function advance(data) {
  return {moves:{},past:[...data.past,data.moves],since:serverTimestamp()};
}
test('only group members can watch, no impersonation or overwriting a live lobby', async()=>{
  const stranger=env.authenticatedContext('other').firestore();
  await assertFails(setDoc(room(stranger),{...make(),seats:['other']}));
  await assertFails(getDoc(room(env.unauthenticatedContext().firestore())));
  const a=room(users[0]), b=room(users[1]);
  assert.equal((await getDoc(a)).exists(),false);
  await assertFails(setDoc(a,{...make(),chips:5000}));
  await assertFails(setDoc(a,{...make(),hands:99}));
  await setDoc(a,make(1));
  await assertFails(getDoc(room(stranger)));
  await assertFails(setDoc(a,make()));
  await assertFails(updateDoc(a,{started:true,since:serverTimestamp()}));
  await assertFails(updateDoc(b,{seats:['amy','cy']}));
  await updateDoc(b,{seats:['amy','bo']});
  await assertFails(updateDoc(room(users[2]),{seats:['amy','bo','cy']}));
  await updateDoc(b,{seats:['amy']});
  await updateDoc(b,{seats:['amy','bo']});
  await assertFails(updateDoc(b,{started:true,since:serverTimestamp()}));
  await deleteDoc(a);
});
test('four live listeners converge through five rounds with concurrent moves',async()=>{
  await launch(4);
  const streams=users.slice(0,4).map(db=>new Promise((resolve,reject)=>{
    const timer=setTimeout(()=>{stop();reject(Error('No final snapshot'));},20000);
    const stop=onSnapshot(room(db),s=>{
      if (!s.metadata.hasPendingWrites && s.data().past.length===5) {
        clearTimeout(timer); stop(); resolve(s.data().past);
      }
    },reject);
  }));
  for(let n=0;n<5;n++) {
    const since=(await getDoc(room(users[0]))).data().since;
    await Promise.all(users.slice(0,4).map((db,i)=>updateDoc(room(db),new FieldPath('moves',ids[i]),'SZ','forRound',since)));
    const ref=room(users[n%4]);
    await updateDoc(ref,advance((await getDoc(ref)).data()));
    await assertFails(updateDoc(ref,{forRound:since,moves:{[ids[n%4]]:'H'}}));
  }
  const results=await Promise.all(streams);
  for(const past of results) assert.deepEqual(past,Array(5).fill({amy:'SZ',bo:'SZ',cy:'SZ',di:'SZ'}));
  await assertFails(updateDoc(room(users[0]),{moves:{amy:'H'}}));
  await setDoc(room(users[1]),{...make(),seats:['bo']});
});
test('no forged scores, stolen seats, history rewrites, early finishes or changes after lock',async()=>{
  await launch(2,1);
  const forRound=(await getDoc(room(users[0]))).data().since;
  const a=room(users[0]), b=room(users[1]);
  await assertFails(updateDoc(a,{forRound,moves:{bo:'D'}}));
  await assertFails(updateDoc(a,{forRound,moves:{amy:'HHHZ'}}));
  await assertFails(updateDoc(room(users[2]),{forRound,moves:{cy:'S'}}));
  await assertFails(deleteDoc(a));
  await assertFails(updateDoc(a,{points:999}));
  await updateDoc(a,{forRound,moves:{amy:'H'}});
  await assertFails(updateDoc(a,{forRound,moves:{amy:'SZ'}}));
  await updateDoc(a,{forRound,moves:{amy:'HSZ'}});
  await assertFails(updateDoc(a,{forRound,moves:{amy:'HSZH'}}));
  await assertFails(updateDoc(a,advance((await getDoc(a)).data())));
  await updateDoc(b,{forRound,moves:{amy:'HSZ',bo:'DZ'}});
  await assertFails(updateDoc(a,{...advance((await getDoc(a)).data()),past:[{}]}));
  await updateDoc(b,advance((await getDoc(b)).data()));
  await deleteDoc(a);
});
test('deadline, dropped host, rejoin and account deletion',async()=>{
  await launch();
  const forRound=(await getDoc(room(users[0]))).data().since;
  const b=room(users[1]);
  await updateDoc(b,{forRound,moves:{bo:'SZ'}});
  await env.withSecurityRulesDisabled(c=>updateDoc(room(c.firestore()),{since:Timestamp.fromMillis(Date.now()-61000)}));
  await assertFails(updateDoc(room(users[0]),{forRound,moves:{amy:'SZ',bo:'SZ'}}));
  const reconnect=env.authenticatedContext('bo').firestore();
  await updateDoc(room(reconnect),advance((await getDoc(room(reconnect))).data()));
  const refs = db=>collection(db,'liveRooms');
  await assertFails(getDocs(refs(users[0])));
  await assertFails(getDocs(query(refs(users[2]),where('seats','array-contains','bo'))));
  const mine=await getDocs(query(refs(users[1]),where('seats','array-contains','bo')));
  assert.equal(mine.size,1);
  const batch=writeBatch(users[1]);
  batch.delete(doc(users[1],'players/bo'));
  batch.delete(mine.docs[0].ref);
  await batch.commit();
  assert.equal((await getDoc(room(users[0]))).exists(),false);
});

test('a fifth player cannot join, a stale lobby can be replaced, a removed member cannot act',async()=>{
  const a=room(users[0]);
  await setDoc(a,make());
  for (let i=1;i<4;i++) await updateDoc(room(users[i]),{seats:ids.slice(0,i+1)});
  await assertFails(updateDoc(room(users[4]),{seats:ids}));
  await env.withSecurityRulesDisabled(c=>updateDoc(room(c.firestore()),{since:Timestamp.fromMillis(Date.now()-601000)}));
  await setDoc(room(users[3]),{...make(),seats:['di']});
  await deleteDoc(doc(users[4],'groups/ABC234/players/ed'));
  await assertFails(updateDoc(room(users[4]),{seats:['di','ed']}));
  await assertFails(getDoc(room(users[4])));
});
