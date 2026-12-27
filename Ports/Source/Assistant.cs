using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

class Evaluation {
 public string verdict;
 public long cost,received,delta;
 public List<string> notes=new List<string>();
 public static string Signed(long n){return n.ToString("+#,0;-#,0;0");}
 public static long Net(long n){return n*7/10;}
 public static string QualityNote(Item[] a,Item[] b,long cost,long delta,long send,long ask){
  if(a.Length==b.Length)return "Equal item count. This is a sidegrade.";
  bool up=a.Length>b.Length;
  string kind=up?"upgrade":"downgrade";
  string why;bool good=false;
  bool rated=a.Concat(b).All(x=>x.d>=0&&x.d<=4);
  Func<Item[],double> demand=items=>items.Sum(x=>x.Price*(double)x.d)/items.Sum(x=>x.Price);
  double change=rated?demand(b)-demand(a):0;
  long hurdle=(cost*2+99)/100;
  if(Net(send)*2>a.Sum(x=>x.Price)||Net(ask)*2>b.Sum(x=>x.Price))why="Robux may exceed the trade limit. Adjust the amount before comparing.";
  else if(b.Any(x=>x.projected))why="You would receive a projected item. Its price may overstate what you can trade it for.";
  else if(delta*100< -2*cost)why="You would lose more than 2% of your offer after fees.";
  else if((change<=-0.75||b.Any(x=>x.t==0||x.t==1||x.hyped))&&delta*100<5*cost)
   why=(change<=-0.75?"Demand drops substantially.":"An incoming item is falling, unstable or hyped.")+" The return falls short of a 5% risk buffer.";
  else if(up){
   good=delta>=0||change>=0.5;
   why=delta>=0?"You consolidate into fewer items without giving up estimated value.":good?"A small premium buys stronger demand.":"You pay a premium without a clear improvement in demand.";
  }else{
   good=delta>=hurdle||(change>=0.5&&delta>=0);
   why=delta>=hurdle?"You gain at least 2% for taking more items.":good?"Stronger demand offsets the extra items without a loss in value.":"Taking more items brings no clear demand advantage. Aim for "+(hurdle-delta).ToString("N0")+" more in estimated value to reach a 2% gain.";
  }
  return (good?"Good ":"Bad ")+kind+" ("+a.Length+" → "+b.Length+"). "+why;
 }

