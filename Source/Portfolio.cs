using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Diagnostics;
using Dict=System.Collections.Generic.Dictionary<string,object>;

partial class TradeLens {
 NumericUpDown NumberBox(int x,int y,int w,decimal min,decimal max,decimal value){
  return Place(desk,new NumericUpDown{Minimum=min,Maximum=max,Value=Math.Max(min,Math.Min(max,value)),ThousandsSeparator=true,Font=new Font("Segoe UI",11)},x,y,w,30);
 }
 TextBox Entry(string text,int x,int y,int w,Action<string> set,bool secret=false){
  var box=Place(desk,new TextBox{Text=text,UseSystemPasswordChar=secret,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",11)},x,y,w,31);
  box.TextChanged+=(s,e)=>set(box.Text.Trim());return box;
 }
 CheckBox Option(string name,bool value,int x,int y,int w,Action<bool> set){
  var box=Place(desk,new CheckBox{Text=name,Checked=value,ForeColor=ink},x,y,w,31);
  box.CheckedChanged+=(s,e)=>set(box.Checked);return box;
 }
 void Comparison(){
  if(frames.Count==0)LoadFrames();
  var grid=Sheet(70,282,"Item","Value","RAP","Demand","Trend","Score","RAP move","Risk");
  var note=Note("Add up to eight items to compare them side by side.",16,363,855,125);
  Action describe=()=>{
   if(grid.CurrentRow==null)return;
   var x=(Item)grid.CurrentRow.Tag;if(x==null)return;
   var history=frames.Select(f=>f.Get(x.id,1)).Where(v=>v>0).ToArray();
   string result="Collect at least four RAP readings for a one-step scenario.";
   if(history.Length>=4){
    var moves=history.Skip(1).Select((v,i)=>(double)v/history[i]-1).OrderBy(n=>n).ToArray();
    double mid=(moves[(moves.Length-1)/2]+moves[moves.Length/2])/2;
    int same=moves.Count(n=>Math.Sign(n)==Math.Sign(mid));
    result="If the median move repeats, RAP would be "+(x.rap*(1+mid)).ToString("N0")+" ("+Pct(mid*100)+"). "+same+" of "+moves.Length+" changes share that direction.";
   }
   note.Text=x.name+"   •   "+(x.projected?"Projected":x.hyped?"Hyped":"No catalog risk flag")+"\n"+result+"\nLocal intervals vary. This scenario is not a probability or a guaranteed price.";
  };
  Action refreshRows=()=>{
   grid.Rows.Clear();foreach(var id in extra.compare.Where(db.ContainsKey)){
    var x=db[id];var move=frames.Count<2?null:PriceChange(frames[frames.Count-2].Get(id,1),x.rap);
    int i=grid.Rows.Add(x.name,Market.Number(x.value),Market.Number(x.rap),x.Demand,x.Trend,Score(x),Pct(move),x.projected?"Projected":x.hyped?"Hyped":move>=15?"RAP spike":"—");
    grid.Rows[i].Tag=x;
   }describe();
  };
  grid.CurrentCellChanged+=(s,e)=>describe();
  Do("Add selected item",16,17,194,()=>{extra.compare=extra.compare.Concat(new[]{focusItem.id}).Distinct().Take(8).ToArray();refreshRows();});
  Do("Remove row",224,17,150,()=>{if(grid.CurrentRow!=null){string id=((Item)grid.CurrentRow.Tag).id;extra.compare=extra.compare.Where(a=>a!=id).ToArray();note.Text="";refreshRows();}});
  Do("Use watchlist",388,17,158,()=>{extra.compare=stars.Where(db.ContainsKey).Take(8).ToArray();refreshRows();});
  Do("Clear",559,17,100,()=>{extra.compare=new string[0];note.Text="";refreshRows();});
  refreshRows();toolFoot.Text="A RAP spike means an increase of at least 15% between the last two snapshots. Click a row for details.";
 }
 void Heatmap(){
  if(frames.Count==0)LoadFrames();
  Note("Largest moves   /   "+metric.Text,16,7,470,39,true);
  Do("Switch RAP / Value",663,11,211,()=>{metric.SelectedIndex=1-metric.SelectedIndex;SelectTool(3);});
  var list=db.Values.Where(x=>Movement(x).HasValue&&Movement(x)!=0).OrderByDescending(x=>Math.Abs(Movement(x).Value)).Take(30).ToArray();
  if(list.Length==0)Note("No moves recorded. Load two different price snapshots with Refresh, at least 90 seconds apart.",18,82,816,75);
  int j=0;
  foreach(var x in list){
   double v=Movement(x).Value;int n=j++;
   var b=Act(desk,x.name+"\n"+Pct(v),16+(n%5)*173,61+(n/5)*75,166,68,()=>{marketPick=x.id;marketQuery.Clear();marketView.SelectedIndex=0;OpenMarket();});
   b.Font=new Font("Segoe UI",9,FontStyle.Bold);b.AutoEllipsis=true;
   int k=(int)Math.Min(120,Math.Abs(v)*6);b.Tag=v>0?Color.FromArgb(15,85+k,64):Color.FromArgb(106+k,38,54);
  }
  toolFoot.Text="Brighter tiles show larger moves. Select a tile to open its Market chart.";
 }
 void Portfolio(){
  long total=Holdings.Sum(x=>x.Price);
  var readings=Reading.Merge(Reading.Load(HistoryPath(currentUid))).Where(r=>r.value>0).ToArray();
  Note("Planner estimate   "+Num(total)+"    /    "+Holdings.Count+" copies",16,5,865,40,true);
  var grid=Sheet(111,212,"Item","Copies","Weight","Estimate","Score","Review");
  foreach(var g in Holdings.GroupBy(x=>x.id).OrderByDescending(z=>z.Sum(x=>x.Price))){
   var x=g.First();long amount=g.Sum(a=>a.Price);double weight=amount*100.0/total;
   string advice=!owned.Any(i=>i.id==x.id)?"On hold":x.projected?"Check projection":x.hyped?"Review hype":x.t==1||x.t==0?"Review trend":weight>=40?"Diversify":g.Count()>=2?"Consolidate":Score(x)>=75?"Hold candidate":"Compare demand";
   grid.Rows[grid.Rows.Add(x.name+HoldLabel(x.id),g.Count(),weight.ToString("0.0")+"%",Num(amount),Score(x),advice)].Tag=x;
  }
  var values=new List<string>();foreach(int days in new[]{1,7,30,0}){
   var last=readings.LastOrDefault();var before=days==0?readings.FirstOrDefault():readings.LastOrDefault(r=>r.time<=last.time-86400L*days);
   values.Add((days==0?"All":days+"d")+"   "+(before==null||before==last?"—":Evaluation.Signed(last.value-before.value)));
  }
  Note("Profile change   "+currentUser+"     "+String.Join("      ",values)+"\nRecorded account totals include deposits and withdrawals. They do not measure trading profit.",16,43,858,61);
  Item target;db.TryGetValue(goalId??"",out target);
  Note("Road to "+(target==null?"your dream item":target.name),16,328,844,35,true);
  Note("Gain per trade %",16,370,140);var rate=NumberBox(162,371,79,1,100,extra.profit);
  var steps=Note("",256,360,609,105);
  Action route=()=>{
   extra.profit=(int)rate.Value;
   if(target==null||total==0){steps.Text="Set a goal in Market and load Planner items first.";return;}
   long amt=total;int trades=0;var milestones=new List<string>();
   while(amt<target.Price&&trades<4000){
    amt+=(long)Math.Ceiling(amt*rate.Value/100m);trades++;
    if(trades<=3)milestones.Add(Num(amt));
   }
   steps.Text=trades==0?"Your estimated inventory covers the target.":Num(target.Price-total)+" to go   •   "+trades+" hypothetical trades\nFirst targets   "+String.Join(" → ",milestones)+"\nAssumes the whole portfolio compounds at the chosen rate.";
  };
  rate.ValueChanged+=(s,e)=>route();route();
  Do("Inspect selected",16,462,198,()=>{if(grid.CurrentRow!=null){marketPick=((Item)grid.CurrentRow.Tag).id;marketView.SelectedIndex=0;marketQuery.Clear();OpenMarket();}});
  var done=journal.Where(o=>o.completed).ToArray();
  Note("Manually completed   "+done.Length+"    •    Combined saved difference   "+Evaluation.Signed(done.Sum(o=>o.received-o.cost)),235,462,630);
  toolFoot.Text="Review labels use score, trend, duplicate copies and concentration. They are suggestions, not trade offers.";
 }
 void Backup12(){extra.undo12=new[]{extra.practice}.Concat(extra.undo12).Take(20).ToArray();}
 bool Undo12(){if(extra.undo12.Length==0)return false;extra.practice=extra.undo12[0];extra.undo12=extra.undo12.Skip(1).ToArray();return true;}
 bool PracticeSwap(){
  var inventory=extra.practice.ToList();var a=halves[0].Filled;var b=halves[1].Filled;
  if(a.Length==0||b.Length==0||halves.Any(h=>h.Cash!=0||h.usd.Value!=0))return false;
  foreach(var x in a)if(!inventory.Remove(x.id))return false;
  Backup12();inventory.AddRange(b.Select(x=>x.id));extra.practice=inventory.ToArray();return true;
 }
 void Practice(){
  var table=Sheet(96,235,"Item","Copies","Value","RAP","Total");
  var label=Note("",16,5,860,40,true);
  var note=Note("Build both sides in Trade Assistant. Apply the item-only trade here to simulate the swap.",16,339,852,62);
  Action update=()=>{
   table.Rows.Clear();
   foreach(var g in extra.practice.Where(db.ContainsKey).GroupBy(k=>k)){
    var x=db[g.Key];table.Rows[table.Rows.Add(x.name,g.Count(),Market.Number(x.value),Market.Number(x.rap),Num(x.Price*g.Count()))].Tag=x;
   }
   label.Text="Practice only   •   "+extra.practice.Length+" copies   •   Estimated "+Num(extra.practice.Where(db.ContainsKey).Sum(k=>db[k].Price));
  };
  Do("Add one copy",16,48,167,()=>{Backup12();extra.practice=extra.practice.Concat(new[]{focusItem.id}).ToArray();update();});
  Do("Remove one",196,48,154,()=>{if(table.CurrentRow!=null){Backup12();var a=extra.practice.ToList();a.Remove(((Item)table.CurrentRow.Tag).id);extra.practice=a.ToArray();update();}});
  Do("Copy Planner",365,48,173,()=>{if(extra.practice.Length==0||MessageBox.Show("Replace your practice items with a copy of Planner?","TradeLens",MessageBoxButtons.YesNo)==DialogResult.Yes){Backup12();extra.practice=Holdings.Select(x=>x.id).ToArray();update();}});
  Do("Reset practice",552,48,168,()=>{if(MessageBox.Show("Clear practice items?","TradeLens",MessageBoxButtons.YesNo)==DialogResult.Yes){Backup12();extra.practice=new string[0];update();}});
  Do("Undo",734,48,141,()=>{note.Text=Undo12()?"Previous simulation restored.":"No changes to undo.";update();});
  Do("Build a trade",16,414,167,OpenAssistant);
  Do("Apply Assistant trade",197,414,222,()=>{long before=extra.practice.Where(db.ContainsKey).Sum(k=>db[k].Price);note.Text=PracticeSwap()?"Swap applied   /   "+Evaluation.Signed(extra.practice.Where(db.ContainsKey).Sum(k=>db[k].Price)-before)+" estimated. Planner is unchanged.":"Include items on both sides, remove currency, and check that you have every outgoing copy.";update();});
  Note("Give   "+String.Join(", ",halves[0].Filled.Select(x=>x.name))+"\nGet     "+String.Join(", ",halves[1].Filled.Select(x=>x.name)),16,455,845,63);
  update();toolFoot.Text="No Roblox action is performed. Your practice inventory is saved separately.";
 }
}
