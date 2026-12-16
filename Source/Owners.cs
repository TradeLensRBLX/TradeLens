using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using Dict=System.Collections.Generic.Dictionary<string,object>;
class OwnersPage {
 public List<Tuple<long,long>> offers=new List<Tuple<long,long>>();
 public Dictionary<long,int> copies=new Dictionary<long,int>();
 public Dictionary<long,string> names=new Dictionary<long,string>();
 public string next="";
 public long lowest=-1;public int hidden;
 static string Read(Dict d,string k){return d!=null&&d.ContainsKey(k)?Convert.ToString(d[k]):"";}
 public static OwnersPage Parse(string raw,bool listings=false){
  var p=new OwnersPage{sellers=listings};
  var doc=Market.Json().Deserialize<Dict>(raw);
  p.next=Read(doc,"nextPageCursor");
  foreach(Dict row in (System.Collections.IList)doc["data"]){
   long price=0;if(listings&&long.TryParse(Field(row,"price","priceInRobux","unitPrice"),out price)&&price>0&&(p.lowest<0||price<p.lowest))p.lowest=price;
   string key=listings?"seller":"owner";
   Dict owner=row.ContainsKey(key)?row[key] as Dict:null;long uid;
   string type=Field(owner,"type","sellerType","ownerType");
   string user=Field(owner,"id","userId",listings?"sellerId":"ownerId");
   if(user==""){user=Field(row,listings?"sellerId":"ownerId");type=Field(row,listings?"sellerType":"ownerType");}
   if(!long.TryParse(user,out uid)||uid<=0||(type!=""&&type!="1"&&!type.Equals("User",StringComparison.OrdinalIgnoreCase))){p.hidden++;continue;}
   if(listings&&price>0)p.offers.Add(Tuple.Create(uid,price));
   if(!p.copies.ContainsKey(uid))p.copies[uid]=0;
   p.copies[uid]++;
   var name=Field(owner,"name","username","userName");if(name!="")p.names[uid]=name;
  }
  p.offers.Sort((a,b)=>a.Item2.CompareTo(b.Item2));
  return p;
 }
 public void SetNames(string raw){
  var doc=Market.Json().Deserialize<Dict>(raw);
  foreach(Dict user in (System.Collections.IList)doc["data"]){
   long uid;string name=Read(user,"name");
   if(long.TryParse(Read(user,"id"),out uid)&&copies.ContainsKey(uid)&&name!="")names[uid]=name;
  }
 }
 public static string Link(long id,bool trade){return "https://www.roblox.com/users/"+id+(trade?"/trade":"/profile");}
 public bool sellers;
 public string listingId="",warning="";
 static string Field(Dict d,params string[] keys){
  foreach(var k in keys){var v=Read(d,k);if(!String.IsNullOrWhiteSpace(v))return v;}return "";
 }
 static string Collectible(string raw){
  var obj=Market.Json().Deserialize<Dict>(raw);Guid guid;
  var value=Field(obj,"collectibleItemId","CollectibleItemId");
  if(value==""&&obj.ContainsKey("data")){
   var data=obj["data"] as System.Collections.IList;
   if(data!=null&&data.Count>0)value=Field(data[0] as Dict,"collectibleItemId","CollectibleItemId");
  }
  return Guid.TryParse(value,out guid)?guid.ToString():"";
 }
 static async Task<string> ResolveItem(string id,Func<string,string,Task<string>> request){
  string result="";
  try{result=Collectible(await request("https://economy.roblox.com/v2/assets/"+id+"/details",null));}catch{}
  if(result=="")try{
   var body=Market.Json().Serialize(new{items=new[]{new{itemType="Asset",id=long.Parse(id)}}});
   result=Collectible(await request("https://catalog.roblox.com/v1/catalog/items/details",body));
  }catch{}
  return result;
 }
 public static async Task<OwnersPage> Listings(string id,string cursor,string collectible,Func<string,string,Task<string>> request){
  if(collectible=="")collectible=await ResolveItem(id,request);
  string url=collectible==""?"https://economy.roblox.com/v1/assets/"+id+"/resellers":"https://apis.roblox.com/marketplace-sales/v1/item/"+collectible+"/resellers";
  url+="?limit=50"+(cursor==""?"":"&cursor="+Uri.EscapeDataString(cursor));
  var page=Parse(await request(url,null),true);
  page.listingId=collectible;return page;
 }
 public static async Task<OwnersPage> Load(string id,string cursor,bool useSellers,string collectible,Func<string,string,Task<string>> request,Func<bool> current){
  OwnersPage p=null;
  if(useSellers)p=await Listings(id,cursor,collectible,request);
  else{
   var url="https://inventory.roblox.com/v2/assets/"+id+"/owners?limit=100&sortOrder=Desc"+(cursor==""?"":"&cursor="+Uri.EscapeDataString(cursor));
   try{p=Parse(await request(url,null));}catch{if(cursor!="")throw;}
   if(cursor==""&&(p==null||p.copies.Count==0)&&current()){
    try{
     var listed=await Listings(id,"","",request);
     if(listed.copies.Count>0||p==null||p.next=="")p=listed;
     else p.warning="No public listings. Try another owner page.";
    }catch{
     if(p==null)throw new Exception("Roblox did not return owners or sellers. Try Refresh later.");
     p.warning="Seller lookup unavailable. Try Refresh later.";
    }
   }
  }
  if(p==null||!current())return new OwnersPage();
  var missing=p.copies.Keys.Where(k=>!p.names.ContainsKey(k)).ToArray();
  if(missing.Length>0)try{p.SetNames(await request("https://users.roblox.com/v1/users",Market.Json().Serialize(new{userIds=missing,excludeBannedUsers=false})));}catch{}
  return p;
 }

}
partial class TradeLens{
 Label ownerTitle;bool showingSellers;string listingId="";DataGridView ownerTable;Label ownerStatus;Button moreOwners,refreshOwners;
 Timer ownerDelay;int ownerVersion,hiddenOwners;string nextOwners="";bool ownerBusy;
 Dictionary<long,DataGridViewRow> ownerRows=new Dictionary<long,DataGridViewRow>();
 HashSet<string> ownerCursors=new HashSet<string>();
 void SetupOwners(){
  ownerTitle=Txt("Current Owners",584,331,283,36,14,ink,true);
  refreshOwners=Btn("Refresh",873,331,104,()=>QueueOwners());
  moreOwners=Btn("Load more",986,331,119,()=>LoadOwners());
  ownerStatus=Txt("Select a limited to see public owners.",584,371,521,40,9,muted);
  ownerTable=Put(new DataGridView{BackgroundColor=panel,BorderStyle=BorderStyle.None,GridColor=bg,RowHeadersVisible=false,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,ReadOnly=true,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,EnableHeadersVisualStyles=false,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,ColumnHeadersHeight=30,CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal,ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None},584,414,521,267);
  ownerTable.Anchor=wide|AnchorStyles.Bottom;
  ownerTable.DefaultCellStyle=new DataGridViewCellStyle{BackColor=panel,ForeColor=ink,SelectionBackColor=Color.FromArgb(47,65,86),SelectionForeColor=ink,Font=new Font("Segoe UI",9),Padding=new Padding(4,0,3,0)};
  ownerTable.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle{BackColor=tile,ForeColor=muted,SelectionBackColor=tile,Font=new Font("Segoe UI",9,FontStyle.Bold)};
  ownerTable.RowTemplate.Height=35;
  foreach(string n in new[]{"Owner","Copies","Trade","Copy link"}){
   DataGridViewColumn c=n=="Copies"?(DataGridViewColumn)new DataGridViewTextBoxColumn():new DataGridViewLinkColumn{LinkColor=mint,ActiveLinkColor=ink,TrackVisitedState=false,LinkBehavior=LinkBehavior.HoverUnderline};
   c.Name=n;c.HeaderText=n;c.Width=n=="Copies"?70:n=="Trade"?82:108;c.SortMode=DataGridViewColumnSortMode.NotSortable;
   if(n=="Owner")c.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
   ownerTable.Columns.Add(c);
  }
  ownerTable.CellContentClick+=(s,e)=>{
   if(e.RowIndex<0||e.ColumnIndex<0||e.ColumnIndex==1||sample)return;
   long id=(long)ownerTable.Rows[e.RowIndex].Tag;
   var url=OwnersPage.Link(id,e.ColumnIndex!=0);
   try{if(e.ColumnIndex==3){Clipboard.SetText(url);ownerStatus.Text="Trade link copied for "+ownerTable.Rows[e.RowIndex].Cells[0].Value+".";}
    else Process.Start(url);}
   catch{ownerStatus.Text="Could not open or copy the link. "+url;}
  };
  Txt("Only public records are shown. Trading depends on each account’s settings.",584,684,521,29,9,muted).Anchor=low;
  ownerDelay=new Timer{Interval=500};ownerDelay.Tick+=(s,e)=>{ownerDelay.Stop();LoadOwners();};
  catalog.VisibleChanged+=(s,e)=>{if(catalog.Visible)QueueOwners();else{ownerDelay.Stop();ownerVersion++;}};
  FormClosed+=(s,e)=>ownerDelay.Dispose();
  moreOwners.Enabled=refreshOwners.Enabled=false;
 }
 void QueueOwners(){
  showingSellers=false;listingId="";ownerTitle.Text="Current Owners";ownerTable.Columns[0].HeaderText="Owner";ownerTable.Columns[1].HeaderText="Copies";
  ownerVersion++;ownerDelay.Stop();ownerBusy=false;ownerRows.Clear();ownerTable.Rows.Clear();ownerCursors.Clear();nextOwners="";hiddenOwners=0;
  moreOwners.Enabled=false;refreshOwners.Enabled=chosen!=null&&!sample;
  ownerStatus.Text=chosen==null?"Select an item.":sample?"Demo only. Owner links are disabled.":"Checking public owners…";
  if(chosen!=null&&chosen.id.StartsWith("b:")){refreshOwners.Enabled=false;ownerStatus.Text="Bundle ownership is unavailable through the asset endpoint.";return;}
  if(chosen==null||!catalog.Visible)return;
  if(sample){LoadOwners();return;}
  ownerDelay.Start();
 }
 async void LoadOwners(){
  if(ownerBusy||chosen==null||!catalog.Visible)return;
  int version=ownerVersion;string cursor=nextOwners;
  ownerBusy=true;moreOwners.Enabled=refreshOwners.Enabled=false;ownerStatus.Text="Checking public owners…";
  try{
   OwnersPage page;
   if(sample){
    page=new OwnersPage();for(int i=1;i<=6;i++){page.copies[i]=i==2?2:1;page.names[i]="DemoOwner"+i;}
   }else page=await OwnersPage.Load(chosen.id,cursor,showingSellers,listingId,Api.Request,()=>!IsDisposed&&version==ownerVersion);
   if(IsDisposed||version!=ownerVersion)return;
   ApplyOwners(page,cursor);
  }catch(Exception ex){
   if(!IsDisposed&&version==ownerVersion)ownerStatus.Text="Could not load public owners. "+ex.Message;
  }finally{
   if(!IsDisposed&&version==ownerVersion){ownerBusy=false;moreOwners.Enabled=nextOwners!="";refreshOwners.Enabled=!sample;}
  }
 }
 void ApplyOwners(OwnersPage page,string cursor){
  showingSellers=page.sellers;listingId=page.listingId;
  ownerTitle.Text=showingSellers?"Marketplace Sellers":"Current Owners";
  ownerTable.Columns[0].HeaderText=showingSellers?"Seller":"Owner";
  ownerTable.Columns[1].HeaderText=showingSellers?"Listed":"Copies";
  int start=ownerTable.Rows.Count;
  foreach(var entry in page.copies){
   long uid=entry.Key;string name=page.names.ContainsKey(uid)?"@"+page.names[uid]:"User "+uid;
   DataGridViewRow row;
   if(!ownerRows.TryGetValue(uid,out row)){
    int idx=ownerTable.Rows.Add(name,entry.Value,sample?"Demo":"Trade",sample?"Demo":"Copy link");
    row=ownerTable.Rows[idx];row.Tag=uid;ownerRows[uid]=row;
    row.Cells[0].ToolTipText=sample?"Demo account":"Open profile • "+uid;
    if(!sample)row.Cells[2].ToolTipText=row.Cells[3].ToolTipText=OwnersPage.Link(uid,true);
   }else{row.Cells[1].Value=(int)row.Cells[1].Value+entry.Value;if(page.names.ContainsKey(uid))row.Cells[0].Value=name;}
  }
  hiddenOwners+=page.hidden;ownerCursors.Add(cursor);nextOwners=ownerCursors.Contains(page.next)?"":page.next;
  ownerTable.ClearSelection();if(start<ownerTable.Rows.Count)ownerTable.FirstDisplayedScrollingRowIndex=start;
  string msg=showingSellers?(ownerRows.Count==0?"No public sellers found.":ownerRows.Count+" public sellers. Only listed copies are shown."):(ownerRows.Count==0?"Roblox returned no visible owner IDs.":ownerRows.Count+" public owners loaded.");
  ownerStatus.Text=sample?"Sample accounts only. Links are disabled in demo mode.":msg+" "+page.warning+"  •  "+DateTime.Now.ToString("t");
 }
}