 public Evaluation(Item[] a,Item[] b,long send,long ask){
  cost=a.Sum(i=>i.Price)+send;received=b.Sum(i=>i.Price)+Net(ask);delta=received-cost;
  if(a.Length==0||b.Length==0){verdict="Incomplete";return;}
  verdict=Math.Abs(delta)*100<=2*cost?"Fair":delta>0?"Win":"Loss";
  notes.Add("You give "+cost.ToString("N0")+" and receive "+received.ToString("N0")+" in estimated value. "+(verdict=="Fair"?"The difference is within 2% of your offer.":delta>0?"The return exceeds your offer by "+delta.ToString("N0")+".":"You would need "+(-delta).ToString("N0")+" more in return to break even."));
  var both=a.Concat(b).ToArray();
  if(both.Any(i=>i.projected))notes.Add("Projected item — "+String.Join(", ",both.Where(i=>i.projected).Select(i=>i.name).Distinct())+". Recent sales may inflate the estimate. Verify before trading.");
  if(both.Any(i=>i.value<=0))notes.Add("RAP substitutes for missing Value on "+both.Count(i=>i.value<=0)+" item(s). The estimate may shift with recent sales.");
  if(send+ask>0){
   notes.Add("You spend "+send.ToString("N0")+" and receive about "+Net(ask).ToString("N0")+" of "+ask.ToString("N0")+" after the 30% fee.");
   if(Net(send)*2>a.Sum(i=>i.Price)||Net(ask)*2>b.Sum(i=>i.Price))notes.Add("The Robux amount may exceed Roblox’s 50% limit. Verify the offer in Roblox.");
  }
  if(both.All(i=>i.rap>0)){
   long rap=b.Sum(x=>x.rap)-a.Sum(x=>x.rap);
   notes.Add("Item RAP changes by "+Signed(rap)+" before Robux."+(rap*1.0*delta<0?" RAP and estimated value point in opposite directions.":""));
  }
  if(both.All(x=>x.d>=0&&x.d<=4)){
   Func<Item[],double> demand=xs=>xs.Sum(x=>x.Price*(double)x.d)/xs.Sum(x=>x.Price);
   var diff=demand(b)-demand(a);
   if(Math.Abs(diff)>=0.2){
    var outgoing=a.OrderByDescending(x=>x.Price).First();var incoming=b.OrderByDescending(x=>x.Price).First();
    notes.Add("Largest items by value — "+outgoing.name+" ("+outgoing.Demand+" demand) for "+incoming.name+" ("+incoming.Demand+" demand).");
   }
   notes.Add(Math.Abs(diff)<0.2?"The two sides have similar value-weighted demand.":diff>0?"Incoming items have stronger value-weighted demand and may be easier to trade.":"Incoming items have lower value-weighted demand and may take longer to trade.");
  }else notes.Add("Some demand ratings are missing, so the two sides cannot be reliably compared for demand.");
  foreach(var x in b.Where(x=>x.t==0||x.t==1||x.t==4||x.hyped).Distinct())notes.Add(x.name+" has "+(x.hyped?"a hype flag":"a "+x.Trend.ToLower()+" trend")+". Check its recent sales.");
  notes.Insert(0,QualityNote(a,b,cost,delta,send,ask));
  if(cost>0){
   double pct=delta*100d/cost;
   int penalty=b.Any(x=>x.projected)?20:b.Any(x=>x.hyped)?5:0;
   double grade=pct-penalty;
   string letter=grade>=10?"S+":grade>=7?"S":grade>=3?"A":grade>=-2?"B":grade>=-5?"C":grade>=-10?"D":"F";
   notes.Insert(1,"Grade "+letter+"    /    "+pct.ToString("+0.0;-0.0;0")+"% estimated return"+(penalty==0?".":" minus "+penalty+" points for incoming "+(penalty==20?"projection.":"hype.")));
  }
 }
}
partial class TradeLens {
 static Color green=Color.FromArgb(111,221,117),red=Color.FromArgb(255,96,100),tile=Color.FromArgb(37,40,45);
 NumericUpDown premium;Label targetPrice;
 Panel assistant,picker;Button assistTab;Label verdict,difference;TextBox reasons,filter;
 ListBox pickerList;int side,slot;bool changing,wasDemo;
 class Half {
  public Item[] items=new Item[4];
  public Button[] cells=new Button[4];public Label title,estimate,totals,net;
  public NumericUpDown robux,usd;
  public Item[] Filled {get{return items.Where(x=>x!=null).ToArray();}}
  public long Cash {get{return (long)robux.Value;}}
 }
 Half[] halves={new Half(),new Half()};
 T Place<T>(Control parent,T c,int x,int y,int w,int h) where T:Control{
  c.SetBounds(x,y,w,h);parent.Controls.Add(c);return c;
 }
 Label Caption(Control p,string text,int x,int y,int w,int h,float n,Color color,bool bold=false){
  return Place(p,new Label{Text=text,Font=new Font("Segoe UI",n,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=color,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,UseMnemonic=false},x,y,w,h);
 }
 Button Act(Control p,string text,int x,int y,int w,int h,Action fn){
  var b=Place(p,new Button{Text=text,FlatStyle=FlatStyle.Flat,BackColor=tile,ForeColor=ink,Cursor=Cursors.Hand,Font=new Font("Segoe UI",10,FontStyle.Bold),UseMnemonic=false},x,y,w,h);
  b.FlatAppearance.BorderColor=Color.FromArgb(53,57,65);b.Click+=(s,e)=>fn();return b;
 }
 NumericUpDown Amount(Control p,int x,bool usd){
  var input=Place(p,new NumericUpDown{Minimum=0,Maximum=1000000000,ThousandsSeparator=true,DecimalPlaces=usd?2:0,BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle},x,208,154,28);
  input.ValueChanged+=(s,e)=>EvaluateTrade();return input;
 }
 void SetupAssistant(){
  assistant=new Panel{Bounds=new Rectangle(0,60,ClientSize.Width,ClientSize.Height-60),BackColor=bg,Anchor=wide|AnchorStyles.Bottom,Visible=false};
  Controls.Add(assistant);assistant.SendToBack();
  for(int j=0;j<2;j++){
   int k=j;Half h=halves[k];
   var card=Place(assistant,new Panel{BackColor=panel},22+568*k,10,518,343);
   h.title=Caption(card,"",15,8,300,35,14,ink,true);
   Act(card,"−",426,10,34,31,()=>{int idx=Array.FindLastIndex(h.items,x=>x!=null);if(idx>=0)SetSlot(k,idx,null);});
   Act(card,"+",467,10,34,31,()=>{int idx=Array.IndexOf(h.items,null);if(idx>=0)OpenPicker(k,idx);});
   for(int i=0;i<4;i++){
    int ix=i;
    var b=Act(card,"+",15+i*124,53,116,137,()=>OpenPicker(k,ix));h.cells[i]=b;
    b.TextImageRelation=TextImageRelation.ImageAboveText;b.ImageAlign=ContentAlignment.MiddleCenter;b.MouseUp+=(s,e)=>{if(e.Button==MouseButtons.Right)SetSlot(k,ix,null);};
   }
   Caption(card,"Robux",15,205,65,29,10,muted,true);h.robux=Amount(card,82,false);
   Caption(card,"USD",268,205,58,29,10,muted,true);h.usd=Amount(card,344,true);
   QuickButtons(card,k);
   h.estimate=Caption(card,"",15,267,490,36,13,mint,true);
   h.totals=Caption(card,"",15,304,493,29,10,muted);
  }
  swapSides=Act(assistant,"⇄",545,138,40,40,Swap);
  SetupScan();SetupPersonal();
  var box=Place(assistant,new Panel{BackColor=panel},465,364,643,281);box.Anchor=wide|AnchorStyles.Bottom;
  verdict=Caption(box,"",14,7,180,39,15,ink,true);
  difference=Caption(box,"",196,7,198,39,10,ink,true);
  Act(box,"Use checked items",394,10,153,31,UseChecked).Font=quickFont;
  Act(box,"Reset",553,10,78,31,ClearTrade);
  reasons=Place(box,new TextBox{Multiline=true,ReadOnly=true,BorderStyle=BorderStyle.None,BackColor=panel,ForeColor=ink,ScrollBars=ScrollBars.Vertical,Font=new Font("Segoe UI",10.5f)},15,51,613,146);
  reasons.Anchor=wide|AnchorStyles.Bottom;
  Caption(box,"Target gain",14,200,93,35,10,muted,true).Anchor=low;
  premium=Place(box,new NumericUpDown{Minimum=0,Maximum=100,Value=5,Font=new Font("Segoe UI",10)},108,206,60,28);premium.Anchor=low;
  targetPrice=Caption(box,"",175,199,453,36,10,mint,true);targetPrice.Anchor=low;
  premium.ValueChanged+=(s,e)=>EvaluateTrade();
  Act(box,"Counter",14,241,117,33,()=>{OpenStudio();Counter12();}).Anchor=low;
  Act(box,"Overpay",137,241,100,33,()=>Insights(7)).Anchor=low;
  journalStatus=Caption(box,"",242,241,117,33,9,muted);journalStatus.Anchor=low;
  Act(box,"Save offer",363,241,118,33,()=>SaveOffer()).Anchor=low;
  Act(box,"Compare",490,241,138,33,JournalDialog).Anchor=low;
  picker=Place(assistant,new Panel{BackColor=tile,Visible=false},22,54,518,424);
  filter=Place(picker,new TextBox{BackColor=bg,ForeColor=ink,Font=new Font("Segoe UI",12),BorderStyle=BorderStyle.FixedSingle},14,14,365,32);
  Act(picker,"Close",388,12,114,33,()=>picker.Hide());
  Caption(picker,"Search name, acronym or ID. Click a result to select.",14,51,490,24,9,muted);
  pickerList=Place(picker,new ListBox{DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=46,BackColor=panel,BorderStyle=BorderStyle.None,IntegralHeight=false},14,80,488,330);
  pickerList.DrawItem+=(s,e)=>{
   if(e.Index<0||e.Index>=pickerList.Items.Count)return;
   var it=(Item)pickerList.Items[e.Index];var r=e.Bounds;
   using(var brush=new SolidBrush((e.State&DrawItemState.Selected)!=0?themes[3][9]:themes[3][10]))e.Graphics.FillRectangle(brush,r);
   e.Graphics.DrawImage(sample?Thumbs.Sample(it.id):Thumbs.Get(it.id),4,r.Y+3,40,40);
   TextRenderer.DrawText(e.Graphics,it.name,Font,new Rectangle(52,r.Y,r.Width-195,46),themes[3][3],TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis);
   TextRenderer.DrawText(e.Graphics,it.Price.ToString("N0")+(it.value<=0?" RAP":""),Font,new Rectangle(r.Width-139,r.Y,127,46),themes[3][5],TextFormatFlags.Right|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
  };
  filter.TextChanged+=(s,e)=>FindSlots();
  pickerList.MouseClick+=(s,e)=>{int i=pickerList.IndexFromPoint(e.Location);if(i>=0)SetSlot(side,slot,(Item)pickerList.Items[i]);};
  filter.KeyDown+=(s,e)=>{
   if(e.KeyCode==Keys.Escape)picker.Hide();
   else if(e.KeyCode==Keys.Enter&&pickerList.SelectedIndex>=0)SetSlot(side,slot,(Item)pickerList.SelectedItem);
   else if(e.KeyCode==Keys.Down||e.KeyCode==Keys.Up)pickerList.SelectedIndex=Math.Min(pickerList.Items.Count-1,Math.Max(0,pickerList.SelectedIndex+(e.KeyCode==Keys.Up?-1:1)));
   else return;e.SuppressKeyPress=true;
  };
  ClearTrade();
 }
 void OpenAssistant(){
  PresenceTab("Trade Assistant");
  planner.Visible=catalog.Visible=false;assistant.Visible=true;
  plannerTab.BackColor=searchTab.BackColor=panel;plannerTab.ForeColor=searchTab.ForeColor=ink;
  assistTab.BackColor=mint;assistTab.ForeColor=bg;HeaderColors(activeTab);RefreshPersonal();EvaluateTrade();
 }
 void OpenPicker(int k,int i){
  side=k;slot=i;FitPicker();filter.SelectAll();picker.Show();picker.BringToFront();FindSlots();filter.Focus();
 }
 void FindSlots(){
  string q=filter.Text.Trim().ToLowerInvariant();pickerList.BeginUpdate();pickerList.Items.Clear();
  pickerList.Items.AddRange(Item.Find(db.Values,q).ToArray());
  pickerList.EndUpdate();if(pickerList.Items.Count>0){pickerList.SelectedIndex=0;pickerList.TopIndex=0;}
 }
 void SetSlot(int k,int i,Item item){halves[k].items[i]=item;picker.Hide();DrawTrade();}
 void UseChecked(){
  if(CheckedHold()){MessageBox.Show("Held copies are for Planner previews. Uncheck them before importing an outgoing offer.");return;}
  var list=bag.Rows.Cast<DataGridViewRow>().Where(r=>true.Equals(r.Cells[0].Value)).Select(r=>(Item)r.Tag).ToArray();
  if(list.Length==0||list.Length>4){MessageBox.Show("Check one to four items on the Planner tab first.");return;}
  halves[0].items=new Item[4];list.CopyTo(halves[0].items,0);picker.Hide();DrawTrade();
 }
 void ClearTrade(){
  changing=true;foreach(var h in halves){h.items=new Item[4];h.usd.Value=h.robux.Value=0;}
  changing=false;picker.Hide();DrawTrade();
 }
 void Swap(){
  changing=true;var a=halves[0];var b=halves[1];var tmp=a.items;a.items=b.items;b.items=tmp;
  var t=a.usd.Value;a.usd.Value=b.usd.Value;b.usd.Value=t;t=a.robux.Value;a.robux.Value=b.robux.Value;b.robux.Value=t;
  changing=false;picker.Hide();DrawTrade();
 }
 void ReloadAssistant(){
  lookupSerial++;personalLoad.Enabled=true;picker.Hide();if(wasDemo!=sample){personalIds=null;personalName.Clear();personalFilter.Clear();}if(wasDemo!=sample){wasDemo=sample;ClearTrade();return;}
  foreach(var h in halves)for(int i=0;i<4;i++)if(h.items[i]!=null){Item item;db.TryGetValue(h.items[i].id,out item);h.items[i]=item;}
  DrawTrade();
 }
 void AssistantImages(List<string> ids){
  if(personalItems.Visible)ids.AddRange(personalItems.Items.Cast<Item>().Skip(Math.Max(0,personalItems.TopIndex)).Take(personalItems.Height/43+2).Select(x=>x.id));
  if(picker.Visible)ids.AddRange(pickerList.Items.Cast<Item>().Skip(Math.Max(0,pickerList.TopIndex)).Take(9).Select(x=>x.id));
  foreach(var h in halves)for(int i=0;i<4;i++)if(h.items[i]!=null){
   var id=h.items[i].id;ids.Add(id);var img=Thumbs.Get(id);if(h.cells[i].Image!=img)h.cells[i].Image=img;
  }
 }
 static Font plusFont=new Font("Segoe UI",20),smallFont=new Font("Segoe UI",8.5f,FontStyle.Bold);
 void DrawTrade(){
  for(int k=0;k<2;k++){
   var h=halves[k];h.title.Text=(k==0?"You Give":"You Receive")+"    "+h.Filled.Length+" of 4";
   for(int i=0;i<4;i++){
    var x=h.items[i];var b=h.cells[i];b.Font=x==null?plusFont:smallFont;
    b.Text=x==null?"+":(x.name.Length>15?x.name.Substring(0,14)+"…":x.name)+"\n"+x.Price.ToString("N0");
    b.AccessibleName=x==null?"Add item":x.name;b.Image=x==null?null:sample?Thumbs.Sample(x.id):Thumbs.Get(x.id);
   }
  }
  RefreshPersonal();EvaluateTrade();
 }
 void EvaluateTrade(){
  if(changing)return;
  var a=halves[0];var b=halves[1];var e=new Evaluation(a.Filled,b.Filled,a.Cash,b.Cash);
  if(targetPrice!=null){
   long target=e.cost+(long)Math.Ceiling(e.cost*premium.Value/100);
   targetPrice.Text=e.cost==0?"%   Add an offer to calculate your target.":"%   Aim for "+target.ToString("N0")+" net    •    "+(target>e.received?(target-e.received).ToString("N0")+" short":"Target met");
  }
  a.net.Text="Spend "+a.Cash.ToString("N0");b.net.Text="Net "+Evaluation.Net(b.Cash).ToString("N0");
  a.estimate.Text="Estimated cost     "+e.cost.ToString("N0");b.estimate.Text="Estimated return     "+e.received.ToString("N0");
  foreach(var h in halves)h.totals.Text=Market.Totals(h.Filled);
  verdict.Text=e.verdict=="Incomplete"?"Trade verdict":e.verdict+(a.Filled.Concat(b.Filled).Any(x=>x.projected)?"  •  Risk":"");
  verdict.ForeColor=themes[3][e.verdict=="Win"?6:e.verdict=="Loss"?7:e.verdict=="Fair"?8:3];
  difference.ForeColor=verdict.ForeColor;difference.Text=e.verdict=="Incomplete"?"":Evaluation.Signed(e.delta)+"   ("+((double)e.delta/e.cost).ToString("+0.00%;-0.00%;0.00%")+")";
  if(e.verdict=="Incomplete")e.notes.Add("Choose at least one item on each side. Click a row in My inventory to add it to You Give.");
  if(a.usd.Value+b.usd.Value>0)e.notes.Add("Manual USD difference  "+(b.usd.Value-a.usd.Value).ToString("+$#,0.00;-$#,0.00;$0.00")+". Excluded from estimated value.");
  if(a.Filled.Any(Locked)||b.Filled.Any(Blocked))e.notes.Insert(0,"Manual draft includes a locked outgoing item or blocked target.");
  reasons.Text=String.Join("\r\n\r\n",e.notes.Select(line=>"•  "+line));
 }
}
