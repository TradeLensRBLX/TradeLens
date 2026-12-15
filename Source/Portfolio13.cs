using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

partial class TradeLens {
 string Name13(string id){return db.ContainsKey(id)?db[id].name:id;}
 IEnumerable<SavedOffer> Trades13(){return journal.Where(o=>o.owner==currentUid||o.owner==0);}
 static int Qty(Dictionary<string,int> map,string id){int n;return map.TryGetValue(id,out n)?n:0;}
 static string Delta13(long n){return Evaluation.Signed(n);}
 void Record13(){
  if(sample||currentUid<=0||!inputs.plans.ContainsKey(currentUid.ToString())||db.Count==0||info.StartsWith("Imported")||info.StartsWith("Offline"))return;
  var p=Copies;var items=Actual13();
  if(items.Count!=p.live.Count+p.held.Count||items.Any(i=>i.Price<=0)||items.Count>5000)return;
  var b=Book(currentUid);var prior=b.history.LastOrDefault();
  var s=new Snapshot13{time=Reading.Now,total=items.Sum(x=>x.Price),rap=items.Sum(x=>Math.Max(0,x.rap))};
  foreach(var g in items.GroupBy(x=>x.id)){
   var x=g.First();s.count[x.id]=g.Count();s.price[x.id]=x.Price;s.trend[x.id]=(x.projected?"Projected / ":"")+x.Demand+" / "+x.Trend;
  }
  if(!p.unknown)foreach(var g in p.held.GroupBy(x=>x))s.held[g.Key]=g.Count();
  var alerts=new List<string>();var events=new List<string>();
  Action<string,bool> add=(msg,notify)=>{events.Add(msg);if(notify)alerts.Add(msg);};
  bool diff=prior==null||prior.total!=s.total||prior.rap!=s.rap;
  if(prior!=null){
   foreach(string id in s.count.Keys.Union(prior.count.Keys)){
    int n=Qty(s.count,id)-Qty(prior.count,id);
    if(n!=0){diff=true;add((n>0?"Added ":"Removed ")+Math.Abs(n)+" x "+Name13(id),n>0&&b.arrivals);}
    int held=Qty(prior.held,id)-Qty(s.held,id);
    if(held!=0)diff=true;
    int released=Math.Min(held,Qty(s.count,id)-Qty(s.held,id)-Qty(prior.count,id)+Qty(prior.held,id));
    if(released>0&&!p.unknown)add("Hold released   "+released+" x "+Name13(id),b.release);
    if(!s.count.ContainsKey(id)||!prior.count.ContainsKey(id))continue;
    if(prior.price[id]!=s.price[id])diff=true;
    if(prior.trend[id]!=s.trend[id]){
     diff=true;add(Name13(id)+"   "+prior.trend[id]+" -> "+s.trend[id],s.trend[id].StartsWith("Projected")?b.risk:b.changes);
    }
   }
   if(prior.total>0&&s.total*100<=prior.total*90)add("Portfolio down at least 10%   "+Num(prior.total)+" to "+Num(s.total),b.drop);
   foreach(long goal in new long[]{10000,50000,100000,1000000,b.goal}.Distinct())if(prior.total<goal&&s.total>=goal)add("Milestone reached   "+Num(goal),b.goals);
  }
  foreach(var o in Trades13().Where(o=>!o.completed&&!o.declined&&!o.template)){
   var now=o.Reprice(db);if(now==null)continue;
   string k=o.stamp+"-"+String.Join(",",o.give)+"-"+String.Join(",",o.take);
   long before;if(b.margins.TryGetValue(k,out before)&&before!=now.delta)add("Offer "+o.namesB+"   "+Delta13(before)+" to "+Delta13(now.delta),b.offers);
   b.margins[k]=now.delta;
  }
  var date=DateTime.Today;string day=date.ToString("yyyyMMdd"),week=date.AddDays(-((int)date.DayOfWeek+6)%7).ToString("yyyyMMdd");
  Action<string,int> summary=(label,days)=>{var baseline=b.history.LastOrDefault(h=>h.time<=s.time-days*86400L)??b.history.FirstOrDefault();add(label+" summary   "+Num(s.total)+" estimated / "+Num(s.rap)+" RAP / "+items.Count+" copies"+(baseline==null?"":" / "+Delta13(s.total-baseline.total)+" since "+FormatTime13(baseline.time)),true);};
  if(b.daily&&b.day!=day){summary("Daily",1);b.day=day;}
  if(b.weekly&&b.week!=week){summary("Weekly",7);b.week=week;}
  if(diff||s.time-prior.time>=86400){
   b.history.Add(s);while(b.history.Count>Math.Min(160,Math.Max(4,18000/Math.Max(1,s.count.Count))))b.history.RemoveAt(0);
   b.best=Math.Max(b.best,s.total);b.bestRAP=Math.Max(b.bestRAP,s.rap);
  }
  if(b.margins.Count>500)b.margins.Clear();
  if(events.Count>0)b.log=events.Select(t=>DateTime.Now.ToString("g")+"    "+t).Concat(b.log).Take(300).ToList();
  if(alerts.Count>0){
   string msg=String.Join("\n",alerts.Take(10))+(alerts.Count>10?"\n+"+(alerts.Count-10)+" more":"");
   Alert12(currentUser+"   /   "+msg);
   if(WatchState.Valid(b.webhook))Send13(b.webhook,currentUid,msg);
  }
 }
 async void Send13(string url,long id,string msg){
  try{
   var card=new Dictionary<string,object>{{"title","TradeLens   /   "+id},{"description",msg.Substring(0,Math.Min(3900,msg.Length))},{"color",AlertCard.Blue}};
   using(var content=new System.Net.Http.StringContent(WatchState.Payload(card),Encoding.UTF8,"application/json"))
   using(var response=await senderClient.PostAsync(url+"?wait=true",content))response.EnsureSuccessStatusCode();
  }catch{if(!IsDisposed)Alert12("Could not deliver account alerts for "+id);}
 }
 void Alerts13(){
  Head13("Account alerts",currentUid>0?"For "+currentUser+" only. Events appear in Insights while this inventory is syncing.":"Load an account first.");
  if(currentUid<=0)return;
  var b=Book(currentUid);
  Toggle13("Item added",b.arrivals,20,91,357,v=>b.arrivals=v);
  Toggle13("Hold released",b.release,406,91,360,v=>b.release=v);
  Toggle13("Projected item",b.risk,20,135,357,v=>b.risk=v);
  Toggle13("Demand or trend changed",b.changes,406,135,360,v=>b.changes=v);
  Toggle13("Portfolio drops 10% in one update",b.drop,20,179,370,v=>b.drop=v);
  Toggle13("Milestones",b.goals,406,179,360,v=>b.goals=v);
  Toggle13("Saved offer margin changes",b.offers,20,223,357,v=>b.offers=v);
  Toggle13("Daily summary",b.daily,406,223,360,v=>b.daily=v);
  Toggle13("Weekly summary (Monday)",b.weekly,20,267,357,v=>b.weekly=v);
  Caption(page13,"Optional Discord webhook for these alerts",20,321,750,33,11,ink,true);
  var hook=Field13(b.webhook,20,365,568);hook.UseSystemPasswordChar=true;
  Do13("Save webhook",600,359,202,()=>{string u=hook.Text.Trim();if(u!=""&&!WatchState.Valid(u)){Tell13("Invalid Discord webhook URL.");return;}b.webhook=u;SaveInputs();Tell13(u==""?"Account webhook removed.":"Account webhook enabled for selected alerts.");});
  Caption(page13,"Leave blank and save to disable Discord delivery. This is separate from the Webhooks monitor. Summaries run on the first sync of the day or week. Windows encrypts saved webhook URLs. Other builds keep them until exit.",20,414,775,100,10,muted);
 }
 void Timeline13(){
  Head13("Activity & holds","Observed inventory changes only. A removal does not identify a sale or trade.");
  var a=Body13(89,423);var b=Book(currentUid);
  var lines=new List<string>{"CURRENT HOLDS"};
  if(currentUid>0&&Copies.unknown)lines.Add("Hold status unavailable. These copies are excluded from automatic trades.");
  else if(heldItems.Count==0)lines.Add("No known held items.");
  else lines.AddRange(heldItems.GroupBy(x=>x.id).Select(g=>g.Count()+" x "+g.First().name+"    /    Release time unavailable"));
  lines.Add("\r\nACTIVITY");lines.AddRange(b.log.Count==0?new[]{"Changes will appear after the next inventory update."}:b.log.ToArray());
  a.Lines=lines.ToArray();
 }
 void Stats13(){
  Head13("Portfolio history","Compare recorded snapshots. Price movement excludes copies added or removed since the baseline.");
  var b=Book(currentUid);var list=b.history;
  if(list.Count==0){Body13(96,343).Text="Load a fully priced Roblox inventory to record a baseline.";return;}
  var end=list.Last();
  var pick=Place(page13,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},20,93,365,32);
  pick.Items.AddRange(new[]{"Last day","Last week","Last 30 days","Earliest saved"});
  foreach(var h in list)pick.Items.Add(FormatTime13(h.time)+"   /   "+Num(h.total));
  var goal=Place(page13,new NumericUpDown{Minimum=1,Maximum=100000000000,Value=b.goal,ThousandsSeparator=true},406,93,192,32);
  Do13("Set milestone",610,87,192,()=>{b.goal=(long)goal.Value;SaveInputs();Show13(2);});
  var body=Body13(140,325);
  pick.SelectedIndexChanged+=(s,e)=>{
   int i=pick.SelectedIndex;if(i<0)return;
   var start=i>=4?list[i-4]:i==3?list.First():list.LastOrDefault(h=>h.time<=Reading.Now-new[]{1,7,30}[i]*86400)??list.First();
   long net=0;var rows=new List<string>();
   foreach(var id in start.count.Keys.Union(end.count.Keys)){
    int a=Qty(start.count,id),z=Qty(end.count,id);long d=a==0||z==0?0:(end.price[id]-start.price[id])*Math.Min(a,z);net+=d;
    rows.Add(Name13(id)+"    "+a+" -> "+z+" copies     Price effect "+Delta13(d));
   }
   var pnl=Trades13().Where(o=>o.completed&&(i==3||o.stamp>=start.time)).Select(o=>o.received-o.cost).ToArray();
   var actual=Actual13();double share=end.total==0?0:end.count.Keys.Max(id=>end.price[id]*end.count[id]/(double)end.total);
   int health=(int)Math.Max(0,(actual.Count==0?0:actual.Average(x=>Score(x)))-Math.Max(0,share-.4)*35);
   body.Lines=new[]{"FROM "+FormatTime13(start.time)+"    TO "+FormatTime13(end.time),
   "Estimated "+Num(end.total)+" ("+Delta13(end.total-start.total)+")     RAP "+Num(end.rap)+" ("+Delta13(end.rap-start.rap)+")",
   "Price effect "+Delta13(net)+"    /    Marked completed at saved prices "+Delta13(pnl.Sum()),
   "Peak value "+Num(b.best)+"     Peak RAP "+Num(b.bestRAP)+"     Best / worst trade "+(pnl.Length==0?"—":Delta13(pnl.Max())+" / "+Delta13(pnl.Min())),
   "Health "+(health>=90?"S":health>=80?"A":health>=70?"B":health>=60?"C":health>=50?"D":"F")+"   /   "+health+" of 100 based on item scores and concentration",
   "Largest position "+share.ToString("P0")+(share>.4?"   •   High concentration":"")+"     Goal "+Num(b.goal)+"   /   "+(end.total/(double)b.goal).ToString("P0"),""}.Concat(rows).ToArray();
  };pick.SelectedIndex=1;
  Do13("Inventory card",20,480,190,()=>Leave13(OpenReports));
  Do13("Milestone PNG",223,480,180,()=>Share13("Portfolio milestone",Num(end.total)+" estimated",Num(end.rap)+" RAP","Goal "+Num(b.goal)+"   /   "+(end.total/(double)b.goal).ToString("P0")));
  Do13("Hold tracker",420,480,165,()=>Show13(3));Do13("Trade ideas",600,480,202,()=>Show13(4));
 }
}
