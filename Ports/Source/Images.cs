using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dict=System.Collections.Generic.Dictionary<string,object>;

static class Thumbs {
 public static Bitmap blank=Tile("...");
 static Dictionary<string,Image> cache=new Dictionary<string,Image>();
 static Dictionary<string,DateTime> retry=new Dictionary<string,DateTime>();
 static Bitmap Tile(string label){
  var b=new Bitmap(96,96);
  using(var g=Graphics.FromImage(b)){
   g.Clear(Color.FromArgb(40,43,48));
   using(var font=new Font("Segoe UI",17,FontStyle.Bold))TextRenderer.DrawText(g,label,font,new Rectangle(0,0,96,96),Color.LightSteelBlue,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
  }return b;
 }
 public static Image Sample(string id){
  if(!cache.ContainsKey("d"+id))cache["d"+id]=Tile("D"+id);
  return cache["d"+id];
 }
 public static Image Get(string id){return cache.ContainsKey(id)?cache[id]:blank;}
 public static bool Needs(string id){return !cache.ContainsKey(id)&&(!retry.ContainsKey(id)||retry[id]<DateTime.UtcNow);}
 public static Dictionary<string,string> Links(string json){
  var map=new Dictionary<string,string>();
  var data=Market.Json().Deserialize<Dict>(json);
  foreach(Dict row in (System.Collections.IList)data["data"]){
   Uri uri;
   if(Convert.ToString(row["state"])=="Completed"&&Uri.TryCreate(Convert.ToString(row["imageUrl"]),UriKind.Absolute,out uri)&&uri.Scheme=="https"&&uri.Host.EndsWith(".rbxcdn.com",StringComparison.OrdinalIgnoreCase))map[Convert.ToString(row["targetId"])]=uri.AbsoluteUri;
  }return map;
 }
 static async Task<Image> Download(string url,int n){
  var service=System.Net.ServicePointManager.FindServicePoint(new Uri(url));
  if(service.ConnectionLimit<8)service.ConnectionLimit=8;
  var bytes=await Api.client.GetByteArrayAsync(url).ConfigureAwait(false);
  using(var stream=new MemoryStream(bytes))using(var src=Image.FromStream(stream))return new Bitmap(src,n,n);
 }
 public static async Task<Image> Avatar(long uid){
  var map=Links(await Api.Request("https://thumbnails.roblox.com/v1/users/avatar?userIds="+uid+"&size=420x420&format=Png&isCircular=false",null));
  return await Download(map[uid.ToString()],360);
 }
 static async Task Fetch(string id,string url){try{cache[id]=await Download(url,96);retry.Remove(id);}catch{}}
 public static async Task Batch(string[] ids){
  var bundles=ids.Where(id=>id.StartsWith("b:")).ToArray();
  foreach(var id in bundles)retry[id]=DateTime.UtcNow.AddSeconds(60);
  if(bundles.Length>0)try{
   var images=Links(await Api.Request("https://thumbnails.roblox.com/v1/bundles/thumbnails?bundleIds="+String.Join(",",bundles.Select(id=>id.Substring(2)))+"&size=150x150&format=Png&isCircular=false",null));
   await Task.WhenAll(bundles.Where(id=>images.ContainsKey(id.Substring(2))).Select(id=>Fetch(id,images[id.Substring(2)])));
  }catch{}
  ids=ids.Except(bundles).ToArray();if(ids.Length==0)return;
  foreach(var id in ids)retry[id]=DateTime.UtcNow.AddSeconds(60);
  try{
   var links=Links(await Api.Request("https://thumbnails.roblox.com/v1/assets?assetIds="+String.Join(",",ids)+"&size=150x150&format=Png&isCircular=false",null));
   for(int i=0;i<ids.Length;i+=8)await Task.WhenAll(ids.Skip(i).Take(8).Where(links.ContainsKey).Select(id=>Fetch(id,links[id])));
  }catch{}
 }
}
partial class TradeLens {
 Button searchRolimons,searchRoblox,marketRolimons,marketRoblox;
 static string ListingUrl(Item item,bool roblox){
  if(item==null||String.IsNullOrEmpty(item.id))return null;
  string bundle=String.IsNullOrEmpty(item.bundle)?LimitedIndex.Bundle(item.id):item.bundle;
  bool isBundle=!String.IsNullOrEmpty(bundle);
  string raw=isBundle?bundle:item.id;
  long id;
  if(!long.TryParse(raw,System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out id)||id<=0)return null;
  return (roblox?(isBundle?"https://www.roblox.com/bundles/":"https://www.roblox.com/catalog/"):(isBundle?"https://www.rolimons.com/bundle/":"https://www.rolimons.com/item/"))+id;
 }
 void OpenListing(Item item,bool roblox){
  string url=ListingUrl(item,roblox);
  if(!sample&&url!=null)Browse(url);
 }
 void SetListingButtons(Button rolimons,Button roblox,Item item){
  rolimons.Enabled=roblox.Enabled=!sample&&ListingUrl(item,false)!=null;
  rolimons.AccessibleName="Open on Rolimon's"+(item==null?"":" - "+item.name);
  roblox.AccessibleName="Open on Roblox"+(item==null?"":" - "+item.name);
 }
 ListBox results;PictureBox preview;Item chosen;Timer poll;bool loading;Label itemTitle,itemData,searchStatus;Button addButton;
 void SetupSearch(){
  import=Btn("Import JSON",425,77,127,Import);
  Txt("Item Search",22,72,385,44,19,ink,true);
  Txt("Search by name, acronym or asset ID",22,119,530,26,10,muted);
  search=Put(new TextBox{BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",14)},22,151,530,34);
  search.AccessibleName="Search limiteds";
  results=Put(new ListBox{DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=58,IntegralHeight=false,BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle},22,201,530,485);results.Anchor=fixedPos|AnchorStyles.Bottom;
  itemTitle=Txt("",584,68,312,54,15,mint,true);
  searchRolimons=Btn("Rolimon's",902,78,105,()=>OpenListing(chosen,false));
  searchRoblox=Btn("Roblox",1014,78,91,()=>OpenListing(chosen,true));
  SetListingButtons(searchRolimons,searchRoblox,null);
  preview=Put(new PictureBox{SizeMode=PictureBoxSizeMode.Zoom,BackColor=panel},584,130,146,140);
  itemData=Txt("",744,130,365,140,10,ink);
  addButton=Btn("Add to inventory",584,282,252,AddItem,true);
  searchStar=Btn("Watch",848,282,106,()=>ToggleStar(chosen));
  Btn("Back to planner",964,282,141,()=>Switch(false));
  searchStatus=Txt("",22,685,530,29,9,muted);
  SetupOwners();
  results.DrawItem+=(s,e)=>{
   if(e.Index<0||e.Index>=results.Items.Count)return;
   var it=(Item)results.Items[e.Index];var r=e.Bounds;
   using(var br=new SolidBrush((e.State&DrawItemState.Selected)!=0?themes[2][9]:themes[2][10]))e.Graphics.FillRectangle(br,r);
   e.Graphics.DrawImage(sample?Thumbs.Sample(it.id):Thumbs.Get(it.id),r.X+4,r.Y+3,46,46);
   var flags=TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine;
   TextRenderer.DrawText(e.Graphics,Badge13(it.id)+it.name,Font,new Rectangle(r.X+58,r.Y+4,r.Width-64,22),themes[2][3],flags);
   TextRenderer.DrawText(e.Graphics,"Value  "+Market.Number(it.value)+"     RAP  "+Market.Number(it.rap),Font,new Rectangle(r.X+58,r.Y+26,r.Width-64,21),themes[2][5],flags);
  };
  search.TextChanged+=(s,e)=>FilterResults();
  results.SelectedIndexChanged+=(s,e)=>Choose();
  search.KeyDown+=(s,e)=>{
   if(e.KeyCode==Keys.Escape){ClearSearch();e.SuppressKeyPress=true;}
   else if(e.KeyCode==Keys.Enter){if(chosen!=null)AddItem();e.SuppressKeyPress=true;}
   else if(results.Items.Count>0&&(e.KeyCode==Keys.Down||e.KeyCode==Keys.Up)){results.SelectedIndex=Math.Max(0,Math.Min(results.Items.Count-1,results.SelectedIndex+(e.KeyCode==Keys.Down?1:-1)));e.SuppressKeyPress=true;}
  };
  poll=new Timer{Interval=180};poll.Tick+=(s,e)=>UpdateImages();poll.Start();
  FormClosed+=(s,e)=>poll.Dispose();
 }
 void FilterResults(){
  string q=search.Text.Trim().ToLowerInvariant();
  var matches=Item.Find(sample?db.Values.AsEnumerable():db.Values.Concat(unpriced.Values),q).ToArray();
  results.BeginUpdate();results.Items.Clear();results.Items.AddRange(matches);
  if(matches.Length>0){results.SelectedIndex=0;results.TopIndex=0;}
  results.EndUpdate();Choose();
  searchStatus.Text=db.Count==0&&unpriced.Count>0?matches.Length.ToString("N0")+" offline matches. Refresh for live prices.":db.Count==0?"Load catalog prices first.":matches.Length==0?(legacyCatalog?"Older catalog. Refresh in 90 seconds for newer items.":"No matches. Try another name or ID."):matches.Length.ToString("N0")+" matching items   /   "+db.Count.ToString("N0")+" priced in catalog";
 }
 void Choose(){
  chosen=results.SelectedItem as Item;SetListingButtons(searchRolimons,searchRoblox,chosen);UpdateStar();QueueOwners();
  addButton.Enabled=chosen!=null&&chosen.Price>0&&!busy;
  if(chosen==null){itemTitle.Text="Select an item";preview.Image=null;itemData.Text="";return;}
  preview.Image=sample?Thumbs.Sample(chosen.id):Thumbs.Get(chosen.id);
  itemTitle.Text=Badge13(chosen.id)+chosen.name;
  string identity=chosen.id.StartsWith("b:")?"Bundle ID   "+chosen.bundle:"Asset ID   "+chosen.id+(chosen.bundle==""?"":"     Bundle ID   "+chosen.bundle);
  if(chosen.Price<=0){itemData.Text="Prices unavailable. This item cannot be valued yet.\n"+identity;return;}
  itemData.Text="Value   "+Market.Number(chosen.value)+"     RAP   "+Market.Number(chosen.rap)+"\nDemand   "+chosen.Demand+"     Trend   "+chosen.Trend+"\n"+identity+(chosen.projected?"     Projected":"")+(chosen.hyped?"     Hyped":"");
 }
 void ClearSearch(){search.Clear();FilterResults();}
 void AddItem(){
  if(busy||chosen==null||chosen.Price<=0)return;
  AddPlannerCopy(chosen);
  searchStatus.Text="Added "+chosen.name+" to your planner.   "+Holdings.Count+" items in inventory.";
 }
 async void UpdateImages(){
  if(sample||loading||IsDisposed||!Visible)return;
  var ids=new List<string>();if(home!=null&&home.Visible)ids.AddRange(HomeIds());if(assistant.Visible)AssistantImages(ids);
  if(choices.Visible)ids.AddRange(choices.Items.Cast<Item>().Skip(Math.Max(0,choices.TopIndex)).Take(7).Select(x=>x.id));
  if(marketRows.Visible&&Picked!=null)ids.Add(Picked.id);
  if(marketRows.Visible)ids.AddRange(marketRows.Items.Cast<Item>().Skip(Math.Max(0,marketRows.TopIndex)).Take(marketRows.Height/54+2).Select(x=>x.id));
  if(results.Visible)ids.AddRange(results.Items.Cast<Item>().Skip(Math.Max(0,results.TopIndex)).Take(results.Height/results.ItemHeight+2).Select(x=>x.id));
  if(catalog.Visible&&chosen!=null){ids.Add(chosen.id);preview.Image=Thumbs.Get(chosen.id);}
  if(targets.Visible){
   int first=Math.Max(0,targets.FirstDisplayedScrollingRowIndex);
   for(int i=first;i<Math.Min(targets.Rows.Count,first+targets.DisplayedRowCount(true)+4);i++){
    var row=targets.Rows[i];var a=row.Tag as Item;if(a==null)continue;
    ids.Add(a.id);var thumb=Thumbs.Get(a.id);if(row.Cells["Preview"].Value!=thumb)row.Cells["Preview"].Value=thumb;
   }
  }
  int start=bag.Visible?Math.Max(0,bag.FirstDisplayedScrollingRowIndex):bag.Rows.Count;
  for(int i=start;i<Math.Min(bag.Rows.Count,start+bag.DisplayedRowCount(true)+2);i++){
   var row=bag.Rows[i];var x=row.Tag as Item;if(x==null)continue;
   ids.Add(x.id);var img=Thumbs.Get(x.id);if(row.Cells[1].Value!=img)row.Cells[1].Value=img;
  }
  var batch=ids.Distinct().Where(Thumbs.Needs).Take(18).ToArray();
  if(batch.Length==0)return;
  loading=true;
  try{await Thumbs.Batch(batch);if(!IsDisposed){if(home.Visible)home.Invalidate();choices.Invalidate();marketRows.Invalidate();hero14.Invalidate();results.Invalidate();pickerList.Invalidate();personalItems.Invalidate();}}finally{loading=false;}
 }
}
