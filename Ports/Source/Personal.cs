using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

partial class TradeLens {
 TextBox personalName,personalFilter;
 Label personalInfo;
 ListBox personalItems;
 Button personalLoad;
 string[] personalIds,personalHeld=new string[0];
 readonly System.Collections.Generic.Dictionary<string,int> heldCounts=new System.Collections.Generic.Dictionary<string,int>();
 string personalSource="";
 int lookupSerial;
 Dictionary<string,int> available=new Dictionary<string,int>();
 static Font quickFont=new Font("Segoe UI",9,FontStyle.Bold);
 void QuickButtons(Panel card,int k){
  int x=15;
  foreach(int n in new[]{50,100,500,0,-1}){
   int amount=n;
   int width=n>0?57:n==0?65:83;
   var btn=Act(card,n>0?"+"+n:n==0?"Clear":"Balance",x,234,width,27,()=>Quick(k,amount));
   btn.Font=quickFont;btn.ForeColor=n==-1?mint:ink;x+=width+5;
  }
  halves[k].net=Caption(card,"",x,233,500-x,29,9,muted);
 }
 void Quick(int k,int amount){
  var input=halves[k].robux;
  long value=0;
  if(amount>0)value=(long)input.Value+amount;
  if(amount<0){
   var a=halves[0];var b=halves[1];
   if(a.Filled.Length==0||b.Filled.Length==0){reasons.Text="Add items on both sides before balancing Robux.";return;}
   long left=a.Filled.Sum(i=>i.Price),right=b.Filled.Sum(i=>i.Price);
   long need=k==0?right+Evaluation.Net(b.Cash)-left:left+a.Cash-right;
   if(need<0){reasons.Text="This side is already worth more before Robux. Try Balance on the other side.";return;}
   value=k==0?need:(need*10+6)/7;
   if(Evaluation.Net(value)*2>(k==0?left:right)||value>(long)input.Maximum){
    reasons.Text="Balancing needs "+value.ToString("N0")+" Robux here, above the estimated trade limit. Change the items first.";return;
   }
  }
  if(value>(long)input.Maximum){reasons.Text="That amount is too high.";return;}
  input.Value=value;EvaluateTrade();
 }
 void SetupPersonal(){
  var p=Place(assistant,new Panel{BackColor=panel},22,364,430,281);p.Anchor=fixedPos|AnchorStyles.Bottom;
  Caption(p,"My inventory",13,6,180,29,12,ink,true);
  Act(p,"Use Planner",292,5,125,30,()=>{lookupSerial++;personalLoad.Enabled=true;personalIds=null;personalName.Clear();personalFilter.Clear();RefreshPersonal();}).Font=quickFont;
  personalName=Place(p,new TextBox{BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,MaxLength=21},14,44,239,28);
  personalName.AccessibleName="Inventory username or ID";
  personalLoad=Act(p,"Load inventory",264,40,153,31,LoadPersonal);
  personalName.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter&&personalLoad.Enabled){e.SuppressKeyPress=true;LoadPersonal();}};
  Caption(p,"Filter",13,76,48,27,9,muted);
  personalFilter=Place(p,new TextBox{BackColor=tile,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle},60,77,357,26);
  personalFilter.TextChanged+=(s,e)=>RefreshPersonal();
  personalInfo=Caption(p,"",13,103,406,35,9,muted);
  personalItems=Place(p,new ListBox{BackColor=bg,BorderStyle=BorderStyle.None,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=43,IntegralHeight=false},13,140,404,130);
  personalItems.Anchor=fixedPos|AnchorStyles.Bottom;
  personalItems.DrawItem+=(s,e)=>{
   if(e.Index<0||e.Index>=personalItems.Items.Count)return;
   var x=(Item)personalItems.Items[e.Index];var r=e.Bounds;
   using(var brush=new SolidBrush((e.State&DrawItemState.Selected)!=0?themes[3][9]:themes[3][10]))e.Graphics.FillRectangle(brush,r);
   e.Graphics.DrawImage(sample?Thumbs.Sample(x.id):Thumbs.Get(x.id),4,r.Y+3,37,37);
   var flags=TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
   TextRenderer.DrawText(e.Graphics,x.name+(heldCounts[x.id]>0?" ["+heldCounts[x.id]+(personalIds==null&&!sample&&Copies.unknown?" unverified]":" on hold]"):""),quickFont,new Rectangle(48,r.Y+3,r.Width-145,18),themes[3][3],flags);
   TextRenderer.DrawText(e.Graphics,"Value "+Market.Number(x.value)+"    RAP "+Market.Number(x.rap),quickFont,new Rectangle(48,r.Y+21,r.Width-145,19),themes[3][4],flags);
   int free=available[x.id];
   TextRenderer.DrawText(e.Graphics,free>0?"+ Add  ×"+free:"In offer",quickFont,new Rectangle(r.Width-87,r.Y,84,43),themes[3][free>0?5:4],flags|TextFormatFlags.VerticalCenter);
  };
  personalItems.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)PickPersonal(personalItems.IndexFromPoint(e.Location));};
  personalItems.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;PickPersonal(personalItems.SelectedIndex);}};
 }
 void PickPersonal(int i){
  if(i<0||i>=personalItems.Items.Count)return;
  var x=(Item)personalItems.Items[i];
  if(available[x.id]<=0){personalInfo.Text=heldCounts[x.id]>0?"No free copies. Held copies cannot be traded.":"All available copies of this item are already in You Give.";return;}
  int pos=Array.IndexOf(halves[0].items,null);
  if(pos<0){personalInfo.Text="You Give is full. Right-click a slot to remove an item.";return;}
  SetSlot(0,pos,x);
 }
 async void LoadPersonal(){
  if(sample||busy||db.Count==0){personalInfo.Text="Load current prices before looking up a player.";return;}
  string raw=personalName.Text.Trim();if(raw==""){personalInfo.Text="Enter a Roblox username or numeric ID above.";return;}
  int version=++lookupSerial;personalLoad.Enabled=false;personalInfo.Text="Loading public inventory…";
  try{
   await ReadPersonal(raw,version,Api.Request);
  }catch(Exception ex){if(!IsDisposed&&lookupSerial==version)personalInfo.Text="List unchanged. "+ex.Message;}
  finally{if(!IsDisposed&&lookupSerial==version)personalLoad.Enabled=true;}
 }
 internal async Task ReadPersonal(string raw,int version,Func<string,string,Task<string>> request){
  var api=new Api();long id;
  if(long.TryParse(raw,out id))await api.LoadId(id,request);else await api.Load(raw.TrimStart('@'),request);
  if(IsDisposed||lookupSerial!=version)return;
  personalIds=api.ids.ToArray();personalHeld=PlannerCopies.Minus(api.all,api.ids).ToArray();personalSource=raw+"  •  "+api.held+" held";
  personalFilter.Clear();RefreshPersonal();
 }
 void RefreshPersonal(){
  if(personalItems==null)return;
  var items=personalIds==null?Holdings:personalIds.Concat(personalHeld).Where(db.ContainsKey).Select(id=>db[id]).ToList();
  var q=personalFilter.Text.Trim().ToLowerInvariant();
  var matches=Item.Matcher(q);
  int start=Math.Max(0,personalItems.TopIndex);
  personalItems.BeginUpdate();personalItems.Items.Clear();available.Clear();heldCounts.Clear();
  IEnumerable<string> holds=personalIds==null?(sample?Enumerable.Empty<string>():heldItems.Select(x=>x.id)):personalHeld;
  foreach(var g in holds.GroupBy(id=>id))heldCounts[g.Key]=g.Count();
  foreach(var group in items.GroupBy(x=>x.id).OrderByDescending(g=>g.First().Price)){
   Item x=group.First();if(!heldCounts.ContainsKey(x.id))heldCounts[x.id]=0;available[x.id]=Math.Max(0,group.Count()-heldCounts[x.id]-halves[0].Filled.Count(y=>y.id==x.id));
   if(matches(x))personalItems.Items.Add(x);
  }
  if(personalItems.Items.Count>0)personalItems.TopIndex=Math.Min(start,personalItems.Items.Count-1);
  personalItems.EndUpdate();
  personalInfo.Text=(personalIds==null?"Planner":personalSource)+"  •  "+items.Count+" matched. "+(personalIds==null?"Enter username or ID above to load your own.":"Click a copy to add it to You Give.");
 }
}
