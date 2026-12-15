using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Diagnostics;
partial class TradeLens {
 void Share13(string title,string line1,string line2,string result){
  using(var save=new SaveFileDialog{Filter="PNG image|*.png",FileName="TradeLens-card.png"}){
   if(save.ShowDialog(center13)!=DialogResult.OK)return;
   try{
    using(var b=new Bitmap(1200,630))using(var g=Graphics.FromImage(b)){
     g.Clear(bg);g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
     using(var brush=new SolidBrush(panel))g.FillRectangle(brush,44,126,1112,342);
     Action<string,int,int,Color> line=(text,y,pt,color)=>{
      using(var f=new Font("Segoe UI",pt,FontStyle.Bold))using(var brush=new SolidBrush(color))
      using(var fmt=new StringFormat{Trimming=StringTrimming.EllipsisCharacter})
       g.DrawString(text,f,brush,new RectangleF(80,y,1040,126),fmt);
     };
     line("TradeLens    /    "+title,36,27,mint);line(line1,153,22,ink);line(line2,300,22,ink);line(result,500,29,mint);
     b.Save(save.FileName,System.Drawing.Imaging.ImageFormat.Png);
    }
    Tell13("Saved PNG. No account details included.");
   }catch{Tell13("Could not save PNG.");}
  }
 }
 string Risk13(SavedOffer o){
  if(o.Reprice(db)==null)return "—";
  var items=o.take.Select(id=>db[id]).ToArray();if(items.Length==0)return "—";
  return Math.Min(100,(int)Math.Round(items.Average(x=>100-Score(x)+(x.projected?35:0)+(x.hyped?15:0)))).ToString()+"/100";
 }
 void Viewer13(){
  Head13("Trade Viewer","Local offers only. Scan a trade, confirm the items in Assistant and click Save offer.");
  Caption(page13,"Find",20,88,44,32,10,muted,true);var filter=Field13("",68,92,262);filter.AccessibleName="Search saved offers";
  Do13("Scan screenshot",342,86,161,()=>Leave13(()=>{OpenAssistant();OpenScan(null,null);}));
  Do13("Roblox inbox",514,86,142,()=>Process.Start(new ProcessStartInfo("https://www.roblox.com/trades"){UseShellExecute=true}));
  Do13("Journal",667,86,135,()=>Leave13(JournalDialog));
  var table=Place(page13,new DataGridView{ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,BorderStyle=BorderStyle.None,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=true,EnableHeadersVisualStyles=false,ColumnHeadersHeight=32,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill},20,137,782,162);
  foreach(var title in new[]{"Status","Give","Receive","Saved +/-","Now +/-","Risk","Verdict"})table.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=title,FillWeight=title=="Give"||title=="Receive"?153:87,SortMode=DataGridViewColumnSortMode.NotSortable});
  table.RowTemplate.Height=33;
  var text=Body13(310,118);Func<SavedOffer> pick=()=>table.CurrentRow==null?null:table.CurrentRow.Tag as SavedOffer;
  Action describe=()=>{
   var o=pick();if(o==null){text.Text="No matching saved trades. Use Scan screenshot or save an offer in Trade Assistant.";return;}
   var now=o.Reprice(db);text.Lines=new[]{FormatTime13(o.stamp)+"   /   Give "+o.namesA+" + "+o.money[0]+" R$    →    Receive "+o.namesB+" + "+o.money[2]+" R$",
    now==null?"Missing catalog prices.":(o.declined?"If accepted at today's prices   ":"Net today   ")+Delta13(now.delta)+"    /    "+String.Join("  ",now.notes.ToArray()),
    "Ctrl-click rows to compare. Higher risk means weaker receiving-side scores, projections or hype."};
   if(table.SelectedRows.Count>1)text.Lines=table.SelectedRows.Cast<DataGridViewRow>().Select(r=>r.Tag as SavedOffer).Where(z=>z!=null&&z.Reprice(db)!=null).OrderByDescending(z=>z.Reprice(db).delta).Select(z=>Delta13(z.Reprice(db).delta)+"   /   Risk "+Risk13(z)+"    "+z.namesA+" → "+z.namesB).ToArray();
  };
  Action reload=()=>{
   table.Rows.Clear();
   foreach(var o in Trades13()){
    string status=o.completed?"Completed":o.declined?"Declined":o.template?"Template":"Saved";
    if((status+" "+o.namesA+" "+o.namesB).IndexOf(filter.Text,StringComparison.OrdinalIgnoreCase)<0)continue;
    var now=o.Reprice(db);
    var row=table.Rows[table.Rows.Add(status,o.namesA,o.namesB,Delta13(o.received-o.cost),now==null?"—":Delta13(now.delta),Risk13(o),now==null?"—":now.verdict)];row.Tag=o;
    if(now!=null)row.Cells[4].Style.ForeColor=now.delta>0?themes[1][6]:now.delta<0?themes[1][8]:ink;
   }
   describe();
  };
  table.SelectionChanged+=(s,e)=>describe();filter.TextChanged+=(s,e)=>reload();reload();
  Action<bool> use=counter=>{var o=pick();if(o==null||o.Reprice(db)==null)return;Leave13(()=>{RecallOffer(o);if(counter){OpenStudio();Counter12();}else OpenAssistant();});};
  Do13("Use offer",20,440,145,()=>use(false));Do13("Counter",176,440,135,()=>use(true));
  foreach(var k in new[]{0,1,2}){
   int key=k;Do13(new[]{"Completed","Declined","Template"}[k],322+162*k,440,154,()=>{
    var o=pick();if(o==null)return;bool on=!(key==0?o.completed:key==1?o.declined:o.template);
    o.completed=key==0&&on;o.declined=key==1&&on;o.template=key==2&&on;SaveInputs();reload();
   });
  }
  Do13("Share PNG",20,490,145,()=>{var o=pick();if(o==null)return;var n=o.Reprice(db);if(n!=null)Share13("Trade result","Give   "+o.namesA+" + "+o.money[0]+" R$","Receive   "+o.namesB+" + "+o.money[2]+" R$",n.verdict+"    /    "+Delta13(n.delta)+" estimated today");});
  Caption(page13,"Click a status again to reset it. Saved +/- uses original prices. Now +/- uses current prices.",177,487,626,44,9,muted);
 }
 void Ideas13(){
  Head13("Trade ideas","Uses available Planner copies, including manual additions. Prices and risk scores are estimates.");
  var b=Book(currentUid);var style=Place(page13,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},20,95,250,32);
  style.Items.AddRange(new[]{"Conservative","Balanced","Aggressive"});style.SelectedIndex=b.style;
  style.SelectedIndexChanged+=(s,e)=>{b.style=style.SelectedIndex;SaveInputs();Show13(4);};
  Do13("Choose dream item",284,88,183,()=>Leave13(()=>Insights(2)));
  Do13("My market",480,88,143,()=>Leave13(()=>{marketQuery.Clear();marketView.SelectedIndex=7;OpenMarket();}));
  Do13("Optimizer",636,88,166,()=>Leave13(()=>Insights(1)));
  var body=Body13(143,322);int limit=new[]{2,5,10}[b.style];
  var pool=db.Values.Where(x=>x.Price>0&&!Blocked(x)&&!x.projected&&(b.style!=0||!x.hyped&&x.d>=2&&x.t>=2)).ToArray();
  var mine=Unlocked().Where(x=>x.Price>0).OrderByDescending(x=>x.Price).ToArray();
  var lines=new List<string>{"TARGETS    /    "+limit+"% gap"};
  Func<Item[],string> names=a=>String.Join(" + ",a.Select(x=>x.name));
  Action<string,Draft12,int> offer=(label,draft,x)=>{
   if(draft==null){lines.Add(label+"    No match within this gap.");return;}
   lines.Add(label+"    "+names(draft.give)+" → "+names(draft.take)+"    "+Delta13(draft.Gain));
   Do13("Review "+label.ToLower(),x,481,233,()=>Leave13(()=>{RecallOffer(draft.ToOffer());OpenAssistant();}));
  };
  Func<Item[],int,Draft12> best=(a,n)=>{
   if(a.Length==0)return null;
   var m=new Market(a,pool,Percent(spread),limit,true,n,true);
   var pick=m.picks.FirstOrDefault();return pick==null?null:new Draft12(a,pick.items,0,0,"Planner");
  };
  var up=Enumerable.Range(2,Math.Max(0,Math.Min(4,mine.Length)-1)).Select(n=>best(mine.Take(n).ToArray(),1)).Where(d=>d!=null).OrderByDescending(d=>d.Gain).FirstOrDefault();
  offer("Upgrade",up,20);offer("Downgrade",best(mine.Take(1).ToArray(),0),270);
  Item target;long total=Holdings.Sum(x=>x.Price);
  if(db.TryGetValue(goalId??"",out target)&&target.Price>0){
   lines.Add("\r\nROADMAP    /    "+target.name+"    "+Num(Math.Max(0,target.Price-total))+" remaining");
   long step=total;
   for(int i=1;i<=3&&step<target.Price;i++){
    long aim=step+(target.Price-step)/(4-i);var next=pool.Where(x=>x.Price>step&&x.Price<target.Price).OrderBy(x=>Math.Abs(x.Price-aim)).FirstOrDefault();
    if(next==null)break;step=next.Price;lines.Add("Milestone "+i+"    "+next.name+"    "+Num(step));
   }
   lines.Add("Goal    "+target.name+"    "+Num(target.Price)+"   /   Milestones are value targets, not guaranteed trades.");
  }
  var ranked=Holdings.GroupBy(x=>x.id).Select(g=>g.First()).OrderByDescending(Score).ToList();
  lines.Add("\r\nKEEP CANDIDATES    /    Score 70+");lines.AddRange(ranked.Where(x=>Score(x)>=70&&!x.projected).Take(5).Select(x=>x.name+"    "+Score(x)+"    "+x.Demand+" demand"));
  lines.Add("\r\nREVIEW FOR EXIT    /    Risk or low score");lines.AddRange(ranked.Where(x=>Score(x)<50||x.hyped||x.projected||x.t==0).Reverse().Take(6).Select(x=>x.name+"    "+Score(x)+"    "+x.Trend+"    "+Risk12(new[]{x})));
  body.Lines=lines.ToArray();
 }
}
