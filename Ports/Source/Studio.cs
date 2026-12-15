using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

class Draft12 {
 public Item[] give,take;
 public long pay,ask,cost,net;
 public double rank;
 public long Gain{get{return net-cost;}}
 public string why;
 public Draft12(Item[] a,Item[] b,long outgoing,long incoming,string reason){
  give=a;take=b;pay=outgoing;ask=incoming;why=reason;
  cost=a.Sum(x=>x.Price)+pay;net=b.Sum(x=>x.Price)+Evaluation.Net(ask);
 }
 public SavedOffer ToOffer(){return new SavedOffer{give=give.Select(x=>x.id).ToArray(),take=take.Select(x=>x.id).ToArray(),money=new decimal[]{pay,0,ask,0}};}
}
partial class TradeLens {
 Panel studio;
 ListBox choices;
 DataGridView offers12;
 TextBox query12,partner12;
 Label studioStatus,studioDetails,studioList,inventoryLine;
 ComboBox strategy12,scope12;
 Button block12,lock12,build12,partnerBtn12,review12;
 List<Item> partnerPool=new List<Item>();
 string partnerName="";
 int partnerSerial;
 bool Locked(Item x){return extra.locked.Contains(x.id);}
 bool Blocked(Item x){return extra.banned.Contains(x.id);}
 static string Names(IEnumerable<Item> items){return String.Join(" + ",items.Select(x=>x.name));}
 static string Fingerprint(IEnumerable<Item> items){return String.Join(",",items.Select(x=>x.id).OrderBy(s=>s));}
 static double Demand12(Item x){return x.d<0||x.d>4?2:x.d;}
 static long AskForNet(long net){return Math.Max(0,(net*10+6)/7);}
 static string Risk12(Item[] incoming){
  var flags=new List<string>();
  if(incoming.Any(x=>x.projected))flags.Add("Projected");
  if(incoming.Any(x=>x.hyped))flags.Add("Hype");
  if(incoming.Any(x=>x.t==0||x.t==1))flags.Add("Weak trend");
  if(incoming.Any(x=>x.d==0||x.d==1))flags.Add("Low demand");
  if(incoming.Any(x=>x.value<=0))flags.Add("RAP only");
  return flags.Count==0?"No flags":String.Join(", ",flags);
 }
 IEnumerable<Item> Unlocked(){return owned.Where(x=>!Locked(x));}
 List<Draft12> BuildFor(Item target,int strategy,int perSize=10){
  var best=new List<Draft12>();
  if(target==null||Blocked(target)||target.projected)return best;
  var eligible=Unlocked().Where(x=>x.id!=target.id&&!x.projected&&x.Price<=target.Price*1.2);
  if(strategy==1&&(target.hyped||target.t==0||target.t==1||target.value<=0))return best;
  if(strategy==2&&target.d<3)return best;
  var pool=eligible.GroupBy(x=>x.id).SelectMany(g=>g.Take(4)).ToArray();
  if(pool.Length>4*perSize)pool=Enumerable.Range(1,4).SelectMany(n=>pool.OrderBy(x=>Math.Abs(x.Price-target.Price/n)).Take(perSize)).GroupBy(x=>x.id).SelectMany(g=>g.Take(Math.Min(4,pool.Count(x=>x.id==g.Key)))).ToArray();
  pool=pool.OrderByDescending(x=>x.Price).ToArray();
  var seen=new HashSet<string>();int tolerance=new[]{7,2,9,12}[strategy];
  Action<int,List<Item>,long> visit=null;
  visit=(start,group,amount)=>{
   if(amount*100>target.Price*(100+(strategy==3?0:tolerance)))return;
   if(group.Count>0&&amount*100>=target.Price*(100-tolerance)&&seen.Add(Fingerprint(group))){
    var offer=new Draft12(group.ToArray(),new[]{target},0,0,"Selected target");
    double premium=100.0*offer.Gain/target.Price;
    double retained=group.Average(it=>Demand12(it));
    offer.rank=(strategy==3?premium:-Math.Abs(premium))+(strategy==2?3:0.6)*(Demand12(target)-retained)-group.Count*0.25;
    best.Add(offer);
   }
   if(group.Count==4||start>=pool.Length||(amount+(4-group.Count)*pool[start].Price)*100<target.Price*(100-tolerance))return;
   for(int j=start;j<pool.Length;j++){
    if(j>start&&pool[j].id==pool[j-1].id)continue;
    group.Add(pool[j]);visit(j+1,group,amount+pool[j].Price);group.RemoveAt(group.Count-1);
   }
  };
  visit(0,new List<Item>(),0);
  return best.OrderByDescending(a=>a.rank).Take(15).ToList();
 }
 List<Draft12> Counters(){
  var left=halves[0];var right=halves[1];var a=left.Filled;var b=right.Filled;
  var answers=new List<Draft12>();
  if(a.Length==0||b.Length==0||b.Any(i=>Blocked(i)||i.projected))return answers;
  var initial=new Draft12(a,b,left.Cash,right.Cash,"Original");
  long desired=initial.cost+(long)Math.Ceiling(initial.cost*premium.Value/100m);
  var seen=new HashSet<string>();
  Action<Item[],long,long,string> add=(outgoing,pay,ask,reason)=>{
   if(outgoing.Length==0||outgoing.Any(Locked)||ask>1000000000||pay>1000000000||Evaluation.Net(ask)*2>b.Sum(x=>x.Price)||Evaluation.Net(pay)*2>outgoing.Sum(x=>x.Price))return;
   var p=new Draft12(outgoing,b,pay,ask,reason);
   if(p.Gain<=initial.Gain||p.Gain*100<p.cost*(long)premium.Value)return;
   if(!seen.Add(Fingerprint(outgoing)+"/"+pay+"/"+ask))return;
   p.rank=-(p.Gain-p.cost*(double)premium.Value/100)/p.cost;
   answers.Add(p);
  };
  if(left.Cash==0)add(a,0,AskForNet(desired-b.Sum(x=>x.Price)),"Ask for more Robux after fees");
  if(left.Cash>0)add(a,Math.Max(0,initial.net*100/(100+(long)premium.Value)-a.Sum(x=>x.Price)),right.Cash,"Reduce your Robux");
  for(int i=0;i<a.Length;i++){
   var rest=a.Where((x,j)=>j!=i).ToArray();
   add(rest,left.Cash,right.Cash,"Remove "+a[i].name);
   foreach(var x in Unlocked().Where(x=>x.Price<a[i].Price&&!x.projected&&!b.Any(y=>x.id==y.id)).GroupBy(x=>x.id)){
    if(rest.Count(y=>y.id==x.Key)>=x.Count())continue;
    add(rest.Concat(new[]{x.First()}).ToArray(),left.Cash,right.Cash,"Replace "+a[i].name+" with "+x.First().name);
   }
  }
  return answers.OrderByDescending(x=>x.rank).Take(15).ToList();
 }
 void SetupStudio(){
  studio=new Panel{Bounds=planner.Bounds,Visible=false,BackColor=bg,Anchor=wide|AnchorStyles.Bottom};
  Controls.Add(studio);studio.SendToBack();
  Caption(studio,"Trade Builder",22,5,300,42,19,ink,true);
  inventoryLine=Caption(studio,"",324,9,775,36,10,muted);
  var left=Place(studio,new Panel{BackColor=panel},22,57,378,529);
  var right=Place(studio,new Panel{BackColor=panel},414,57,694,529);
  Caption(left,"Choose a target",15,7,340,37,13,ink,true);
  scope12=Place(left,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},15,51,348,30);
  scope12.Items.AddRange(new[]{"All limiteds","Partner inventory","My Planner items","Locked items","Blocked targets","Watchlist"});scope12.SelectedIndex=0;
  query12=Place(left,new TextBox{BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",11)},15,91,348,31);
  query12.AccessibleName="Search name, acronym or ID";
  studioList=Caption(left,"Search by name, acronym or ID",15,123,345,28,9,muted);
  choices=Place(left,new ListBox{DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=50,BorderStyle=BorderStyle.None,IntegralHeight=false},15,157,348,299);
  choices.DrawItem+=DrawChoice;
  choices.SelectedIndexChanged+=(s,e)=>{UpdateRuleButtons();ResetSuggestions();};
  choices.DoubleClick+=(s,e)=>Generate12();
  lock12=Act(left,"Lock outgoing",15,473,165,38,()=>RuleChange(true));
  block12=Act(left,"Block target",188,473,175,38,()=>RuleChange(false));
  Caption(right,"Partner username or ID",15,9,328,28,10,muted,true);
  Caption(right,"Strategy",465,9,209,28,10,muted,true);
  partner12=Place(right,new TextBox{BorderStyle=BorderStyle.FixedSingle,MaxLength=21,Font=new Font("Segoe UI",11)},15,44,238,31);
  partnerBtn12=Act(right,"Analyze partner",264,39,185,38,PartnerLookup);
  strategy12=Place(right,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},465,44,211,31);
  strategy12.Items.AddRange(new[]{"Balanced","Conservative","High demand","Profit focused"});strategy12.SelectedIndex=0;
  build12=Act(right,"Build offers",15,92,194,38,Generate12);build12.BackColor=mint;build12.ForeColor=bg;
  Act(right,"Counter Assistant draft",220,92,250,38,Counter12);
  Act(right,"Strategy guide",480,92,196,38,()=>MessageBox.Show("Balanced searches within 7% of the target. Conservative uses 2% and requires stable or stronger priced targets without hype or weak trends. High demand needs demand 3 or 4 and allows 9%. Profit focused looks for a 0–12% discount.\n\nBuild uses up to four Planner copies and samples up to 40 candidates in large inventories. Projected items are excluded. Locks protect every copy of that item in recommendations. Blocking excludes incoming items.\n\nAnalyze partner ranks possible offers from up to 35 public targets and 20 candidate copies per target. A match does not imply willingness to trade. Counter uses your Assistant draft and target gain, including the estimated Robux fee. Review replaces the draft. No trades are sent.","Trade Builder"));
  offers12=Place(right,new DataGridView{ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,RowHeadersVisible=false,BorderStyle=BorderStyle.None,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,EnableHeadersVisualStyles=false,ColumnHeadersHeight=32,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill},15,151,661,202);
  foreach(var name in new[]{"You give","You get","Net gain","Risk flags"})offers12.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=name,FillWeight=name=="Net gain"?75:name=="Risk flags"?100:148,SortMode=DataGridViewColumnSortMode.NotSortable});
  offers12.RowTemplate.Height=33;
  studioDetails=Caption(right,"",15,357,660,102,10,ink);
  offers12.CurrentCellChanged+=(s,e)=>Explain12();
  review12=Act(right,"Review in Assistant",15,473,222,38,Review12);review12.Enabled=false;
  Act(right,"Open partner profile",249,473,210,38,()=>{if(partnerId>0)Browse(OwnersPage.Link(partnerId,false));else studioStatus.Text="Analyze a partner first.";});
  Act(right,"Open trade page",471,473,205,38,()=>{if(partnerId>0)Browse(OwnersPage.Link(partnerId,true));else studioStatus.Text="Analyze a partner first.";});
  studioStatus=Caption(studio,"",22,587,1080,23,10,muted);
  strategy12.SelectedIndexChanged+=(s,e)=>{extra.strategy=strategy12.SelectedIndex;ResetSuggestions();};
  query12.TextChanged+=(s,e)=>List12();scope12.SelectedIndexChanged+=(s,e)=>List12();
  partner12.TextChanged+=(s,e)=>{extra.partner=partner12.Text;partnerSerial++;partnerId=0;partnerName="";partnerPool.Clear();partnerBtn12.Enabled=true;List12();};
  partner12.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;PartnerLookup();}};
 }
 long partnerId;
 void OpenStudio(){
  PresenceTab("Trade Builder");planner.Visible=catalog.Visible=assistant.Visible=false;
  List12();studioStatus.Text="Choose a target or analyze a public partner. Counter uses the current Trade Assistant draft.";
 }
 void DrawChoice(object sender,DrawItemEventArgs e){
  if(e.Index<0||e.Index>=choices.Items.Count)return;
  var x=(Item)choices.Items[e.Index];var p=themes[3];var r=e.Bounds;
  using(var brush=new SolidBrush((e.State&DrawItemState.Selected)!=0?p[9]:p[10]))e.Graphics.FillRectangle(brush,r);
  e.Graphics.DrawImage(sample?Thumbs.Sample(x.id):Thumbs.Get(x.id),4,r.Y+4,42,42);
  var flags=TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
  TextRenderer.DrawText(e.Graphics,x.name+(scope12.SelectedIndex==2?HoldLabel(x.id):""),Font,new Rectangle(52,r.Y+4,r.Width-54,21),p[3],flags);
  string state=(Locked(x)?"   LOCKED":"")+(Blocked(x)?"   BLOCKED":"");
  TextRenderer.DrawText(e.Graphics,"Est. "+Num(x.Price)+"   •   "+x.Demand+state,Font,new Rectangle(52,r.Y+25,r.Width-54,22),p[state==""?5:8],flags);
 }
 void List12(){
  if(choices==null)return;
  int i=scope12.SelectedIndex;
  IEnumerable<Item> list=db.Values;
  if(i==1)list=partnerPool;else if(i==2)list=Holdings;else if(i==3)list=list.Where(Locked);else if(i==4)list=list.Where(Blocked);else if(i==5)list=list.Where(x=>stars.Contains(x.id));
  string id=choices.SelectedItem==null?null:((Item)choices.SelectedItem).id;
  var rows=Item.Find(list.GroupBy(x=>x.id).Select(g=>g.First()),query12.Text).ToArray();
  choices.BeginUpdate();choices.Items.Clear();choices.Items.AddRange(rows);
  if(rows.Length>0)choices.SelectedIndex=Math.Max(0,Array.FindIndex(rows,x=>x.id==id));choices.EndUpdate();
  studioList.Text=rows.Length+" results   /   Name, acronym or ID";
  inventoryLine.Text=(sample||heldItems.Count==0?"":heldItems.Count+" on hold / ")+Unlocked().Count()+" available Planner copies    •    "+extra.locked.Length+" locked IDs    •    "+extra.banned.Length+" blocked targets"+(partnerId>0?"    •    Partner "+partnerName+" ("+partnerPool.Count+")":"");
  UpdateRuleButtons();ResetSuggestions();
 }
 void UpdateRuleButtons(){
  var x=choices.SelectedItem as Item;
  lock12.Enabled=block12.Enabled=build12.Enabled=x!=null;
  lock12.Text=x!=null&&Locked(x)?"Unlock outgoing":"Lock outgoing";block12.Text=x!=null&&Blocked(x)?"Allow target":"Block target";
 }
 void RuleChange(bool outgoing){
  var x=choices.SelectedItem as Item;if(x==null)return;
  var ids=(outgoing?extra.locked:extra.banned).ToList();if(!ids.Remove(x.id))ids.Add(x.id);
  if(outgoing)extra.locked=ids.ToArray();else extra.banned=ids.ToArray();
  foreach(DataGridViewRow row in bag.Rows)if(((Item)row.Tag).id==x.id){
   if(Locked(x))row.Cells[0].Value=false;
   row.Cells[0].ReadOnly=Locked(x);row.Cells["Limited"].Value=(HeldRow(row)?(Copies.unknown?"[Unverified] ":"[On hold] "):!sample&&row.Index>=liveRows?"[Manual] ":"")+(Locked(x)?"[Locked] ":"")+x.name;
  }
  Plan();List12();SaveInputs();studioStatus.Text="Rules saved for all copies of "+x.name+". Manual drafts remain editable.";
 }
 void ResetSuggestions(){if(offers12==null)return;offers12.Rows.Clear();review12.Enabled=false;studioDetails.Text="Select a limited and click Build offers. Load your inventory in Planner first.";}
 void Explain12(){
  var p=offers12.CurrentRow==null?null:offers12.CurrentRow.Tag as Draft12;
  review12.Enabled=p!=null;if(p==null)return;
  studioDetails.Text=p.why+"    •    "+Num(p.cost)+" out    /    "+Num(p.net)+" in    /    "+Pct(PriceChange(p.cost,p.net))+"\nGive   "+Names(p.give)+(p.pay>0?" + "+p.pay+" R$":"")+"\nGet     "+Names(p.take)+(p.ask>0?" + "+p.ask+" R$":"");
 }
 void Show12(IEnumerable<Draft12> drafts,string empty){
  offers12.Rows.Clear();
  foreach(var p in drafts){
   int i=offers12.Rows.Add(Names(p.give),Names(p.take),Evaluation.Signed(p.Gain),Risk12(p.take));var r=offers12.Rows[i];r.Tag=p;
   r.Cells[2].Style.ForeColor=themes[3][p.Gain>0?6:p.Gain<0?7:3];
  }
  if(offers12.Rows.Count>0){offers12.CurrentCell=offers12.Rows[0].Cells[0];Explain12();studioStatus.Text=offers12.Rows.Count+(offers12.Rows.Count==1?" suggestion.":" suggestions.")+" Review replaces your Assistant draft. Check holds and trade eligibility on Roblox.";}
  else{studioDetails.Text=empty;studioStatus.Text="No matching offers.";review12.Enabled=false;}
 }
 void Generate12(){Show12(BuildFor(choices.SelectedItem as Item,strategy12.SelectedIndex),"No match with up to four unlocked items. Try a different strategy or check the target's risk flags.");}
 void Counter12(){Show12(Counters(),"No improved offer meets the Assistant target of "+premium.Value+"%. Check both sides, locks and incoming risk flags.");}
 void Review12(){if(offers12.CurrentRow!=null){var p=(Draft12)offers12.CurrentRow.Tag;RecallOffer(p.ToOffer());OpenAssistant();}}
 void AnalyzePartner(IEnumerable<string> ids,string name,long uid){
   partnerId=uid;partnerName=name;partnerPool=ids.Where(db.ContainsKey).Select(id=>db[id]).ToList();
   scope12.SelectedIndex=1;query12.Clear();List12();
   var candidates=partnerPool.GroupBy(x=>x.id).Select(g=>g.First()).Where(x=>!Blocked(x)&&!x.projected).OrderByDescending(Score).Take(35).ToArray();
   var best=candidates.Select(x=>BuildFor(x,strategy12.SelectedIndex,5).FirstOrDefault()).Where(x=>x!=null).OrderByDescending(x=>x.rank).Take(12).ToArray();
   Show12(best,"No close match among the top 35 eligible partner items. Choose another target from the list to check it directly.");
 }
 async void PartnerLookup(){
  string name=partner12.Text.Trim().TrimStart('@');long uid;
  if(name==""||busy||db.Count==0){studioStatus.Text="Enter a public Roblox username or ID and load catalog prices.";return;}
  int serial=++partnerSerial;partnerBtn12.Enabled=false;studioStatus.Text="Loading public inventory…";
  try{
   partnerId=0;partnerName="";partnerPool.Clear();List12();
   var api=new Api();if(long.TryParse(name,out uid))await api.LoadId(uid,Api.Request);else await api.Load(name,Api.Request);
   if(serial!=partnerSerial||IsDisposed)return;
   AnalyzePartner(api.ids,name,api.uid);
  }catch{if(!IsDisposed&&serial==partnerSerial)studioStatus.Text="Could not load that public inventory. Check the username, privacy and connection.";}
  finally{if(!IsDisposed&&serial==partnerSerial)partnerBtn12.Enabled=true;}
 }
}

