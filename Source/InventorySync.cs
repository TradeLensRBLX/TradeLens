using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

class PlannerCopies {
 public bool unknown;
 public List<string> live=new List<string>(),held=new List<string>(),added=new List<string>(),hidden=new List<string>();
 public static List<string> Minus(IEnumerable<string> first,IEnumerable<string> second){
  var counts=second.GroupBy(x=>x).ToDictionary(g=>g.Key,g=>g.Count());
  var rest=new List<string>();
  foreach(var id in first){int n;if(counts.TryGetValue(id,out n)&&n>0)counts[id]=n-1;else rest.Add(id);}
  return rest;
 }
 public void Update(Api api,bool reload){
  // A newly received copy replaces one matching planned addition, even during its hold.
  var prior=live.Concat(held).ToList();
  added=Minus(added,Minus(api.all,prior));
  hidden=reload?new List<string>():Minus(hidden,Minus(live,api.ids));
  unknown=api.unknown;live=api.ids.ToList();held=Minus(api.all,live);
 }
}
partial class TradeLens {
 // Outgoing offers use owned. Valuation also counts holds.
 readonly List<Item> heldItems=new List<Item>(),allCopies=new List<Item>();
 List<Item> Holdings {get{return sample||heldItems.Count==0?owned:allCopies;}}
 string HoldLabel(string id){int n=sample?0:heldItems.Count(x=>x.id==id);return n==0?"":" ["+n+(Copies.unknown?" unverified]":" on hold]");}
 string[] AccountHolds(Account12 a){PlannerCopies p;return a.held??(inputs.plans.TryGetValue(a.uid.ToString(),out p)?p.held.ToArray():new string[0]);}
 int liveRows,syncVersion;
 bool syncing;
 DateTime lastSync;
 PlannerCopies Copies {
  get{
   string key=currentUid.ToString();PlannerCopies p;
   if(!inputs.plans.TryGetValue(key,out p)){
    p=new PlannerCopies();
    var old=extra.players.FirstOrDefault(a=>a.uid==currentUid);
    if(old!=null&&old.ids!=null){p.live.AddRange(old.ids);if(old.held!=null)p.held.AddRange(old.held);}
    // Migrate the old flat file against the last public snapshot.
    var ids=File.Exists(saved)?File.ReadAllLines(saved):new string[0];
    p.added=PlannerCopies.Minus(ids,p.live);
    p.hidden=PlannerCopies.Minus(p.live,ids);
    inputs.plans[key]=p;
   }
   return p;
  }
 }
 void SetupSync(){
  var timer=new Timer{Interval=60000};
  Activated+=(s,e)=>{if(DateTime.UtcNow-lastSync>TimeSpan.FromSeconds(15))SyncPlanner(false);};
  int ticks=0;
  timer.Tick+=(s,e)=>{
   if(!Visible||WindowState==FormWindowState.Minimized||working13||busy||sample||currentUid<=0||syncing)return;
   if(++ticks>=3&&Enabled&&!info.StartsWith("Imported")){ticks=0;RefreshData();}
   else SyncPlanner(false);
  };
  Shown+=(s,e)=>timer.Start();Disposed+=(s,e)=>timer.Dispose();
 }
 async void SyncPlanner(bool force){
  if(working13||busy||sample||currentUid<=0||db.Count==0||IsDisposed||Disposing||(syncing&&!force))return;
  int version=++syncVersion;syncing=true;lastSync=DateTime.UtcNow;
  try{
   var api=new Api();await Refresh13(api,currentUid);
   if(!IsDisposed&&!busy&&!sample&&version==syncVersion&&currentUid==api.uid)ApplyInventory(currentUser,api,false);
  }catch(Exception ex){
   if(!IsDisposed&&version==syncVersion&&!busy)Notice("Using saved inventory. "+ex.Message,true);
  }finally{if(version==syncVersion)syncing=false;}
 }
 void SelectAccount(string name,long uid){
  syncVersion++;syncing=false;
  if(uid!=currentUid&&!inputs.plans.ContainsKey(uid.ToString())){
   var next=new PlannerCopies();
   if(currentUid<0){next.added.AddRange(Copies.added);inputs.plans.Remove(currentUid.ToString());}
   inputs.plans[uid.ToString()]=next;
  }
  currentUid=uid;currentUser=name;
 }
 void ApplyInventory(string name,Api api,bool reload){
  lastSync=DateTime.UtcNow;bool same=currentUid==api.uid;
  if(!same||reload)SelectAccount(name,api.uid);
  var p=Copies;
  bool changed=!same||reload||p.unknown!=api.unknown||!p.live.SequenceEqual(api.ids)||!p.held.SequenceEqual(PlannerCopies.Minus(api.all,api.ids));
  p.Update(api,reload);
  if(changed){
   RememberAccount(name);CachePlayer(name,api.uid,api.ids,p.held);if(!api.unknown)SaveReading(api);
   ShowProfile(name,api.uid);RebuildInventory(same);
   if(insight.Visible&&new[]{0,1,2,4}.Contains(insightIndex))Insights(insightIndex);
   results.Invalidate();if(catalog.Visible&&chosen!=null)itemTitle.Text=Badge13(chosen.id)+chosen.name;
   if(toolsPage.Visible&&toolIndex==4)SelectTool(4);
   if(reload)Alert12("Planner loaded "+name+"   /   "+liveRows+" tradable matches");
  }
  Record13();Presence13();SaveInputs();
  if(p.unknown){Notice("Connected inventory. Hold status unavailable. Preview only.");return;}
  Notice(name+"   /   "+DateTime.Now.ToShortTimeString()+"   /   "+liveRows+" available, "+p.held.Count+" on hold, "+p.added.Count+" manual"+(api.all.Any(id=>!db.ContainsKey(id))?" (some outside catalog)":""));
 }
 bool HeldRow(DataGridViewRow row){return true.Equals(row.Cells[0].Tag);}
 bool CheckedHold(){return bag.Rows.Cast<DataGridViewRow>().Any(r=>HeldRow(r)&&true.Equals(r.Cells[0].Value));}
 List<string> PlannerChecks(){
  return bag.Rows.Cast<DataGridViewRow>().Where(r=>true.Equals(r.Cells[0].Value))
   .Select(r=>(HeldRow(r)?"hold:":"")+((Item)r.Tag).id).ToList();
 }
 void RestoreChecks(List<string> wanted){
  filling=true;
  foreach(DataGridViewRow r in bag.Rows)
   r.Cells[0].Value=!r.Cells[0].ReadOnly&&wanted.Remove((HeldRow(r)?"hold:":"")+((Item)r.Tag).id);
  // Prefer the same hold status, then carry released checks onto available copies.
  if(wanted.Count>0)foreach(DataGridViewRow r in bag.Rows)
   if(!HeldRow(r)&&!r.Cells[0].ReadOnly&&!true.Equals(r.Cells[0].Value)&&r.Index<liveRows&&wanted.Remove("hold:"+((Item)r.Tag).id))r.Cells[0].Value=true;
  filling=false;Plan();
 }
 void RebuildInventory(bool keep){
  var checks=keep?PlannerChecks():new List<string>();
  ReadInventory();FillBag();RestoreChecks(checks);RefreshPersonal();RefreshHome();
  if(marketPage.Visible)RefreshMarket();if(studio.Visible)List12();if(reports12.Visible)DisplayReport();
  SaveInputs();
 }
 void ReadInventory(){
  var p=Copies;
  owned=PlannerCopies.Minus(p.live,p.hidden).Where(db.ContainsKey).Select(id=>db[id]).ToList();
  heldItems.Clear();heldItems.AddRange(p.held.Where(db.ContainsKey).Select(id=>db[id]));
  liveRows=owned.Count;
  owned.AddRange(p.added.Where(db.ContainsKey).Select(id=>db[id]));
  allCopies.Clear();allCopies.AddRange(owned);allCopies.AddRange(heldItems);
 }
 void MarkCopies(){
  if(sample||db.Count==0)return;
  for(int i=liveRows;i<owned.Count;i++)bag.Rows[i].Cells["Limited"].Value="[Manual] "+owned[i].name;
  foreach(var id in Copies.held.Where(db.ContainsKey)){
   AddRow(bag,db[id]);var row=bag.Rows[bag.Rows.Count-1];
   row.Cells[0].Tag=true;row.Cells["Limited"].Value=(Copies.unknown?"[Unverified] ":"[On hold] ")+(Locked(db[id])?"[Locked] ":"")+db[id].name;
   row.Cells[0].ToolTipText="Select to plan a trade after the hold expires.";
  }
 }
 void AddPlannerCopy(Item x){
  if(x==null||busy||x.Price<=0||!db.ContainsKey(x.id))return;
  if(sample){owned.Add(x);AddRow(bag,x);Plan();return;}
  Copies.added.Add(x.id);RebuildInventory(true);
  Notice("Added "+x.name+" to Planner.");
 }
 void ClearPlanner(){
  if(sample){owned.Clear();FillBag();return;}
  inputs.plans.Remove(currentUid.ToString());Hub.active=0;currentUid=-1;currentUser="";
  inputs.plans["-1"]=new PlannerCopies();Presence13();ShowProfile("",-1);RebuildInventory(false);Notice("Cleared. Load inventory to resume syncing.");
 }
}
