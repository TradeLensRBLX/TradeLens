$ErrorActionPreference='Stop'
$version='1.0.2903.40'
$sdk=Join-Path $PSScriptRoot "obj\WebView2-$version"
$archive="$sdk.zip"
$hash='EF128016DD1E51C59178C827ED5B8AA3322C57AFA8675D930F8109505542AD74'
New-Item -Force -Type Directory (Join-Path $PSScriptRoot 'obj') | Out-Null
if(!(Test-Path $archive)){
  Invoke-WebRequest -UseBasicParsing "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -OutFile $archive
}
if((Get-FileHash $archive -Algorithm SHA256).Hash -ne $hash){throw 'WebView2 SDK hash mismatch'}
Expand-Archive -LiteralPath $archive -DestinationPath $sdk -Force
$webRefs=@()
foreach($part in 'Core','WinForms'){
  $name="Microsoft.Web.WebView2.$part.dll"
  $webRefs+="/r:$sdk\lib\net462\$name"
  $webRefs+="/resource:$sdk\lib\net462\$name,$name"
}
foreach($arch in 'x64','x86'){
  $webRefs+="/resource:$sdk\runtimes\win-$arch\native\WebView2Loader.dll,loader-$arch"
}
$webRefs+="/resource:$sdk\LICENSE.txt,WebView2.LICENSE.txt"
$webRefs+="/resource:$sdk\NOTICE.txt,WebView2.NOTICE.txt"
