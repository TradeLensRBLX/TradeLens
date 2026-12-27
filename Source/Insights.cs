using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

class Account12 {
 public string name;public long uid,time;public bool unknown;public string[] ids,held;
}
partial class TradeLens {
 Dictionary<string,long> volumes=new Dictionary<string,long>();
 int Score(Item x){return Rate12(x,null);}
 int Rate12(Item x,List<string> breakdown){
  double sum=0,weights=0;
  Action<string,int,double?> factor=(name,w,v)=>{
   if(v.HasValue){sum+=w*Math.Max(0,Math.Min(1,v.Value));weights+=w;}
   if(breakdown!=null)breakdown.Add(name+"   /   "+w+"%     "+(v.HasValue?(100*Math.Max(0,Math.Min(1,v.Value))).ToString("0")+"/100":"Unavailable"));
  };
  factor("Demand",25,x.d>=0&&x.d<=4?x.d/4d:(double?)null);
  var series=frames.Select(f=>f.Get(x.id,1)).Where(v=>v>0).ToList();
  factor("RAP stability",20,series.Count<3?(double?)null:1-series.Skip(1).Select((v,i)=>Math.Abs(v/(double)series[i]-1)).Average()*5);
  factor("Catalog trend",20,x.t>=0&&x.t<5?new[]{.05,.2,.7,1,.4}[x.t]:(double?)null);
  long volume;factor("7-day sales",15,volumes.TryGetValue(x.id,out volume)?volume/70d:(double?)null);
  factor("RAP vs value",10,x.rap>0&&x.value>0?1-Math.Abs(x.rap/(double)x.value-1):(double?)null);
  factor("Projection safety",10,x.projected?0:x.hyped?.4:1);
  if(breakdown!=null)breakdown.Add("Data coverage   "+weights+"% of weights");
  return (int)Math.Round(Math.Min(x.projected?25:weights<25?50:100,sum*100/weights));
 }
 string[] views={"Daily briefing","Inventory optimizer","Dream item","Trade autopsy","Accounts","Notifications","TradeLens Score","Overpay calculator","Trade simulator","Market heatmap"};
 Panel article;
 Label Head(string t,int y=14){return Caption(article,t,22,y,825,39,16,ink,true);}
 Label Line12(string t,int y,int height=37){return Caption(article,t,22,y,840,height,11,muted);}
 Button Jump(string t,int x,int y,int width,Action fn){return Act(article,t,x,y,width,38,fn);}
 DataGridView Table12(int top,int height,params string[] columns){
  var grid=Place(article,new DataGridView{ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,BorderStyle=BorderStyle.None,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,EnableHeadersVisualStyles=false,ColumnHeadersHeight=38,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill},22,top,836,height);
  foreach(var name in columns)grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=name,FillWeight=name=="Item"||name=="Reason"||name=="Player"?180:95,SortMode=DataGridViewColumnSortMode.NotSortable});
  grid.RowTemplate.Height=37;return grid;
 }
 void Insights(int idx){
  if(idx>=8){OpenTools(idx==8?5:3);return;}
  insightIndex=idx;PresenceTab("Insights");assistant.Visible=planner.Visible=catalog.Visible=false;
  if(frames.Count==0)LoadFrames();
  insight.SuspendLayout();
  try{
   while(insight.Controls.Count>0)insight.Controls[0].Dispose();
   var nav=new List<Button>();
   for(int i=0;i<views.Length;i++){int k=i;nav.Add(Act(insight,views[i],14,14+50*i,198,44,()=>Insights(k)));}
   article=Place(insight,new Panel{BackColor=panel},226,14,882,566);
   switch(idx){case 0:Briefing();break;case 1:Optimizer();break;case 2:Dream();break;case 3:Autopsy();break;case 4:Accounts12();break;case 5:Inbox12();break;case 6:ScorePage();break;case 7:Premium12();break;}
   var p=themes[1];insight.BackColor=p[0];PaintTree(insight,p);nav[idx].BackColor=p[5];nav[idx].ForeColor=p[13];
   RememberLayout(insight);FitGrid(insight,1130,Math.Min(660,Math.Max(610,insight.Height)));
  }finally{insight.ResumeLayout(false);}
 }
 void Alert12(string text){
  extra.inbox=new[]{DateTime.Now.ToString("MMM d, HH:mm")+"    "+text}.Concat(extra.inbox).Take(100).ToArray();
  extra.unread=Math.Min(extra.inbox.Length,extra.unread+1);ColorRail();
 }
 void NotifyFrames(){
  if(sample||marketStamp<=0||extra.seen>=marketStamp)return;
  if(frames.Count==0)LoadFrames();
  if(frames.Count>=2){
   var prev=frames[frames.Count-2];
   foreach(var id in stars.Concat(Holdings.Select(x=>x.id)).Distinct().Where(db.ContainsKey).Take(500)){
    var a=db[id];var v=PriceChange(prev.Get(id,0),a.value);var r=PriceChange(prev.Get(id,1),a.rap);
    if(v.GetValueOrDefault()!=0||Math.Abs(r.GetValueOrDefault())>=2)Alert12(a.name+"    Value "+Pct(v)+"    RAP "+Pct(r));
   }
  }
  if(extra.seen>0){
   var releases=LatestLimiteds(db.Values.Concat(unpriced.Values),Reading.Now).Where(x=>x.limitedSince>extra.seen&&x.limitedSince<=marketStamp).ToArray();
   if(releases.Length>0)Alert12("New limiteds ("+releases.Length+")   "+String.Join(", ",releases.Take(3).Select(x=>x.name)));
  }
  extra.seen=marketStamp;
 }
 void Inbox12(){
  Head("Notification center");extra.unread=0;ColorRail();
  Line12("Planner and watchlist value changes, RAP moves of 2% or more, and monitor events.",57);
  var list=Place(article,new ListBox{BorderStyle=BorderStyle.None,IntegralHeight=false,HorizontalScrollbar=true,Font=new Font("Segoe UI",11),ItemHeight=28},22,111,836,354);
  list.Items.AddRange(extra.inbox);if(list.Items.Count==0)list.Items.Add("No alerts yet. Refresh prices to compare saved snapshots.");
  Jump("Clear history",22,489,170,()=>{extra.inbox=new string[0];Insights(5);SaveInputs();});
  Jump("Monitor settings",205,489,185,OpenHooks);Jump("Price alerts",403,489,157,()=>OpenTools(6));
 }
 void Briefing(){
  Head("Daily briefing   /   "+DateTime.Now.ToString("ddd, MMM d"));
  var items=Holdings.GroupBy(x=>x.id).Select(g=>g.First()).ToList();
  var previous=frames.LastOrDefault(f=>DateTimeOffset.FromUnixTimeSeconds(f.time).LocalDateTime.Date<DateTime.Today);
  bool daily=previous!=null;
  if(!daily&&frames.Count>1)previous=frames[frames.Count-2];
  Line12((currentUser==""?"Planner":currentUser)+"    /    "+Num(Holdings.Sum(x=>x.Price))+" estimated    /    "+Holdings.Count+" copies    /    "+items.Count(x=>x.projected||x.hyped)+" risk flags",64);
  Head("Market activity",119);
  var moves=db.Values.Select(x=>previous==null?(double?)null:PriceChange(previous.Get(x.id,1),x.rap)).Where(v=>v.HasValue).ToList();
  Line12(previous==null?"Waiting for a second price snapshot. Refresh after 90 seconds.":moves.Count(v=>v>0)+" rising    /    "+moves.Count(v=>v<0)+" falling    /    "+moves.Count(v=>v==0)+" flat by RAP\n"+(daily?"Since yesterday or earlier":"Since last snapshot")+"   "+DateTimeOffset.FromUnixTimeSeconds(previous.time).LocalDateTime.ToString("g"),163,65);
  Head("Your inventory",244);
  var changes=items.Where(x=>previous!=null&&previous.Get(x.id,1)>0&&x.rap>0&&previous.Get(x.id,1)!=x.rap).OrderByDescending(x=>Math.Abs(PriceChange(previous.Get(x.id,1),x.rap).Value)).Take(3);
  string note=String.Join("\n",changes.Select(x=>x.name+"     RAP "+Pct(PriceChange(previous.Get(x.id,1),x.rap))));
  Line12(items.Count==0?"Load an inventory in Planner to personalize your briefing.":note==""?"No comparable RAP moves for your current items.":note,285,93);
  Line12(action.Text+"\n"+detail.Text,389,74);
  Jump("View Planner",22,492,174,()=>Switch(false));Jump("Optimize inventory",210,492,214,()=>Insights(1));Jump("Market heatmap",438,492,193,()=>OpenTools(3));
 }
 void Optimizer(){
  Head("Inventory optimizer");
  Line12("Select a row to see why. Apply a suggestion to change your Planner selection.",59);
  var grid=Table12(110,265,"Item","Copies","Score","Share","Action","Reason");
  var note=Line12("Load a public inventory or add items in Item Search.",387,85);
  var candidates=Unlocked().Where(x=>!x.projected&&!x.hyped).OrderByDescending(x=>x.Price).ToArray();
  var group=Enumerable.Range(0,Math.Max(0,candidates.Length-3)).Select(i=>candidates.Skip(i).Take(4).ToArray()).FirstOrDefault(a=>a[0].Price*100<=a[3].Price*(100+Percent(spread)));
  long total=Holdings.Sum(x=>x.Price);
  foreach(var copies in Holdings.GroupBy(x=>x.id).OrderByDescending(g=>g.Sum(x=>x.Price))){
   var a=copies.First();double share=100d*copies.Sum(x=>x.Price)/Math.Max(1,total);
   bool up=group!=null&&group.Contains(a);
   string rec=!owned.Any(x=>x.id==a.id)?"On hold":Locked(a)?"Locked":a.projected||a.hyped?"Review":up?"Upgrade":share>=40||a==candidates.FirstOrDefault()&&group==null?"Downgrade":"Hold";
   string reason=rec=="On hold"?"Waiting for Roblox":rec=="Locked"?"Outgoing lock":rec=="Review"?Risk12(new[]{a}):rec=="Upgrade"?"Four similar copies":rec=="Downgrade"?(share>=40?"High concentration":"Largest eligible item"):"Outside trade group";
   var row=grid.Rows[grid.Rows.Add(a.name+HoldLabel(a.id),copies.Count(),Score(a),share.ToString("0.#")+"%",rec,reason)];
   row.Tag=rec=="Upgrade"?group:rec=="Downgrade"?new[]{a}:new Item[0];
  }
  var apply=Jump("Use in Planner",22,493,172,()=>{if(grid.CurrentRow==null)return;var ids=((Item[])grid.CurrentRow.Tag).Select(x=>x.id).ToList();if(ids.Count==0)return;filling=true;foreach(DataGridViewRow row in bag.Rows)row.Cells[0].Value=!HeldRow(row)&&!row.Cells[0].ReadOnly&&ids.Remove(((Item)row.Tag).id);filling=false;Plan();size.SelectedIndex=0;Switch(false);});
  Jump("Manage locks",207,493,180,()=>{OpenStudio();scope12.SelectedIndex=2;query12.Clear();});
  Action update=()=>{var r=grid.CurrentRow;apply.Enabled=r!=null&&((Item[])r.Tag).Length>0;if(r!=null)note.Text=r.Cells[4].Value+"   /   "+r.Cells[5].Value+"\n"+(apply.Enabled?Names((Item[])r.Tag):"No outgoing trade suggested for this item.");};
  grid.CurrentCellChanged+=(s,e)=>update();update();
 }
 void Dream(){
  Head("Dream item tracker");
  Item target;db.TryGetValue(goalId??"",out target);
  long total=Holdings.Sum(x=>x.Price);
  Line12(target==null?"Choose a limited below.":target.name+"     "+Num(target.Price)+" estimated     /     "+Num(total)+" in Planner",61);
  var bar=Place(article,new Panel{BackColor=tile},22,108,836,12);
  double portion=target==null?0:Math.Min(1,total/(double)target.Price);
  Place(bar,new Panel{BackColor=mint},0,0,(int)(836*portion),12);
  Line12(target==null?"Search by item name, acronym or ID.":portion.ToString("P1")+" covered     /     "+Num(Math.Max(0,target.Price-total))+" remaining     /     "+(Holdings.Contains(target)?"Owned":"Estimate includes all copies"),133);
  var input=Place(article,new TextBox{BorderStyle=BorderStyle.FixedSingle},22,193,500,30);
  var list=Place(article,new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.None},22,236,836,220);
  Action find=()=>{list.Items.Clear();list.Items.AddRange(Item.Find(db.Values,input.Text).Take(100).ToArray());if(list.Items.Count>0)list.SelectedIndex=0;};input.TextChanged+=(s,e)=>find();find();
  Action set=()=>{if(list.SelectedItem==null)return;goalId=((Item)list.SelectedItem).id;SaveInputs();Insights(2);};
  list.DoubleClick+=(s,e)=>set();Jump("Set goal",545,184,147,set);Jump("Clear",708,184,150,()=>{goalId=null;SaveInputs();Insights(2);});
  Jump("Build an offer",22,490,179,()=>{OpenStudio();scope12.SelectedIndex=0;query12.Text=target.id;Generate12();}).Enabled=target!=null;
  Jump("Model milestones",214,490,191,()=>OpenTools(4));
 }
 void Autopsy(){
  Head("Trade autopsy");
  Line12("Completed journal entries across accounts. Net Robux included. USD excluded.",60);
  var table=Table12(110,251,"Saved","Then","Today","Swing","Result");
  var note=Line12("Mark an offer completed in the journal to compare it here.",376,97);
  foreach(var o in journal.Where(x=>x.completed)){
   var now=o.Reprice(db);long then=o.received-o.cost;
   table.Rows[table.Rows.Add(DateTimeOffset.FromUnixTimeSeconds(o.stamp).LocalDateTime.ToString("d"),Evaluation.Signed(then),now==null?"-":Evaluation.Signed(now.delta),now==null?"-":Evaluation.Signed(now.delta-then),now==null?"Missing prices":now.verdict)].Tag=o;
  }
  Action explain=()=>{if(table.CurrentRow==null)return;var o=(SavedOffer)table.CurrentRow.Tag;var now=o.Reprice(db);note.Text="Gave   "+o.namesA+"\nGot      "+o.namesB+"\n"+(now==null?"Catalog incomplete.": "The received side is "+Evaluation.Signed(now.delta)+" vs keeping your items at today's prices. Fair covers +/-2%.");};
  table.CurrentCellChanged+=(s,e)=>explain();explain();
  Jump("Offer journal",22,493,170,()=>{JournalDialog();Insights(3);});Jump("Trade Assistant",209,493,178,OpenAssistant);
 }
 void CachePlayer(string name,long id,IEnumerable<string> ids,IEnumerable<string> held=null){
  extra.players=new[]{new Account12{name=name,uid=id,unknown=currentUid==id&&id>0&&Copies.unknown,time=Reading.Now,ids=ids.ToArray(),held=(held??new string[0]).ToArray()}}.Concat(extra.players.Where(x=>x.uid!=id&&!String.Equals(x.name,name,StringComparison.OrdinalIgnoreCase))).Take(25).ToArray();
 }
 void Accounts12(){
  Head("Roblox accounts");
  Jump("Connect / manage",590,109,252,OpenCenter).BringToFront();
  Line12("Saved inventories at current prices. Use Connect / manage for Roblox sign-in.",57);
  var input=Place(article,new TextBox{Text=user.Text,BorderStyle=BorderStyle.FixedSingle,MaxLength=21},22,117,321,31);
  var load=Jump("Load name or ID",357,109,212,()=>{if(!busy){user.Text=input.Text;Switch(false);Lookup();}});
  load.Enabled=lookup.Enabled;input.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;load.PerformClick();}};
  var table=Table12(167,224,"Player","Saved","Matched","On hold","Est.","RAP");
  long total=0,rapSum=0;
  foreach(var a in extra.players){
   var holds=AccountHolds(a);var all=a.ids.Concat(holds).ToArray();var matched=all.Where(db.ContainsKey).Select(id=>db[id]).ToArray();long est=matched.Sum(x=>x.Price),r=matched.Sum(x=>Math.Max(0,x.rap));total+=est;rapSum+=r;
   table.Rows[table.Rows.Add(a.name,DateTimeOffset.FromUnixTimeSeconds(a.time).LocalDateTime.ToString("g"),matched.Length+"/"+all.Length,a.unknown?"Unknown":holds.Length.ToString(),Num(est),Num(r)+(matched.Any(x=>x.rap<0)?"*":""))].Tag=a;
  }
  Line12("Combined matched totals     "+Num(total)+" estimated     /     "+Num(rapSum)+" RAP     /     "+extra.players.Length+" accounts\nSnapshots may overlap after transfers. Missing RAP is excluded.",395,78);
  Jump("Use saved inventory",22,492,212,()=>{if(table.CurrentRow==null||busy)return;var a=(Account12)table.CurrentRow.Tag;var holds=AccountHolds(a);var items=a.ids.Concat(holds).Where(db.ContainsKey).Select(id=>db[id]).ToList();if(items.Count==0)return;Hub.active=0;user.Text=a.name;SelectAccount(a.name,a.uid);Copies.unknown=a.unknown;Copies.live=a.ids.ToList();Copies.held=holds.ToList();Copies.hidden.Clear();ShowProfile(a.name,a.uid);RebuildInventory(false);Presence13();Switch(false);Notice("Using saved inventory. Load inventory for fresh copies.");}).Enabled=db.Count>0;
  Jump("Forget selected",249,492,186,()=>{if(table.CurrentRow==null)return;var a=(Account12)table.CurrentRow.Tag;extra.players=extra.players.Where(x=>x!=a).ToArray();extra.accounts=extra.accounts.Where(x=>x!=a.name).ToArray();SaveInputs();Insights(4);});
  Jump("Saved usernames",450,492,197,()=>OpenTools(7));
 }
 string scoreFocus="";
 int insightIndex;
 void ScorePage(){
  Head("TradeLens Score");
  var input=Place(article,new TextBox{BorderStyle=BorderStyle.FixedSingle},22,78,378,31);
  var list=Place(article,new ListBox{IntegralHeight=false,BorderStyle=BorderStyle.None},22,119,378,331);
  var header=Caption(article,"",425,72,434,48,14,mint,true);
  var note=Caption(article,"",425,122,432,315,11,ink);
  list.SelectedIndexChanged+=(s,e)=>{var a=list.SelectedItem as Item;if(a==null)return;var lines=new List<string>();header.Text=Rate12(a,lines)+"/100   "+a.name;note.Text=String.Join("\n\n",lines);};
  Action find=()=>{list.Items.Clear();note.Text=header.Text="";list.Items.AddRange(Item.Find(db.Values,input.Text).Take(150).ToArray());if(list.Items.Count>0)list.SelectedIndex=0;};
  input.TextChanged+=(s,e)=>find();find();
  if(scoreFocus!=""){input.Text=scoreFocus;scoreFocus="";}
  Jump("Check sales",22,467,171,()=>{var a=list.SelectedItem as Item;if(a!=null){extra.query=a.id;OpenTools(1);}});Jump("View market",208,467,192,()=>GoMarket(list.SelectedItem as Item));
  Line12("Available weights are rescaled. Projected items cap at 25, very limited data at 50. Sales use this session's scans.",509,52);
 }
 int SuggestedPremium(Item[] a,Item[] b){
  if(b.Any(x=>x.projected))return -100;
  double demand=b.Average(x=>Demand12(x))-a.Average(x=>Demand12(x));
  int pct=b.Length>a.Length?3:b.Length<a.Length?-1:0;
  if(demand>=.75)pct-=2;if(demand<=-.75)pct+=3;
  if(b.Any(x=>x.t==0||x.t==1||x.hyped))pct+=5;
  if(b.Any(x=>x.value<=0))pct++;
  return Math.Max(-2,pct);
 }
 void Premium12(){
  Head("Overpay calculator");var a=halves[0];var b=halves[1];
  var e=new Evaluation(a.Filled,b.Filled,a.Cash,b.Cash);
  Jump("Edit in Assistant",22,492,194,OpenAssistant);
  if(e.verdict=="Incomplete"){Line12("Build both sides in Trade Assistant, then open Overpay to calculate a target.",78);return;}
  Line12("Give   "+Names(a.Filled)+"     /     "+Num(e.cost)+" including Robux\nGet     "+Names(b.Filled)+"     /     "+Num(e.received)+" after fees",71,94);
  int value=SuggestedPremium(a.Filled,b.Filled);
  if(value==-100){Line12("Projected incoming item. Check its sales before estimating a premium.",179);return;}
  Head(value<0?"Consider paying up to "+(-value)+"% extra":"Aim to receive "+value+"% extra",169);
  var box=Place(article,new NumericUpDown{Minimum=-50,Maximum=100,Value=value},22,237,98,32);
  var target=Caption(article,"",137,215,701,79,12,mint,true);
  Action update=()=>{long needed=(long)Math.Ceiling(e.cost*(100+box.Value)/100);target.Text="%     Target "+Num(needed)+" net     /     "+Evaluation.Signed(e.received-needed)+" vs target\n"+(needed>e.received?"Ask for "+Num(needed-e.received)+" more in items or equivalent net Robux.":"The draft meets your target.");};
  box.ValueChanged+=(s,ev)=>update();update();
  Line12("Starting estimate   +3% on a downgrade, -1% on an upgrade, 0% otherwise.\nStronger demand subtracts 2 points. Weaker demand adds 3. A weak trend or hype adds 5 and RAP-only items add 1. Suggested outgoing premium is capped at 2%.\n\nThese are planning rules. Actual offers may vary. USD is excluded.",306,162);
  var apply=Jump("Apply gain to Assistant",236,492,241,()=>{premium.Value=Math.Max(0,box.Value);OpenAssistant();});apply.Enabled=value>=0;box.ValueChanged+=(s,ev)=>apply.Enabled=box.Value>=0;
 }
}