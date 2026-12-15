using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

class SavedOffer {
 public string[] give,take;
 public string namesA,namesB;
 public decimal[] money;
 public long stamp,cost,received;
 public bool completed,declined,template;public long owner;
 public Evaluation Reprice(Dictionary<string,Item> catalog){
  if(!give.Concat(take).All(catalog.ContainsKey))return null;
  return new Evaluation(give.Select(id=>catalog[id]).ToArray(),take.Select(id=>catalog[id]).ToArray(),(long)money[0],(long)money[2]);
 }
}
partial class TradeLens {
 List<SavedOffer> journal=new List<SavedOffer>();
 Label journalStatus;
 bool SaveOffer(){
  var a=halves[0];var b=halves[1];
  var e=new Evaluation(a.Filled,b.Filled,a.Cash,b.Cash);
  if(e.verdict=="Incomplete"){journalStatus.Text="Add an item on each side first.";return false;}
  if(journal.Count>=200){journalStatus.Text="Remove a saved offer first (200 max).";return false;}
  journal.Insert(0,new SavedOffer{owner=currentUid,give=a.Filled.Select(x=>x.id).ToArray(),take=b.Filled.Select(x=>x.id).ToArray(),
   namesA=String.Join(" + ",a.Filled.Select(x=>x.name)),namesB=String.Join(" + ",b.Filled.Select(x=>x.name)),
   money=new[]{a.robux.Value,a.usd.Value,b.robux.Value,b.usd.Value},stamp=Reading.Now,cost=e.cost,received=e.received});
  SaveInputs();journalStatus.Text="Saved  •  "+journal.Count+" offers";return true;
 }
 void RecallOffer(SavedOffer offer){
  if(offer.Reprice(db)==null)return;
  changing=true;
  for(int k=0;k<2;k++){
   var h=halves[k];h.items=new Item[4];var ids=k==0?offer.give:offer.take;
   for(int j=0;j<ids.Length;j++)h.items[j]=db[ids[j]];
   h.robux.Value=offer.money[k*2];h.usd.Value=offer.money[k*2+1];
  }
  changing=false;picker.Hide();DrawTrade();
 }
 void JournalDialog(){
  using(var d=new Form{Text="TradeLens   /   Offer journal",Icon=Icon,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=bg,ClientSize=new Size(920,530),AutoScaleMode=AutoScaleMode.None}){
   Caption(d,"Offer journal",20,9,265,42,17,ink,true);
   Caption(d,"Original and current differences use Value or RAP and net Robux. USD is excluded.",257,11,650,39,10,muted);
   var table=Place(d,new DataGridView{ReadOnly=true,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,EnableHeadersVisualStyles=false,RowHeadersVisible=false,BorderStyle=BorderStyle.None,ColumnHeadersHeight=32,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill},20,60,880,244);
   foreach(string title in new[]{"Saved","Status","Give","Receive","Original Δ","Current Δ","Now %","Verdict"})table.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=title,SortMode=DataGridViewColumnSortMode.NotSortable,FillWeight=title=="Saved"?150:100});
   var description=Place(d,new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,Font=new Font("Segoe UI",10)},20,318,880,140);
   Func<SavedOffer> pick=()=>table.CurrentRow==null?null:table.CurrentRow.Tag as SavedOffer;
   var load=Act(d,"Load into Assistant",20,474,198,36,()=>{var o=pick();if(o!=null&&o.Reprice(db)!=null){RecallOffer(o);d.Close();}});
   Action reload=()=>{
    table.Rows.Clear();
    foreach(var o in journal){
     var now=o.Reprice(db);var r=table.Rows[table.Rows.Add(DateTimeOffset.FromUnixTimeSeconds(o.stamp).LocalDateTime.ToString("g"),o.completed?"Completed":"Offer",o.cost.ToString("N0"),o.received.ToString("N0"),Evaluation.Signed(o.received-o.cost),now==null?"—":Evaluation.Signed(now.delta),now==null?"—":Pct(PriceChange(now.cost,now.received)),now==null?"Missing":now.verdict)];
     r.Tag=o;if(now!=null)r.Cells[5].Style.ForeColor=themes[3][now.delta>0?6:now.delta<0?7:3];
    }
    if(journal.Count==0){load.Enabled=false;description.Text="Build a trade and click Save offer to compare it here.";}
    else table.CurrentCell=table.Rows[0].Cells[0];
   };
   table.CurrentCellChanged+=(s,e)=>{
    var o=pick();if(o==null)return;var now=o.Reprice(db);load.Enabled=now!=null;
    description.Text="Give   "+o.namesA+"   + "+o.money[0]+" R$\r\nReceive   "+o.namesB+"   + "+o.money[2]+" R$\r\n\r\n"+(now==null?"Some items are missing from this catalog.":("At current prices, the receive side is worth "+Evaluation.Signed(now.delta)+" relative to keeping the give side.\r\nChange since saving   "+Evaluation.Signed(now.delta-(o.received-o.cost))+"      •      "+now.notes.FirstOrDefault()));
   };
   Act(d,"Toggle completed",228,474,177,36,()=>{var o=pick();if(o!=null){o.completed=!o.completed;o.declined=o.template=false;table.CurrentRow.Cells[1].Value=o.completed?"Completed":"Offer";SaveInputs();}});
   Act(d,"Remove",415,474,118,36,()=>{var o=pick();if(o!=null&&MessageBox.Show(d,"Remove the selected offer?","Offer journal",MessageBoxButtons.YesNo)==DialogResult.Yes){journal.Remove(o);SaveInputs();reload();}});
   var done=Act(d,"Done",780,474,120,36,()=>d.Close());d.CancelButton=done;
   PaintTree(d,themes[3]);reload();d.ShowDialog(this);
   journalStatus.Text=journal.Count+" saved offers";
  }
 }
 void ExchangeTheme(bool save){
  using(FileDialog dialog=save?(FileDialog)new SaveFileDialog():new OpenFileDialog()){
   dialog.Filter="TradeLens theme|*.tltheme";dialog.FileName=save?"My TradeLens theme.tltheme":"";
   if(dialog.ShowDialog(this)!=DialogResult.OK)return;
   try{
    if(save){File.WriteAllLines(dialog.FileName,themes.Select(p=>p.Encode()));themeMessage.Text="Exported all tab colors";return;}
    if(new FileInfo(dialog.FileName).Length>8192)throw new FormatException();
    var palettes=File.ReadAllLines(dialog.FileName).Select(Palette.Decode).ToArray();
    if(palettes.Length!=areas.Length)throw new FormatException();
    before=themes;themes=palettes;SaveTheme();StyleAll();
   }catch{themeMessage.Text="Unable to "+(save?"export":"import")+" this theme.";}
  }
 }
}
