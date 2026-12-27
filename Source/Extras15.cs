using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

partial class TradeLens {
 DateTime month15=DateTime.Today.AddDays(1-DateTime.Today.Day);
 static DateTime Day15(long t){return DateTimeOffset.FromUnixTimeSeconds(t).LocalDateTime.Date;}
 static long Changes15(Snapshot13 a,Snapshot13 b){
  return a.price.Keys.Intersect(b.price.Keys).Sum(id=>(b.price[id]-a.price[id])*Math.Min(Qty(a.count,id),Qty(b.count,id)));
 }
 static Dictionary<DateTime,long> Gains15(Snapshot13[] history){
  var gain=new Dictionary<DateTime,long>();
  for(int i=1;i<history.Length;i++){
   var d=Day15(history[i].time);
   if(!gain.ContainsKey(d))gain[d]=0;
   gain[d]+=Changes15(history[i-1],history[i]);
  }
  return gain;
 }
 void Calendar15(){
  var history=currentUid>0?Book(currentUid).history.OrderBy(s=>s.time).ToArray():new Snapshot13[0];
  var days=history.GroupBy(s=>Day15(s.time)).ToDictionary(g=>g.Key,g=>g.Last());
  var gain=Gains15(history);
  Note(month15.ToString("MMMM yyyy")+"    /    "+currentUser,16,10,360,38,true);
  Do("Previous",395,10,107,()=>{month15=month15.AddMonths(-1);SelectTool(8);});
  Do("Today",512,10,95,()=>{month15=DateTime.Today.AddDays(1-DateTime.Today.Day);SelectTool(8);});
  Do("Next",617,10,90,()=>{month15=month15.AddMonths(1);SelectTool(8);}).Enabled=month15.AddMonths(1)<=DateTime.Today;
  Note("Net  "+Delta13(gain.Where(k=>k.Key>=month15&&k.Key<month15.AddMonths(1)).Sum(k=>k.Value)),716,10,165,36,true);
  for(int i=0;i<7;i++)Note(new[]{"Sun","Mon","Tue","Wed","Thu","Fri","Sat"}[i],22+i*124,50,118);
  var status=Note(history.Length==0?"Load a public Planner account to start recording inventory snapshots.":"Select a recorded date to inspect its closing inventory.",16,312,856);
  var grid=Sheet(350,160,"Item","Copies","Held","Then / unit","Now / unit","Change");
  Action<DateTime> show=d=>{
   var s=days[d];grid.Rows.Clear();
   status.Text=d.ToString("MMM d")+"     Closing estimate  "+Num(s.total)+"     RAP  "+Num(s.rap)+"     /     "+s.count.Values.Sum()+" copies";
   foreach(var id in s.price.Keys.OrderByDescending(k=>s.price[k])){
    long now=db.ContainsKey(id)?db[id].Price:0;
    grid.Rows.Add(Name13(id),Qty(s.count,id),Qty(s.held,id),Num(s.price[id]),now>0?Num(now):"-",now>0?Delta13((now-s.price[id])*Qty(s.count,id)):"-");
   }
  };
  for(int i=0;i<DateTime.DaysInMonth(month15.Year,month15.Month);i++){
   var d=month15.AddDays(i);int k=(int)month15.DayOfWeek+i;
   long n;bool known=gain.TryGetValue(d,out n);
   var b=Do(d.Day+(known?"   "+Delta13(n):days.ContainsKey(d)?"   Start":""),16+k%7*124,81+k/7*38,121,()=>{if(days.ContainsKey(d))show(d);});
   if(!days.ContainsKey(d)){b.Cursor=Cursors.Default;b.FlatAppearance.BorderSize=0;}if(known&&n!=0)b.Tag=themes[7][n>0?6:7];
  }
  var last=days.Keys.Where(d=>d>=month15&&d<month15.AddMonths(1)).OrderBy(d=>d).LastOrDefault();
  if(days.ContainsKey(last))show(last);
  toolFoot.Text="Estimated price movement on retained copies since the previous snapshot. Gaps roll forward. Sales and transfers excluded.";
 }
 void Basis15(){
  var items=currentUid>0?Actual13():Holdings.ToList();
  string prefix=currentUid+"/";
  var cost=NumberBox(16,53,170,0,10000000000m,0);
  var title=Note("Select a holding and enter its average cost per copy.",16,8,850,38,true);
  var grid=Sheet(109,310,"Item","Copies","Est. / unit","Avg. cost","Open P/L","Weight","Risk");
  var summary=Note("",16,425,855,82);
  Func<string> selected=()=>grid.CurrentRow==null?null:(string)grid.CurrentRow.Tag;
  Action sync=()=>{string id=selected();long n;if(id!=null){cost.Value=extra.basis15.TryGetValue(prefix+id,out n)?n:0;title.Text=Name13(id)+"    /    Average cost per copy";}};
  Action fill=()=>{
   var prev=selected();grid.Rows.Clear();long total=items.Sum(x=>Math.Max(0,x.Price)),net=0;int known=0,idx=0;double risk=0;
   foreach(var g in items.GroupBy(x=>x.id).OrderByDescending(a=>a.Sum(i=>i.Price))){
    var x=g.First();long n;bool has=extra.basis15.TryGetValue(prefix+x.id,out n)&&x.Price>0;
    long profit=(x.Price-n)*g.Count();if(has){known+=g.Count();net+=profit;}
    double weight=Math.Max(0,x.Price)*g.Count()/(double)Math.Max(1,total);
    int score=(int)Math.Round(40*weight+(x.projected?35:x.hyped?20:0)+(x.d<2?15:0)+(x.t==0||x.t==1?10:0));
    risk+=weight*score;
    int row=grid.Rows.Add(x.name,g.Count(),Market.Number(x.Price),has?Num(n):"-",has?Delta13(profit):"-",weight.ToString("P1"),score);
    grid.Rows[row].Tag=x.id;if(prev==x.id)idx=row;
   }
   if(grid.Rows.Count>0)grid.CurrentCell=grid.Rows[idx].Cells[0];sync();
   summary.Text="Open P/L   "+Delta13(net)+"    /    "+known+" of "+items.Count+" copies costed      Portfolio risk   "+(total>0?risk.ToString("0")+"/100":"-")+"\nWeighted by estimated value. Risk factors include concentration, projection or hype, low or unknown demand and weak trends.";
  };
  grid.SelectionChanged+=(s,e)=>sync();
  Action<bool> set=clear=>{var id=selected();if(id==null||currentUid<=0)return;if(clear)extra.basis15.Remove(prefix+id);else extra.basis15[prefix+id]=(long)cost.Value;SaveInputs();fill();};
  Do("Save cost",200,50,130,()=>set(false)).Enabled=currentUid>0;
  Do("Clear cost",340,50,130,()=>set(true)).Enabled=currentUid>0;
  Note(currentUid>0?currentUser+"   /   Includes held copies":"Load a Planner account first.",490,52,390);
  fill();toolFoot.Text="Costs stay with this account and item until changed. Update your average after buying or trading copies.";
 }
 static string Flag15(Item x,long old){
  if(x.projected)return "Projected";
  if(x.hyped)return "Hyped";
  if(old>0&&x.rap>=old*1.25)return "RAP spike";
  if(x.value>0&&x.rap>=x.value*1.35)return "High RAP";
  return "-";
 }
 void Radar15(){
  LoadFrames();
  var start=frames.FirstOrDefault();
  Func<Item,string> flag=x=>Flag15(x,start==null?-1:start.Get(x.id,1));
  var rated=db.Values.Where(x=>x.t>=0&&x.t<=3).ToArray();
  int up=rated.Count(x=>x.t==3),down=rated.Count(x=>x.t==0);
  Note("Market breadth    /    "+up+" rising     "+down+" falling     "+(rated.Length==0?"No trend data":((up-down)*100d/rated.Length).ToString("+0.0;-0.0;0")+"% net of rated items"),16,6,856,39,true);
  var query=Place(desk,new TextBox(),16,53,221,28);
  var mode=Place(desk,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},247,51,198,30);
  mode.Items.AddRange(new[]{"All by estimate","Risk flags","RAP below Value","Newest limiteds","High demand","Rising","Falling","Watched"});mode.SelectedIndex=0;
  var basis=Place(desk,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},455,51,108,30);
  basis.Items.AddRange(new[]{"Estimate","Value","RAP"});basis.SelectedIndex=0;
  var lo=NumberBox(572,51,137,0,10000000000m,0);Note("to",715,48,26);
  var hi=NumberBox(746,51,134,0,10000000000m,10000000000m);
  var grid=Sheet(96,352,"Item","Value","RAP","V vs RAP","Demand","Trend","Flag","Limited");
  var label=Note("",16,460,457,49);
  Action update=()=>{
   var list=db.Values.AsEnumerable();
   if(query.Text.Trim()!="")list=Item.Find(list,query.Text);
   Func<Item,long> price=x=>basis.SelectedIndex==1?x.value:basis.SelectedIndex==2?x.rap:x.Price;
   list=list.Where(x=>price(x)>=lo.Value&&price(x)<=hi.Value).OrderByDescending(price);
   switch(mode.SelectedIndex){
    case 1:list=list.Where(x=>flag(x)!="-");break;
    case 2:list=list.Where(x=>x.rap>0&&x.rap<x.value&&!x.projected).OrderBy(x=>x.rap/(double)x.value);break;
    case 3:list=list.Where(x=>x.limitedSince>0&&x.limitedSince<=Reading.Now).OrderByDescending(x=>x.limitedSince);break;
    case 4:list=list.Where(x=>x.d>=3);break;
    case 5:list=list.Where(x=>x.t==3);break;
    case 6:list=list.Where(x=>x.t==0);break;
    case 7:list=list.Where(x=>stars.Contains(x.id));break;
   }
   var rows=list.ToArray();grid.Rows.Clear();
   foreach(var x in rows.Take(250)){
    int i=grid.Rows.Add(x.name,Market.Number(x.value),Market.Number(x.rap),Pct(PriceChange(x.rap,x.value)),x.Demand,x.Trend,flag(x),x.limitedSince>0&&x.limitedSince<=Reading.Now?Day15(x.limitedSince).ToString("MMM d yy"):"-");
    grid.Rows[i].Tag=x;
   }
   label.Text=grid.Rows.Count+" of "+rows.Length+" matches    /    Search by name, acronym or ID";
  };
  query.TextChanged+=(s,e)=>update();mode.SelectedIndexChanged+=(s,e)=>update();basis.SelectedIndexChanged+=(s,e)=>update();
  lo.ValueChanged+=(s,e)=>update();hi.ValueChanged+=(s,e)=>update();
  Do("Price history",485,464,186,()=>{if(grid.CurrentRow!=null){focusItem=(Item)grid.CurrentRow.Tag;extra.query=focusItem.id;SelectTool(11);}});
  Do("Open Market",684,464,196,()=>{if(grid.CurrentRow!=null)GoMarket((Item)grid.CurrentRow.Tag);});
  update();toolFoot.Text="Flags include RAP up 25% since the oldest saved sample or 35% above Value. Check listings before judging a deal.";
 }
 void Candles15(){
  if(focusItem==null){Note("Refresh prices, then select a limited.",16,10,850);return;}
  LoadFrames();var id=focusItem.id;
  var groups=frames.Where(f=>f.Get(id,1)>0).GroupBy(f=>Day15(f.time)).Select(g=>new{
   date=g.Key,open=g.First().Get(id,1),close=g.Last().Get(id,1),high=g.Max(f=>f.Get(id,1)),low=g.Min(f=>f.Get(id,1)),d=(int)g.Last().Get(id,2),count=g.Count()
  }).Reverse().Take(30).Reverse().ToArray();
  Note(focusItem.name+"    /    Daily RAP    /    "+groups.Length+" recorded days",16,5,855,38,true);
  var chart=Place(desk,new Panel(),16,48,864,205);
  chart.Paint+=(s,e)=>{
   if(groups.Length==0){TextRenderer.DrawText(e.Graphics,"Refresh the catalog to start capturing price history.",chart.Font,new Point(12,55),themes[7][3]);return;}
   long max=groups.Max(v=>v.high),min=groups.Min(v=>v.low);
   Func<long,int> y=n=>12+(int)((max-n)*(double)(chart.Height-44)/Math.Max(1,max-min));
   int dx=Math.Max(1,(chart.Width-92)/groups.Length);
   TextRenderer.DrawText(e.Graphics,Num(max),chart.Font,new Point(0,0),themes[7][4]);
   if(min!=max)TextRenderer.DrawText(e.Graphics,Num(min),chart.Font,new Point(0,y(min)-9),themes[7][4]);
   for(int i=0;i<groups.Length;i++){
    var v=groups[i];int x=84+dx*i+dx/2,w=Math.Max(2,Math.Min(dx/2,24));
    using(var pen=new Pen(themes[7][v.close==v.open?5:v.close>v.open?6:7],2)){
     e.Graphics.DrawLine(pen,x,y(v.high),x,y(v.low));
     e.Graphics.FillRectangle(pen.Brush,x-w/2,Math.Min(y(v.open),y(v.close)),w,Math.Max(2,Math.Abs(y(v.open)-y(v.close))));
    }
    if(i%Math.Max(1,(int)Math.Ceiling(65d/dx))==0)TextRenderer.DrawText(e.Graphics,v.date.ToString("M/d"),chart.Font,new Point(x-16,chart.Height-25),themes[7][4]);
   }
  };
  var grid=Sheet(268,244,"Day","Open","High","Low","Close","Demand","Samples");
  foreach(var v in groups.Reverse())grid.Rows.Add(v.date.ToShortDateString(),Num(v.open),Num(v.high),Num(v.low),Num(v.close),new Item{d=v.d}.Demand,v.count);
  toolFoot.Text="Local snapshots only. One sample gives a flat candle. Older snapshots have no demand rating.";
 }

 void Goals15(){
  var ids=extra.goals15.ToList();
  if(!String.IsNullOrEmpty(goalId)&&!ids.Contains(goalId))ids.Insert(0,goalId);
  long total=Holdings.Sum(x=>Math.Max(0,x.Price));
  Note("Planner estimate   "+Num(total)+"    /    Select a limited above to track a goal.",16,10,860,43,true);
  var grid=Sheet(110,337,"Item","Value","RAP","Est. gap","Progress","Owned","Primary");
  Func<string> selected=()=>grid.CurrentRow==null?null:grid.CurrentRow.Tag as string;
  Action refreshGoals=()=>{
   grid.Rows.Clear();
   foreach(string id in ids){
    Item x;db.TryGetValue(id,out x);long price=x==null?0:x.Price;
    int i=grid.Rows.Add(Name13(id),x==null?"-":Market.Number(x.value),x==null?"-":Market.Number(x.rap),price>0?Num(Math.Max(0,price-total)):"-",price>0?Math.Min(1,total/(double)price).ToString("P1"):"-",Holdings.Count(v=>v.id==id),id==goalId?"Yes":"");
    grid.Rows[i].Tag=id;
   }
   extra.goals15=ids.ToArray();SaveInputs();
  };
  Do("Add goal",16,59,170,()=>{if(focusItem!=null&&!ids.Contains(focusItem.id)){ids.Add(focusItem.id);refreshGoals();}});
  Do("Set primary",196,59,170,()=>{if(selected()!=null&&db.ContainsKey(selected())){goalId=selected();refreshGoals();}});
  Do("Remove",376,59,161,()=>{var id=selected();if(id==null)return;ids.Remove(id);if(id==goalId)goalId="";refreshGoals();});
  Do("Open Market",547,59,155,()=>{if(selected()!=null&&db.ContainsKey(selected()))GoMarket(db[selected()]);});
  Do("Plan route",712,59,168,()=>{if(selected()!=null&&db.ContainsKey(selected())){goalId=selected();refreshGoals();OpenTools(4);}});
  Note("Plan route sets the selected item as the primary goal. Progress compares your full Planner to each goal separately.",16,454,854,65);
  toolFoot.Text="Includes held copies and manual edits. RAP fills missing Value. Progress does not guarantee a trade.";
  refreshGoals();
 }
}
