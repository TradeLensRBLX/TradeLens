using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

class PriceFrame {
 public long time;
 public Dictionary<string,long[]> prices=new Dictionary<string,long[]>();
 public long Get(string id,int k){long[] a;return prices.TryGetValue(id,out a)?a[k]:-1;}
 public static PriceFrame From(Dictionary<string,Item> items,long stamp){
  return new PriceFrame{time=stamp,prices=items.ToDictionary(x=>x.Key,x=>new[]{x.Value.value,x.Value.rap})};
 }
}
partial class TradeLens {
 Panel marketPage;ListBox marketRows;TextBox marketQuery;ComboBox marketView,metric;
 Label metricCaption,marketNote,portfolioLabel,goalLabel,selectionLabel,scoreLabel,chartText,whatText,marketCount,marketEmpty;
 Button star,goalButton,inspect,searchStar;
 NumericUpDown change;Plot itemPlot;
 HashSet<string> stars=new HashSet<string>();
 string goalId,marketPick;
 List<PriceFrame> frames=new List<PriceFrame>();
 bool updatingMarket,historyError;
 long marketStamp;
 const int MarketTheme=7;
 Item Picked{get{return marketRows.SelectedItem as Item;}}

 static double? PriceChange(long previous,long now){return previous<=0||now<=0?(double?)null:100.0*(now-previous)/previous;}
 static string Pct(double? v){return v.HasValue?v.Value.ToString("+0.00;-0.00;0.00")+"%":"—";}
 string frameDir{get{return Path.Combine(folder,"prices-v1");}}
 void RecordPrices(Dictionary<string,Item> prices,long stamp){
  if(prices.Count==0||stamp<=0)return;
  try{
   Directory.CreateDirectory(frameDir);
   string path=Path.Combine(frameDir,stamp+".json");
   if(File.Exists(path))return;
   File.WriteAllText(path+".tmp",Market.Json().Serialize(PriceFrame.From(prices,stamp)));
   File.Move(path+".tmp",path);
   var files=Directory.GetFiles(frameDir,"*.json").OrderByDescending(x=>x).ToList();
   var hours=new HashSet<long>();
   int kept=0;
   for(int i=0;i<files.Count;i++){
    long t;if(!long.TryParse(Path.GetFileNameWithoutExtension(files[i]),out t))continue;
    if(i<2||(kept<48&&hours.Add(t/3600)))kept++;else File.Delete(files[i]);
   }
  }catch{historyError=true;}
 }
 void LoadFrames(){
  frames.Clear();
  if(marketStamp<=0||sample||!Directory.Exists(frameDir))return;
  try{
   foreach(var path in Directory.GetFiles(frameDir,"*.json").OrderBy(x=>x).Reverse().Take(48)){
    long t;if(!long.TryParse(Path.GetFileNameWithoutExtension(path),out t)||t>marketStamp)continue;
    try{var f=Market.Json().Deserialize<PriceFrame>(File.ReadAllText(path));if(f!=null&&f.time==t&&f.prices!=null)frames.Add(f);}catch{historyError=true;}
   }
   frames.Reverse();
  }catch{historyError=true;}
 }
 void CatalogStamp(long t){
  marketStamp=t;frames.Clear();
  if(t>0)RecordPrices(real,t);
 }
 void OpenMarket(){
  PresenceTab("Market");planner.Visible=catalog.Visible=assistant.Visible=false;marketPage.Visible=true;
  if(frames.Count==0)LoadFrames();
  RefreshMarket();
 }
 void ToggleStar(Item x){
  if(x==null)return;
  if(!stars.Remove(x.id))stars.Add(x.id);
  UpdateStar();if(marketPage.Visible)RefreshMarket();SaveInputs();
 }
 void UpdateStar(){
  if(searchStar==null)return;
  searchStar.Enabled=chosen!=null&&chosen.Price>0;
  searchStar.Text=chosen!=null&&stars.Contains(chosen.id)?"Unwatch":"Watch";
 }
 ComboBox MarketDrop(string[] names,int x,int w){
  var c=Place(marketPage,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",11)},x,142,w,32);
  c.Items.AddRange(names);c.SelectedIndex=0;c.SelectedIndexChanged+=(s,e)=>RefreshMarket();return c;
 }
 void SetupMarket(){
  marketPage=new Panel{Bounds=planner.Bounds,BackColor=bg,Anchor=wide|AnchorStyles.Bottom,Visible=false};
  Controls.Add(marketPage);marketPage.SendToBack();
  Caption(marketPage,"Market",22,6,140,45,20,ink,true);
  marketNote=Caption(marketPage,"",165,10,790,39,10,muted);
  Act(marketPage,"Score guide",967,11,141,34,()=>{scoreFocus=Picked==null?"":Picked.id;Insights(6);});
  var totals=Place(marketPage,new Panel{BackColor=panel},22,58,530,68);
  Caption(totals,"PLANNER INVENTORY",14,4,480,23,9,muted,true);
  portfolioLabel=Caption(totals,"",14,25,508,38,12,ink,true);
  var goal=Place(marketPage,new Panel{BackColor=panel},564,58,544,68);
  Caption(goal,"DREAM ITEM",14,4,353,23,9,muted,true);
  goalLabel=Caption(goal,"",14,25,520,38,11,mint,true);
  marketView=MarketDrop(new[]{"All items","Watchlist","Gainers","Losers","Top scores","Projected","Hyped","My portfolio"},22,157);
  metric=MarketDrop(new[]{"RAP","Value"},187,96);
  marketQuery=Place(marketPage,new TextBox{BackColor=tile,ForeColor=ink,Font=new Font("Segoe UI",11),BorderStyle=BorderStyle.FixedSingle},293,142,259,31);
  marketQuery.AccessibleName="Filter market by name, acronym or ID";
  marketQuery.TextChanged+=(s,e)=>RefreshMarket();
  marketCount=Caption(marketPage,"",22,175,389,28,9,muted,true);
  metricCaption=Caption(marketPage,"",415,175,114,28,9,muted,true);metricCaption.TextAlign=ContentAlignment.MiddleRight;
  marketRows=Place(marketPage,new ListBox{BorderStyle=BorderStyle.None,BackColor=panel,DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=54,IntegralHeight=false},22,205,530,390);
  marketRows.Anchor=fixedPos|AnchorStyles.Bottom;marketRows.DrawItem+=DrawMarket;
  marketRows.SelectedIndexChanged+=(s,e)=>{if(!updatingMarket)MarketDetails();};
  marketRows.DoubleClick+=(s,e)=>InspectMarket();
  marketEmpty=Caption(marketPage,"",40,220,485,105,11,muted);marketEmpty.BringToFront();
  var detailCard=Place(marketPage,new Panel{BackColor=panel},564,142,544,453);
  selectionLabel=Caption(detailCard,"",15,6,302,40,14,ink,true);
  marketRolimons=Act(detailCard,"Rolimon's",324,8,106,35,()=>OpenListing(Picked,false));
  marketRoblox=Act(detailCard,"Roblox",436,8,92,35,()=>OpenListing(Picked,true));
  SetListingButtons(marketRolimons,marketRoblox,null);
  scoreLabel=Caption(detailCard,"",15,45,517,53,10,muted);
  star=Act(detailCard,"Watch",15,104,93,35,()=>ToggleStar(Picked));
  goalButton=Act(detailCard,"Set as goal",114,104,119,35,()=>{if(Picked!=null){goalId=goalId==Picked.id?null:Picked.id;MarketDetails();SaveInputs();}});
  inspect=Act(detailCard,"View item",239,104,115,35,InspectMarket);
  Act(detailCard,"Add to inventory",360,104,168,35,()=>{var x=Picked;if(x==null||busy||x.Price<=0){marketCount.Text="Select a priced item after refresh.";return;}AddPlannerCopy(x);marketCount.Text="Added to Planner   /   "+Holdings.Count(i=>i.id==x.id)+" copies of "+x.name;});
  chartText=Caption(detailCard,"",15,147,518,28,10,mint,true);
  itemPlot=Place(detailCard,new Plot{readout=chartText,itemMode=true},12,179,519,135);
  Caption(detailCard,"What if the price changes by",15,322,216,34,10,ink,true);
  change=Place(detailCard,new NumericUpDown{Minimum=-100,Maximum=1000,Value=10,Font=new Font("Segoe UI",11)},239,324,84,32);
  change.ValueChanged+=(s,e)=>Scenario();
  Caption(detailCard,"% ?",330,322,50,33,10,ink,true);
  whatText=Caption(detailCard,"",15,359,510,83,10,muted);
  Caption(marketPage,"Drag the divider to resize the chart. Double-click an item for owners. Estimates use RAP when Value is missing.",22,603,1086,35,9,muted).Anchor=low;
  var grip=Place(marketPage,new Panel{Cursor=Cursors.VSplit,BackColor=tile},554,142,8,453);
  grip.AccessibleName="Resize Market columns";
  Action arrange=()=>{
   int shift=Math.Max(-110,Math.Min(extra.split,marketPage.Width-1130));
   marketRows.Width=totals.Width=530+shift;marketEmpty.Width=485+shift;metricCaption.Left=415+shift;
   marketQuery.Width=259+shift;grip.Left=554+shift;grip.Height=detailCard.Height=Math.Max(453,marketPage.Height-207);
   goal.Left=detailCard.Left=564+shift;goal.Width=detailCard.Width=marketPage.Width-586-shift;
   int dw=detailCard.Width-544,dh=detailCard.Height-453;
   selectionLabel.Width=302+dw;marketRolimons.Left=324+dw;marketRoblox.Left=436+dw;
   chartText.Width=518+dw;itemPlot.Width=519+dw;itemPlot.Height=135+dh;goalLabel.Width=520+dw;
   foreach(Control c in detailCard.Controls)if(c!=itemPlot&&c.Top>=320){if(c.Tag==null)c.Tag=c.Top;c.Top=(int)c.Tag+dh;}
  };
  marketPage.Resize+=(s,e)=>arrange();marketPage.VisibleChanged+=(s,e)=>{if(marketPage.Visible)arrange();};
  grip.MouseMove+=(s,e)=>{if(e.Button==MouseButtons.Left){extra.split=Math.Max(-110,Math.Min(marketPage.Width-1130,marketPage.PointToClient(Cursor.Position).X-558));arrange();}};
  grip.DoubleClick+=(s,e)=>{extra.split=0;arrange();};
 }
 void InspectMarket(){
  if(Picked==null)return;string id=Picked.id;Switch(true);search.Text=id;FilterResults();
 }
 void StyleMarket(){
  var p=themes[MarketTheme];itemPlot.lines=new[]{p[14],p[15],p[16]};itemPlot.axis=p[4];itemPlot.grid=p[11];itemPlot.BackColor=p[17];itemPlot.Invalidate();marketRows.Invalidate();
 }
 double? Movement(Item x){
  if(frames.Count<2||frames.Last().time!=marketStamp)return null;
  int k=metric.SelectedIndex==0?1:0;
  return PriceChange(frames[frames.Count-2].Get(x.id,k),k==0?x.value:x.rap);
 }
 void RefreshMarket(){
  if(marketRows==null||!marketPage.Visible)return;ColorRail();
  string q=marketQuery.Text.Trim().ToLowerInvariant();
  var items=db.Values.Where(Item.Matcher(q));
  int mode=marketView.SelectedIndex;
  if(mode==1)items=items.Where(x=>stars.Contains(x.id));
  if(mode==2)items=items.Where(x=>Movement(x)>0).OrderByDescending(Movement);
  else if(mode==3)items=items.Where(x=>Movement(x)<0).OrderBy(Movement);
  else if(mode==4)items=items.OrderByDescending(Score).ThenBy(x=>x.name);
  else if(mode==7)items=Holdings.GroupBy(x=>x.id).OrderByDescending(g=>g.Sum(x=>x.Price)).Select(g=>g.First()).Where(Item.Matcher(q));
  else items=items.Where(x=>mode==5?x.projected:mode==6?x.hyped:true).OrderBy(x=>x.name);
  var list=items.ToArray();
  updatingMarket=true;marketRows.BeginUpdate();marketRows.Items.Clear();marketRows.Items.AddRange(list);
  if(list.Length>0)marketRows.SelectedIndex=Math.Max(0,Array.FindIndex(list,x=>x.id==(q.Length>0&&db.ContainsKey(q)?q:marketPick)));
  if(marketRows.SelectedIndex>=0)marketRows.TopIndex=marketRows.SelectedIndex;marketRows.EndUpdate();updatingMarket=false;
  marketCount.Text=list.Length.ToString("N0")+" items    /    "+stars.Count+" watched";metricCaption.Text=metric.Text+" change";
  marketEmpty.Visible=list.Length==0;
  marketEmpty.Text=q!=""?"No matches. Try another name or clear the search.":mode==1?"Select an item in All items or Item Search and click Watch.":mode==7?"Load your inventory in Planner to see your holdings.":frames.Count<2&&(mode==2||mode==3)?"Waiting for a second price snapshot. Refresh after 90 seconds.":"No items match this view.";
  marketNote.Text=historyError?"Local history could not be fully saved or read.":frames.Count<2?(marketStamp==0?"Local history is unavailable for imported or sample prices.":"First snapshot saved. Refresh after 90 seconds to compare prices."):"Comparing "+DateTimeOffset.FromUnixTimeSeconds(frames[frames.Count-2].time).LocalDateTime.ToString("g")+" with "+DateTimeOffset.FromUnixTimeSeconds(marketStamp).LocalDateTime.ToString("g");
  MarketDetails();
 }
 void DrawMarket(object sender,DrawItemEventArgs e){
  if(e.Index<0||e.Index>=marketRows.Items.Count)return;
  var x=(Item)marketRows.Items[e.Index];var p=themes[MarketTheme];var r=e.Bounds;var m=Movement(x);
  using(var b=new SolidBrush((e.State&DrawItemState.Selected)!=0?p[9]:p[1]))e.Graphics.FillRectangle(b,r);
  e.Graphics.DrawImage(sample?Thumbs.Sample(x.id):Thumbs.Get(x.id),5,r.Y+5,44,44);
  var flags=TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
  TextRenderer.DrawText(e.Graphics,Badge13(x.id)+(stars.Contains(x.id)?"★  ":"")+x.name+(marketView.SelectedIndex==7?HoldLabel(x.id):""),Font,new Rectangle(56,r.Y+5,r.Width-159,22),p[3],flags);
  TextRenderer.DrawText(e.Graphics,"Value "+Market.Number(x.value)+"     RAP "+Market.Number(x.rap)+"     Score "+Score(x),Font,new Rectangle(56,r.Y+27,r.Width-130,22),p[4],flags);
  TextRenderer.DrawText(e.Graphics,Pct(m),Font,new Rectangle(r.Width-107,r.Y+6,99,24),p[m>0?6:m<0?7:4],flags|TextFormatFlags.Right);
 }
 void MarketDetails(){
  var x=Picked;long total=Holdings.Sum(a=>a.Price);
  portfolioLabel.Text=Holdings.Count+" copies    •    Est. "+total.ToString("N0")+"    •    RAP "+Holdings.Sum(a=>Math.Max(0,a.rap)).ToString("N0");
  Item target;
  if(total>0&&frames.Count>1){
   var prev=frames[frames.Count-2];
   var was=Holdings.Select(a=>prev.Get(a.id,0)>0?prev.Get(a.id,0):prev.Get(a.id,1)).ToArray();
   if(was.All(n=>n>0))portfolioLabel.Text="Est. "+Num(total)+"   ("+Evaluation.Signed(total-was.Sum())+")   /   RAP "+Num(Holdings.Sum(a=>Math.Max(0,a.rap)));
  }
  goalLabel.Text=goalId!=null&&db.TryGetValue(goalId,out target)?Math.Min(100,100.0*total/target.Price).ToString("0.#")+"%   •   "+Math.Max(0,target.Price-total).ToString("N0")+" to go   •   "+target.name:"Select an item and click Set as goal.";
  SetListingButtons(marketRolimons,marketRoblox,x);
  star.Enabled=goalButton.Enabled=inspect.Enabled=change.Enabled=x!=null;
  selectionLabel.Text=x==null?"Select a limited":Badge13(x.id)+x.name+HoldLabel(x.id);
  scoreLabel.Text=whatText.Text="";itemPlot.Set(new Reading[0]);
  star.Text="Watch";goalButton.Text="Set as goal";
  if(x==null)return;
  marketPick=x.id;star.Text=stars.Contains(x.id)?"Unwatch":"Watch";goalButton.Text=x.id==goalId?"Clear goal":"Set as goal";
  scoreLabel.Text="TradeLens Score "+Score(x)+"/100    •    "+x.Demand+" demand    •    "+x.Trend+(x.projected?"    •    PROJECTED":"")+(x.hyped?"    •    HYPED":"")+"\nValue "+Market.Number(x.value)+"       RAP "+Market.Number(x.rap);
  itemPlot.Set(frames.Where(f=>f.prices.ContainsKey(x.id)).Select(f=>new Reading{time=f.time,value=f.Get(x.id,0),rap=f.Get(x.id,1)}).ToArray());
  Scenario();
 }
 void Scenario(){
  var x=Picked;if(x==null)return;
  long total=Holdings.Sum(a=>a.Price),copies=Holdings.Count(a=>a.id==x.id);
  long next=(long)Math.Round(x.Price*(1+change.Value/100m),MidpointRounding.AwayFromZero);
  long diff=(next-x.Price)*copies;
  whatText.Text="Estimated price   "+x.Price.ToString("N0")+" → "+next.ToString("N0")+"    ("+Evaluation.Signed(next-x.Price)+")\n"+copies+(copies==1?" copy   •   ":" copies   •   ")+(total==0?0:100.0*x.Price*copies/total).ToString("0.0")+"% of Planner inventory\nNew inventory estimate   "+(total+diff).ToString("N0")+"    ("+Evaluation.Signed(diff)+")";
 }
}

