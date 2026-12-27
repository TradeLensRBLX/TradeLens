using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

partial class TradeLens {
 const string DealsUrl16="https://www.rolimons.com/deals";
 Form feed16;
 static bool DealsPage16(string address){
  Uri u;
  return Uri.TryCreate(address,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.IsDefaultPort&&u.UserInfo==""&&
   (u.Host=="www.rolimons.com"||u.Host=="rolimons.com")&&u.AbsolutePath.TrimEnd('/')=="/deals";
 }
 void OpenDeals16(){
  if(feed16!=null&&!feed16.IsDisposed){feed16.WindowState=FormWindowState.Normal;feed16.Activate();return;}
  var p=themes[7];
  var f=feed16=new Form{Text="TradeLens   /   Rolimon's Deals",Icon=Icon,ClientSize=new Size(980,600),MinimumSize=new Size(480,340),StartPosition=FormStartPosition.CenterParent,BackColor=p[0]};
  var deals16=new Panel{Dock=DockStyle.Fill,BackColor=p[1]};
  var dealsMessage16=new Label{Dock=DockStyle.Fill,ForeColor=p[5],TextAlign=ContentAlignment.MiddleCenter,Cursor=Cursors.Hand,Text="Open the live Rolimon's Deals page in your browser"};
  dealsMessage16.Click+=(s,e)=>Browse(DealsUrl16);
  deals16.Controls.Add(dealsMessage16);f.Controls.Add(deals16);
  Act(f,"Open in browser",0,0,160,40,()=>Browse(DealsUrl16)).Dock=DockStyle.Bottom;
  f.Show(this);
#if WINDOWS_OCR && !CHECK13
  try{WidgetRuntime14.Register();StartDeals16(deals16,dealsMessage16);}catch{dealsMessage16.Text="WebView2 unavailable. Click to open Rolimon's Deals.";}
#endif
 }
#if WINDOWS_OCR
 async void StartDeals16(Panel deals16,Label dealsMessage16){
  Microsoft.Web.WebView2.WinForms.WebView2 web=null;
  try{
   dealsMessage16.Text="Loading Rolimon's Deals...   /   Open in browser";
   if(!loaderSet14){
    Microsoft.Web.WebView2.Core.CoreWebView2Environment.SetLoaderDllFolderPath(WidgetRuntime14.Loader(folder));
    loaderSet14=true;
   }
   var env=await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null,System.IO.Path.Combine(folder,"RolimonsDeals16"));
   if(deals16.IsDisposed)return;
   web=new Microsoft.Web.WebView2.WinForms.WebView2{Dock=DockStyle.Fill,DefaultBackgroundColor=Color.FromArgb(22,23,27)};
   deals16.Controls.Add(web);
   var opts=env.CreateCoreWebView2ControllerOptions();opts.IsInPrivateModeEnabled=true;
   await web.EnsureCoreWebView2Async(env,opts);
   if(web.IsDisposed)return;
   var core=web.CoreWebView2;
   core.Settings.AreHostObjectsAllowed=false;core.Settings.IsWebMessageEnabled=false;
   core.Settings.IsPasswordAutosaveEnabled=false;core.Settings.IsGeneralAutofillEnabled=false;
   core.DownloadStarting+=(s,e)=>e.Cancel=true;
   core.PermissionRequested+=(s,e)=>e.State=Microsoft.Web.WebView2.Core.CoreWebView2PermissionState.Deny;
   Action<string> visit=address=>{
    Uri u;if(!Uri.TryCreate(address,UriKind.Absolute,out u)||u.Scheme!="https"||!u.IsDefaultPort||u.UserInfo!="")return;
    if((u.Host=="www.rolimons.com"||u.Host=="rolimons.com")&&u.AbsolutePath.StartsWith("/item/")||
       u.Host=="www.roblox.com"&&u.AbsolutePath.StartsWith("/catalog/"))Browse(u.AbsoluteUri);
   };
   core.NewWindowRequested+=(s,e)=>{e.Handled=true;if(e.IsUserInitiated)visit(e.Uri);};
   core.NavigationStarting+=(s,e)=>{if(!DealsPage16(e.Uri)){e.Cancel=true;if(e.IsUserInitiated)visit(e.Uri);}};
   core.NavigationCompleted+=(s,e)=>{
    if(web.IsDisposed||e.WebErrorStatus==Microsoft.Web.WebView2.Core.CoreWebView2WebErrorStatus.OperationCanceled)return;
    if(e.IsSuccess&&e.HttpStatusCode<400)web.BringToFront();
    else{dealsMessage16.Text="Unable to load deals. Click to open Rolimon's in your browser.";dealsMessage16.BringToFront();}
   };
   web.ZoomFactor=0.9;
   core.Navigate(DealsUrl16);
  }catch{
   if(web!=null)web.Dispose();
   if(!dealsMessage16.IsDisposed)dealsMessage16.Text="Could not load the live feed. Click to open Rolimon's Deals.";
  }
 }
#endif
}
