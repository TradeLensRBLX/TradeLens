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
  var bytes=await Api.client.GetByteArrayAsync(url);
  using(var stream=new MemoryStream(bytes))using(var src=Image.FromStream(stream))return new Bitmap(src,n,n);
 }
 public static async Task<Image> Avatar(long uid){
  var map=Links(await Api.Request("https://thumbnails.roblox.com/v1/users/avatar?userIds="+uid+"&size=420x420&format=Png&isCircular=false",null));
  return await Download(map[uid.ToString()],360);
 }
 static async Task Fetch(string id,string url){try{cache[id]=await Download(url,96);retry.Remove(id);}catch{}}
 public static async Task Batch(string[] ids){
  foreach(var id in ids)retry[id]=DateTime.UtcNow.AddSeconds(60);
  try{
   var links=Links(await Api.Request("https://thumbnails.roblox.com/v1/assets?assetIds="+String.Join(",",ids)+"&size=150x150&format=Png&isCircular=false",null));
   for(int i=0;i<ids.Length;i+=5)await Task.WhenAll(ids.Skip(i).Take(5).Where(links.ContainsKey).Select(id=>Fetch(id,links[id])));
  }catch{}
 }
}
partial class TradeLens {
 ListBox results;PictureBox preview;Item chosen;Timer poll;bool loading;Label itemTitle,itemData,searchStatus;Button addButton;
 void SetupSearch(){
  import=Btn("Import JSON",425,77,127,Import);
  Txt("Item Search",22,72,385,44,19,ink,true);
  Txt("Search by name, acronym or asset ID",22,119,530,26,10,muted);
  search=Put(new TextBox{BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Segoe UI",14)},22,151,530,34);
  search.AccessibleName="Search limiteds";
  results=Put(new ListBox{DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=58,IntegralHeight=false,BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.FixedSingle},22,201,530,485);results.Anchor=fixedPos|AnchorStyles.Bottom;
  itemTitle=Txt("",584,68,520,54,15,mint,true);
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
   TextRenderer.DrawText(e.Graphics,it.name,Font,new Rectangle(r.X+58,r.Y+4,r.Width-64,22),themes[2][3],flags);
   TextRenderer.DrawText(e.Graphics,"Value  "+Market.Number(it.value)+"     RAP  "+Market.Number(it.rap),Font,new Rectangle(r.X+58,r.Y+26,r.Width-64,21),themes[2][5],flags);
  };
  search.TextChanged+=(s,e)=>FilterResults();
  results.SelectedIndexChanged+=(s,e)=>Choose();
  search.KeyDown+=(s,e)=>{
   if(e.KeyCode==Keys.Escape){ClearSearch();e.SuppressKeyPress=true;}
   else if(e.KeyCode==Keys.Enter){if(chosen!=null)AddItem();e.SuppressKeyPress=true;}
   else if(results.Items.Count>0&&(e.KeyCode==Keys.Down||e.KeyCode==Keys.Up)){results.SelectedIndex=Math.Max(0,Math.Min(results.Items.Count-1,results.SelectedIndex+(e.KeyCode==Keys.Down?1:-1)));e.SuppressKeyPress=true;}
  };
  poll=new Timer{Interval=350};poll.Tick+=(s,e)=>UpdateImages();poll.Start();
  FormClosed+=(s,e)=>poll.Dispose();
 }
 void FilterResults(){
  string q=search.Text.Trim().ToLowerInvariant();
  var matches=db.Values.Where(x=>x.key.Contains(q)||x.id==q).OrderBy(x=>x.id==q?-1:x.key.IndexOf(q)).ThenBy(x=>x.name).ToArray();
  results.BeginUpdate();results.Items.Clear();results.Items.AddRange(matches);
  if(matches.Length>0){results.SelectedIndex=0;results.TopIndex=0;}
  results.EndUpdate();Choose();
  searchStatus.Text=db.Count==0?"Load catalog prices first.":matches.Length==0?"No matches. Try another name or ID.":matches.Length.ToString("N0")+" matching items";
 }
 void Choose(){
  chosen=results.SelectedItem as Item;UpdateStar();QueueOwners();
  addButton.Enabled=chosen!=null&&!busy;
  if(chosen==null){itemTitle.Text="Select an item";preview.Image=null;itemData.Text="";return;}
  preview.Image=sample?Thumbs.Sample(chosen.id):Thumbs.Get(chosen.id);
  itemTitle.Text=chosen.name;
  itemData.Text="Value   "+Market.Number(chosen.value)+"     RAP   "+Market.Number(chosen.rap)+"\nDemand   "+chosen.Demand+"     Trend   "+chosen.Trend+"\nAsset ID   "+chosen.id+(chosen.projected?"     Projected":"")+(chosen.hyped?"     Hyped":"");
 }
 void ClearSearch(){search.Clear();FilterResults();}
 void AddItem(){
  if(busy||chosen==null)return;
  owned.Add(chosen);AddRow(bag,chosen);Save();Plan();
  searchStatus.Text="Added "+chosen.name+" to your planner.   "+owned.Count+" items in inventory.";
 }
 async void UpdateImages(){
  if(sample||loading||IsDisposed||!Visible)return;
  var ids=new List<string>();if(assistant.Visible)AssistantImages(ids);
  if(marketRows.Visible)ids.AddRange(marketRows.Items.Cast<Item>().Skip(Math.Max(0,marketRows.TopIndex)).Take(marketRows.Height/54+2).Select(x=>x.id));
  if(results.Visible)ids.AddRange(results.Items.Cast<Item>().Skip(Math.Max(0,results.TopIndex)).Take(results.Height/results.ItemHeight+2).Select(x=>x.id));
  if(catalog.Visible&&chosen!=null){ids.Add(chosen.id);preview.Image=Thumbs.Get(chosen.id);}
  int start=bag.Visible?Math.Max(0,bag.FirstDisplayedScrollingRowIndex):bag.Rows.Count;
  for(int i=start;i<Math.Min(bag.Rows.Count,start+bag.DisplayedRowCount(true)+2);i++){
   var row=bag.Rows[i];var x=row.Tag as Item;if(x==null)continue;
   ids.Add(x.id);var img=Thumbs.Get(x.id);if(row.Cells[1].Value!=img)row.Cells[1].Value=img;
  }
  var batch=ids.Distinct().Where(Thumbs.Needs).Take(18).ToArray();
  if(batch.Length==0)return;
  loading=true;
  try{await Thumbs.Batch(batch);if(!IsDisposed){marketRows.Invalidate();results.Invalidate();pickerList.Invalidate();personalItems.Invalidate();}}finally{loading=false;}
 }
}
