using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

partial class TradeLens:Form {
 static Image LoadLogo(){using(var s=typeof(TradeLens).Assembly.GetManifestResourceStream("logo.png"))using(var img=Image.FromStream(s))return new Bitmap(img);}
 static readonly Image PortableLogo=LoadLogo();
 static Color bg=Color.FromArgb(23,24,28),panel=Color.FromArgb(30,32,36),ink=Color.FromArgb(236,241,249),muted=Color.FromArgb(160,167,178),mint=Color.FromArgb(119,185,255),amber=Color.FromArgb(255,199,126);
 Label source,status,count,action,giveTotals,summary,detail;
 TextBox user,search;ComboBox spread,gap,size;CheckBox rap;
 Button refresh,import,lookup;
 DataGridView bag,give,targets;
 Dictionary<string,Item> db=new Dictionary<string,Item>(),real=new Dictionary<string,Item>();
 List<Item> owned=new List<Item>();
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"TradeLens-Unix");
 string cache {get{return Path.Combine(folder,"catalog-full.json");}}
 string offlineCatalog {get{return File.Exists(cache)?cache:File.Exists(Path.Combine(folder,"catalog-v2.json"))?Path.Combine(folder,"catalog-v2.json"):Path.Combine(folder,"catalog.json");}}
 Dictionary<string,Item> unpriced=new Dictionary<string,Item>();
 bool legacyCatalog;
 Dictionary<string,Item> ReadPrices(string raw,bool oldCache=false,bool imported=false){
  var extraItems=new Dictionary<string,Item>();
  var items=Market.Parse(raw,extraItems);
  legacyCatalog=oldCache||raw.Contains("\"tradelens_legacy\":true");
  if(!imported)LimitedIndex.FillSearch(items,extraItems);
  unpriced=extraItems;return items;
 }
 string saved {get{return Path.Combine(folder,"selection.txt");}}
 bool sample,busy,filling;
 DateTime last=DateTime.MinValue;
 string info="No catalog";
 const AnchorStyles fixedPos=AnchorStyles.Top|AnchorStyles.Left,wide=fixedPos|AnchorStyles.Right,low=AnchorStyles.Bottom|AnchorStyles.Left;
 T Put<T>(T c,int x,int y,int w,int h) where T:Control{
  c.SetBounds(x,destination==null?y:y-60,w,h);(destination??this).Controls.Add(c);
  c.Anchor=y>=620?low:fixedPos;return c;
 }
 Label Txt(string text,int x,int y,int w,int h,float font,Color color,bool bold=false){
  return Put(new Label{Text=text,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,ForeColor=color,Font=new Font("Segoe UI",font,bold?FontStyle.Bold:FontStyle.Regular),UseMnemonic=false},x,y,w,h);
 }
 Button Btn(string text,int x,int y,int w,Action click,bool accent=false){
  var b=Put(new Button{Text=text,BackColor=accent?mint:panel,ForeColor=accent?bg:ink,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,Font=new Font("Segoe UI",9,FontStyle.Bold)},x,y,w,34);
  b.FlatAppearance.BorderSize=0;b.Click+=(s,e)=>click();return b;
 }
 ComboBox Drop(int x,int w,string[] options,int index){
  var c=Put(new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,BackColor=panel,ForeColor=ink,FlatStyle=FlatStyle.Flat},x,676,w,30);
  c.Items.AddRange(options);c.SelectedIndex=index;c.SelectedIndexChanged+=(s,e)=>Plan();return c;
 }
 DataGridView Grid(int x,int y,int w,int h,bool check){
  var g=Put(new DataGridView{BackgroundColor=panel,BorderStyle=BorderStyle.None,GridColor=bg,RowHeadersVisible=false,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,AllowUserToResizeColumns=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,EnableHeadersVisualStyles=false,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,ColumnHeadersHeight=29,CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None,ScrollBars=ScrollBars.Vertical},x,y,w,h);
  g.RowTemplate.Height=check?44:24;
  g.DefaultCellStyle=new DataGridViewCellStyle{BackColor=panel,ForeColor=ink,SelectionBackColor=Color.FromArgb(47,65,86),SelectionForeColor=Color.White,Font=new Font("Segoe UI",9),Padding=new Padding(3,0,2,0)};
  g.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle{BackColor=Color.FromArgb(39,41,46),ForeColor=muted,SelectionBackColor=Color.FromArgb(39,41,46),Font=new Font("Segoe UI",9,FontStyle.Bold)};
  if(check)g.Columns.Add(new DataGridViewCheckBoxColumn{Width=50,HeaderText="Use",SortMode=DataGridViewColumnSortMode.NotSortable,Name="Use"});
  if(check)g.Columns.Add(new DataGridViewImageColumn{Name="Icon",HeaderText="",ImageLayout=DataGridViewImageCellLayout.Zoom,Width=48,ReadOnly=true,Image=Thumbs.blank});
  string[] titles=check?new[]{"Limited","Value","RAP"}:new[]{"Limited","Value","RAP","Demand","Trend"};
  foreach(string title in titles){
   var col=new DataGridViewTextBoxColumn{Name=title,HeaderText=title,ReadOnly=true,Width=title=="Demand"?82:86,SortMode=DataGridViewColumnSortMode.NotSortable};
   if(title=="Limited")col.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
   g.Columns.Add(col);
  }
  g.CellDoubleClick+=(s,e)=>{if(e.RowIndex<0||sample||e.ColumnIndex<0||(check&&e.ColumnIndex==0))return;var item=g.Rows[e.RowIndex].Tag as Item;if(item!=null)try{Process.Start(LimitedIndex.Link(item.id));}catch{}};
  return g;
 }
 public TradeLens():this(null){}
 internal TradeLens(string dataFolder){
  if(dataFolder!=null)folder=dataFolder;
  Text="TradeLens   •   Roblox limited planner";BackColor=bg;ForeColor=ink;Font=new Font("Segoe UI",10);
  AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterScreen;
  ClientSize=new Size(1130,720);MinimumSize=SizeFromClientSize(new Size(1130,670));
  Icon=SystemIcons.Application;
  using(var stream=typeof(TradeLens).Assembly.GetManifestResourceStream("Brand32.png"))
  using(var image=new Bitmap(stream)){
   var brand=Put(new PictureBox{Image=new Bitmap(image),SizeMode=PictureBoxSizeMode.CenterImage,AccessibleName="TradeLens logo"},21,17,32,32);
   brand.Disposed+=(s,e)=>brand.Image.Dispose();
  }
  using(var stream=typeof(TradeLens).Assembly.GetManifestResourceStream("Wordmark.png"))
  using(var logo=Image.FromStream(stream)){
   var wordmark=Put(new PictureBox{Image=new Bitmap(logo),SizeMode=PictureBoxSizeMode.CenterImage,AccessibleName="TradeLens"},56,12,148,42);
   wordmark.Disposed+=(s,e)=>wordmark.Image.Dispose();
  }
  plannerTab=Btn("Planner",210,16,76,()=>Switch(false),true);
  searchTab=Btn("Item Search",291,16,95,()=>Switch(true));
  assistTab=Btn("Trade Assistant",391,16,118,OpenAssistant);discordTab=Btn("Discord",514,16,73,OpenDiscord);hookTab=Btn("Webhooks",592,16,91,OpenHooks);Btn("Tools",690,16,112,()=>OpenTools(0));
  refresh=Btn("Refresh",810,16,76,()=>RefreshData());
  Btn("Market",891,16,87,()=>{marketQuery.Clear();marketView.SelectedIndex=0;OpenMarket();});
  themeTab=Btn("Themes",983,16,70,OpenThemes);
  Btn("Credits",1058,16,67,()=>{using(var dialog=CreateCredits())dialog.ShowDialog(this);});
  Btn("Trade Builder",0,0,99,OpenStudio);Btn("Reports",0,0,80,OpenReports);
  planner=new Panel{Bounds=new Rectangle(0,60,ClientSize.Width,ClientSize.Height-60),BackColor=bg,Anchor=wide|AnchorStyles.Bottom};
  catalog=new Panel{Bounds=new Rectangle(0,60,ClientSize.Width,ClientSize.Height-60),BackColor=bg,Anchor=wide|AnchorStyles.Bottom,Visible=false};
  Controls.Add(planner);Controls.Add(catalog);planner.SendToBack();catalog.SendToBack();
  SetupAssistant();SetupDiscord();SetupHooks();SetupMarket();SetupTools();SetupStudio();SetupReports();destination=planner;
  ShowProfile("",-1);
  Txt("Username or ID",22,264,181,32,12,ink,true);Btn("Accounts",207,264,98,OpenCenter);
  Btn("Clear checks",312,264,126,ClearChecks);
  user=Put(new TextBox{BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",12),MaxLength=21},22,310,260,33);
  user.AccessibleName="Roblox username or numeric ID";
  user.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;if(lookup.Enabled)Lookup();}};
  lookup=Btn("Load inventory",292,307,146,Lookup,true);
  status=Txt("Enter your Roblox username above.",22,343,416,36,9,muted);
  count=Txt("",22,379,416,33,9,mint,true);
  bag=Grid(22,414,416,226,true);bag.Anchor=fixedPos|AnchorStyles.Bottom;
  bag.CurrentCellDirtyStateChanged+=(s,e)=>{if(bag.IsCurrentCellDirty)bag.CommitEdit(DataGridViewDataErrorContexts.Commit);};
  bag.CellValueChanged+=(s,e)=>{if(!filling&&e.RowIndex>=0&&e.ColumnIndex==0)Plan();};
  destination=catalog;SetupSearch();destination=planner;
  Btn("Remove row",22,652,135,Remove);
  Btn("Clear inventory",166,652,144,()=>{if(!busy&&(owned.Count>0||currentUid>=0)&&MessageBox.Show("Clear this Planner list and disconnect automatic syncing? Your Roblox account will not change.","TradeLens",MessageBoxButtons.YesNo)==DialogResult.Yes){ClearPlanner();}});
  Btn("How it works",319,652,119,Guide);
  Txt("Check items to choose an offer. Clear checks for automatic mode.",22,687,416,27,9,muted);
  Btn("Trade Bot",983,259,125,OpenBot15,true);
  action=Txt("",465,261,511,32,14,mint,true);
  detail=Txt("",465,292,643,22,9,muted);
  Txt("YOU GIVE",465,314,115,27,9,muted,true);
  giveTotals=Txt("",583,314,525,27,10,ink,true);
  give=Grid(465,343,643,126,false);give.Anchor=wide;
  summary=Txt("",465,469,643,27,12,ink,true);
  targets=Grid(465,497,643,149,false);targets.Anchor=wide|AnchorStyles.Bottom;
  targets.Columns.Add(new DataGridViewImageColumn{Name="Preview",Width=42,HeaderText="",ImageLayout=DataGridViewImageCellLayout.Zoom,ReadOnly=true,DisplayIndex=0});
  targets.Columns["Preview"].DefaultCellStyle.NullValue=null;
  targets.Columns["Preview"].DisplayIndex=0;
  Txt("Similarity",465,647,114,25,9,muted);
  Txt("Max gap",578,647,101,25,9,muted);
  Txt("Trade type",688,647,196,25,9,muted);
  spread=Drop(465,102,new[]{"5%","10%","20%","30%","50%"},2);
  gap=Drop(578,99,new[]{"0%","3%","5%","10%","15%"},2);
  size=Drop(688,195,new[]{"Automatic"},0);
  rap=Put(new CheckBox{Text="Include RAP-only targets",Checked=true,ForeColor=ink},895,672,207,35);
  rap.CheckedChanged+=(s,e)=>Plan();
  destination=null;Plan();SetupThemes();SetupTray();SetupInputs();SetupSync();SetupRail();StartExtras();Shown+=(s,e)=>RefreshData();
 }
 Form CreateCredits(){
  var dialog=new Form{Text="TradeLens  /  Credits",Icon=Icon,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,ShowInTaskbar=false,MaximizeBox=false,MinimizeBox=false,BackColor=bg,ClientSize=new Size(450,210),AutoScaleMode=AutoScaleMode.None};
  Place(dialog,new PictureBox{Image=new Bitmap(PortableLogo),SizeMode=PictureBoxSizeMode.Zoom},20,16,32,32);
  Caption(dialog,"Credits",60,14,300,36,16,Color.White,true);
  var line=Caption(dialog,"Creator - u1u @systxm on discord",20,62,410,48,12,ink,true);
  line.BackColor=panel;line.TextAlign=ContentAlignment.MiddleCenter;
  var apiCredit=Caption(dialog,"Item data provided by the Rolimon's API",20,106,410,36,11,muted);
  apiCredit.TextAlign=ContentAlignment.MiddleCenter;
  var close=Act(dialog,"Close",330,158,100,34,()=>dialog.Close());
  dialog.CancelButton=close;dialog.AcceptButton=close;
  PaintTree(dialog,themes[0]);return dialog;
 }
 void Guide(){
  MessageBox.Show("Load an inventory to see its profile above the planner. Open Item Search to find limiteds. Type in the item search box and select a result to preview it, then click Add.\n\nUse a public Roblox username or search the catalog. Add multiple copies separately. Check the boxes in the Use column to choose your offer. Highlighting a row only selects it for removal.\n\nAutomatic mode uses the highest group of four within the similarity range, or downgrades the largest item. At 20%, the largest is at most 1.2 times the smallest. For two or three checked copies, choose a Trade type to upgrade or downgrade. A downgrade uses the combined estimate of every checked copy. Similarity applies to the items you receive.\n\nThe gap is the maximum estimated value you give up on an upgrade or ask for above your item on a downgrade. Demand, trend, assigned values and better differences raise rankings. Hype reduces them. Projected targets are excluded. Downgrades consider up to 36 candidates per size.\n\nRAP means recent average price. Partial totals omit missing figures. Est. uses RAP when Value is missing. These are ideas, not verified offers. Check item holds and sales before trading. Selection and catalog are stored locally. Trade Bot can send one offer when auto-send is explicitly enabled.","TradeLens   /   Guide");
 }
 void State(){

  lookup.Enabled=!sample&&!busy&&db.Count>0;
  refresh.Enabled=import.Enabled=!busy;
  addButton.Enabled=!busy&&chosen!=null&&chosen.Price>0;user.Enabled=!sample&&!busy;bag.Enabled=search.Enabled=!busy;
  source.Text=sample?"DEMO   /   Fictional prices":info;

 }
 void Notice(string msg,bool error=false){status.Text=msg;status.ForeColor=error?themes[1][8]:themes[1][4];}
 async void RefreshData(){
  if(busy)return;
  busy=true;State();source.Text="Checking Rolimon’s…";
  try{
   long stamp=Reading.Now;
   if(File.Exists(cache)&&DateTime.UtcNow-File.GetLastWriteTimeUtc(cache)<TimeSpan.FromSeconds(90)){
    stamp=new DateTimeOffset(File.GetLastWriteTimeUtc(cache)).ToUnixTimeSeconds();
    real=ReadPrices(File.ReadAllText(cache));info="Cached   ·   "+File.GetLastWriteTime(cache).ToString("g");
   }else{
    if(DateTime.UtcNow-last<TimeSpan.FromSeconds(90))throw new Exception("Wait 90 seconds between refreshes.");
    last=DateTime.UtcNow;
    var pending17=System.Threading.Tasks.Task.Run(()=>LimitedIndex.Live());
    if(!sample&&real.Count==0&&File.Exists(cache)&&!pending17.IsCompleted){
     try{
      real=ReadPrices(File.ReadAllText(cache));
      info="Offline cache   /   "+File.GetLastWriteTime(cache).ToString("g")+"   /   Updating...";
      CatalogStamp(new DateTimeOffset(File.GetLastWriteTimeUtc(cache)).ToUnixTimeSeconds());
      ResetItems();
     }catch{source.Text="Waiting for current prices.";}
    }
    string raw=await pending17;
    if(IsDisposed)return;
    real=ReadPrices(raw);info="Rolimon’s   ·   "+real.Count.ToString("N0")+" items   ·   "+DateTime.Now.ToString("g");
    try{Directory.CreateDirectory(folder);File.WriteAllText(cache,raw);stamp=new DateTimeOffset(File.GetLastWriteTimeUtc(cache)).ToUnixTimeSeconds();}catch{}
   }
   sample=false;CatalogStamp(stamp);ResetItems();if(legacyCatalog)Notice("Legacy prices loaded. Refresh in 90 seconds for newer items.",true);
  }catch(Exception ex){
   if(real.Count==0&&File.Exists(offlineCatalog))try{real=ReadPrices(File.ReadAllText(offlineCatalog),offlineCatalog!=cache);info="Offline cache   ·   "+File.GetLastWriteTime(offlineCatalog).ToString("g");if(!sample){CatalogStamp(new DateTimeOffset(File.GetLastWriteTimeUtc(offlineCatalog)).ToUnixTimeSeconds());ResetItems();}}catch{}
   if(real.Count==0&&!sample){LimitedIndex.FillSearch(real,unpriced);FilterResults();}
   Notice(ex.Message+(real.Count==0?" Offline item names only.":" Prices unchanged."),true);
  }finally{busy=false;State();SyncPlanner(true);RefreshHome();if(activeTab=="Insights")Insights(insightIndex);}
 }
 void Import(){
  using(var f=new OpenFileDialog{Filter="Catalog JSON|*.json;*.txt|All files|*.*"}){
   if(f.ShowDialog()!=DialogResult.OK)return;
   try{
    if(new FileInfo(f.FileName).Length>16000000)throw new Exception("File too large.");
    real=ReadPrices(File.ReadAllText(f.FileName),false,true);info="Imported   ·   "+real.Count+" items   ·   Check price dates";CatalogStamp(0);sample=false;ResetItems();
   }catch(Exception ex){Notice(ex.Message,true);}
  }
 }
 async void Lookup(){
  if(!lookup.Enabled)return;
  string name=user.Text.Trim().TrimStart('@');
  busy=true;State();Notice("Reading public collectibles…");
  try{
   var api=new Api();await System.Threading.Tasks.Task.Run(()=>api.Load(name,Api.Request));
   if(!IsDisposed){Hub.active=0;ApplyInventory(name,api,true);}
  }catch(Exception ex){Notice(ex.Message,true);}
  finally{busy=false;State();RefreshHome();if(activeTab=="Insights")Insights(insightIndex);}
 }
 void ResetItems(){
  var checks=sample||db.ContainsKey("0")?new List<string>():PlannerChecks();owned.Clear();if(sample)ClearSearch();
  if(sample){
   db=new Dictionary<string,Item>();
   string[] names={"Azure Crown","Silver Wings","Ember Visor","Polar Cap","Mint Fedora","Nova Horns","Moon Halo","Sky Mask","Cobalt Star","Forest Band","Plum Shades","Leaf Pin","Glacier Scarf","Pink Beanie","Lunar Bloom","Copper Gear","Sun Badge","Cloud Pin","Royal Band","Solar Crown","Frost Cape","Sea Charm","Lilac Gem","Gemstone Cap","Sky Band","Azure Scarf","Lilac Hood","Amber Star","Pearl Crown","Leaf Wings","Ruby Scarf"};
   int[] vals={1000,1050,1100,1000,4000,4100,4050,4150,500,520,555,550,330,340,350,250,255,260,2000,3000,3100,2100,2150,3200,680,695,705,780,790,805,810};
   for(int i=0;i<names.Length;i++){
    Item x=new Item{name=names[i],key=names[i].ToLowerInvariant(),id=i.ToString(),value=i==7?-1:vals[i],rap=i==7?vals[i]:vals[i]*91/100,d=2+i%3,t=2+i%2};
    db[x.id]=x;if(i<4)owned.Add(x);
   }
   Notice("Demo only. Check one item or combine two to four.");
  }else{
   db=real;ReadInventory();
   Notice("Enter a username or ID, or connect in Accounts.");
  }
  ReloadAssistant();FilterResults();ShowProfile(sample?"Demo":currentUser,sample?0:currentUid);State();FillBag();if(!sample&&checks.Count>0)RestoreChecks(checks);
  RestoreDraft();Presence13();NotifyFrames();RefreshHome();if(activeTab=="Insights")Insights(insightIndex);ColorRail();partnerSerial++;partnerPool.Clear();partnerName="";partnerId=0;partnerBtn12.Enabled=true;if(studio.Visible)List12();if(reports12.Visible)DisplayReport();if(toolsPage.Visible){db.TryGetValue(extra.query??"",out focusItem);focusItem=focusItem??db.Values.FirstOrDefault();SelectTool(toolIndex);}if(marketPage.Visible){LoadFrames();RefreshMarket();}
 }
 void Save(){
  if(!sample&&db.Count>0)try{Directory.CreateDirectory(folder);File.WriteAllLines(saved,owned.Select(x=>x.id));}catch{Notice("Selection could not be saved.",true);}
 }
 void Remove(){
  if(busy||bag.CurrentRow==null)return;
  int i=bag.CurrentRow.Index;if(i>=owned.Count)return;
  if(!sample){if(i<liveRows)Copies.hidden.Add(owned[i].id);else Copies.added.Remove(owned[i].id);RebuildInventory(true);return;}
  filling=true;owned.RemoveAt(i);bag.Rows.RemoveAt(i);filling=false;Save();Plan();
 }
 void AddRow(DataGridView grid,Item item){
  string name=(item.projected?"⚠ ":item.hyped?"↑ ":"")+item.name;
  string v=Market.Number(item.value),r=Market.Number(item.rap);
  int i=grid==bag?grid.Rows.Add(false,Thumbs.blank,name,v,r):grid.Rows.Add(name,v,r,item.Demand,item.Trend);
  if(grid==bag&&Locked(item)){grid.Rows[i].Cells[0].ReadOnly=true;grid.Rows[i].Cells["Limited"].Value="[Locked] "+item.name;}
  if(grid==targets){grid.Rows[i].Height=38;grid.Rows[i].Cells["Preview"].Value=sample?Thumbs.Sample(item.id):Thumbs.Get(item.id);}
  grid.Rows[i].Tag=item;if(grid==bag&&sample)grid.Rows[i].Cells[1].Value=Thumbs.Sample(item.id);
  grid.Rows[i].Cells["Limited"].ToolTipText=item.name+(item.projected?"  • Projected":"")+(item.hyped?"  • Hyped":"");
  if(item.projected)grid.Rows[i].DefaultCellStyle.ForeColor=themes[1][8];
 }
 void FillBag(){
  filling=true;bag.Rows.Clear();foreach(var item in owned)AddRow(bag,item);MarkCopies();filling=false;Save();Plan();
 }
 void ClearChecks(){
  filling=true;foreach(DataGridViewRow row in bag.Rows)row.Cells[0].Value=false;filling=false;Plan();
 }
 int previousCount=-1;
 int[] options={0};
 int ReturnCount(){return size.SelectedIndex<0?0:options[size.SelectedIndex];}
 void UpdateTradeTypes(int n){
  if(n==previousCount)return;
  int old=ReturnCount();
  previousCount=n;
  filling=true;
  options=n==0?new[]{0,2,3,4}:n==1?new[]{0,2,3,4}:n==2?new[]{1,3,4}:n==3?new[]{1,4}:new[]{1};
  size.Items.Clear();
  foreach(int option in options)size.Items.Add(n>4?"Too many items":option==0?(n==0?"Automatic":"Downgrade to 2–4"):option==1?"Upgrade to 1":"Downgrade to "+option);
  size.SelectedIndex=n>=2&&n<=3&&old>1?Array.IndexOf(options,Math.Max(n+1,old)):0;
  size.Enabled=n<4;
  filling=false;
 }
 int Percent(ComboBox c){return int.Parse(c.Text.TrimEnd('%'));}
 void Plan(){
  if(filling)return;
  var selected=bag.Rows.Cast<DataGridViewRow>().Where(r=>true.Equals(r.Cells[0].Value)).Select(r=>(Item)r.Tag).ToList();
  selected.RemoveAll(Locked);UpdateTradeTypes(selected.Count);
  ColorRail();count.Text=Holdings.Count+" items    "+Market.Totals(Holdings);
  give.Rows.Clear();targets.Rows.Clear();giveTotals.Text="";summary.Text="";
  if(selected.Count==0&&owned.Count==0&&Holdings.Count>0){action.Text=Copies.unknown?"Preview only":"All copies on hold";detail.Text="Check a held copy to plan ahead. Trading requires the hold to expire.";return;}
  if(Holdings.Count==0||selected.Count>4){
   action.Text=Holdings.Count==0?"Find your next trade":"Choose up to four items";
   detail.Text=Holdings.Count==0?"Load an inventory or add limiteds in Item Search.":"Uncheck items or click Clear checks to restore automatic mode.";return;
  }
  bool manual=selected.Count>0;
  int receive=ReturnCount();
  if(!manual&&!Unlocked().Any()){action.Text="All items locked";detail.Text="Unlock an item in Trade Builder.";return;}
  var m=Market.Planner18(manual?selected:Unlocked().ToList(),db.Values.Where(x=>!Blocked(x)),Percent(spread),Percent(gap),rap.Checked,receive,manual);
  bool up=m.upgrade;size.Enabled=manual?selected.Count<4:!up;
  action.Text=(manual?"Manual":"Automatic")+"   /   "+(up?"Upgrade "+m.give.Length+" items into one":"Downgrade "+m.give.Length+" into "+(receive==0?"2–4":receive.ToString()));
  detail.Text=m.give.Any(x=>x.projected)?"Projected item in your offer. Check recent sales.":manual?"Using only the checked copies. Clear checks to return to your chart.":up?"Four items fit your similarity range.":"No matching group of four. Offering your highest-priced item.";
  if(!up){
   long basis=m.give.Sum(x=>x.Price);
   detail.Text="Receive "+Market.Number(basis)+" – "+Market.Number(basis+basis*Percent(gap)/100)+" estimated   •   Up to +"+(basis*Percent(gap)/100).ToString("N0")+" ("+gap.Text+")"+(m.give.Any(x=>x.projected)?"   •   Projected item":"");
  }
  giveTotals.Text=Market.Totals(m.give);foreach(var item in m.give)AddRow(give,item);
  if(manual&&CheckedHold()){
   var held=bag.Rows.Cast<DataGridViewRow>().Where(r=>HeldRow(r)&&true.Equals(r.Cells[0].Value)).Select(r=>((Item)r.Tag).id).ToList();
   foreach(DataGridViewRow row in give.Rows)if(held.Remove(((Item)row.Tag).id))row.Cells["Limited"].Value=(Copies.unknown?"[Unverified] ":"[On hold] ")+row.Cells["Limited"].Value;
   detail.Text=(Copies.unknown?"Preview only. Hold status unverified. ":"Preview only until the hold expires. ")+(up?(m.give.Any(x=>x.projected)?"Projected item.":""):detail.Text);
  }
  give.ClearSelection();
  summary.Text=m.fallback18?"You receive   /   "+m.picks.Count+" alternatives using RAP estimates":m.picks.Count==0?"No match in range. Widen Max gap or change the item count.":"You receive   /   "+m.picks.Count+" ranked "+(m.picks.Count==1?"option":"options");
  long cost=m.give.Sum(x=>x.Price);int rank=0;
  foreach(var offer in m.picks){
   long delta=offer.total-cost;
   int i=targets.Rows.Add("#"+(++rank)+"    "+delta.ToString("+#,0;-#,0;0")+"  ("+((double)delta/cost).ToString("P1")+")",Market.Number(offer.items.Sum(x=>Math.Max(x.value,0)))+(offer.items.Any(x=>x.value<=0)?"*":""),Market.Number(offer.items.Sum(x=>Math.Max(x.rap,0)))+(offer.items.Any(x=>x.rap<=0)?"*":""),"Est.",Market.Number(offer.total));
   var row=targets.Rows[i];row.DefaultCellStyle.BackColor=themes[1][12];row.DefaultCellStyle.ForeColor=themes[1][delta>0?6:delta<0?7:3];
   row.Cells[0].ToolTipText="Estimated difference vs. your offer. * means partial total.";
   foreach(var item in offer.items)AddRow(targets,item);
  }
  targets.ClearSelection();
 }
 [STAThread] public static void Main(){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  RunSingleInstance();
 }
}
