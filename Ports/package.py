import io, os, tarfile, zipfile, plistlib, struct, hashlib, time
from pathlib import Path
os.chdir(Path(__file__).parent)
src=Path("Source")
def data(s):
    return Path(s).read_bytes()
def text(s):
    return Path(s).read_text(encoding="utf-8-sig").replace("\r\n","\n").encode()
def archive(file,files):
    with zipfile.ZipFile(file,"w",compression=zipfile.ZIP_DEFLATED) as z:
        for name,(content,mode) in files.items():
            info=zipfile.ZipInfo(name,time.localtime()[:6])
            info.create_system=3
            info.external_attr=(0o100000|mode)<<16
            z.writestr(info,content,compress_type=zipfile.ZIP_DEFLATED)
    with zipfile.ZipFile(file) as z:
        assert z.testzip() is None
        for name,(content,mode) in files.items():
            assert (z.getinfo(name).external_attr>>16)&511==mode and z.read(name)==content
def tar(files):
    buf=io.BytesIO()
    with tarfile.open(mode="w:gz",fileobj=buf,format=tarfile.GNU_FORMAT) as t:
        for name,(c,m) in files.items():
            i=tarfile.TarInfo(name);i.mode=m;i.size=len(c);i.mtime=int(time.time())
            i.uname=i.gname="root";t.addfile(i,io.BytesIO(c))
    buf.seek(0)
    with tarfile.open(fileobj=buf,mode="r:gz") as t:
        for name,(c,m) in files.items():
            assert t.getmember(name).mode==m and t.extractfile(name).read()==c
    return buf.getvalue()
def chunk(name,body):
    return name.encode()+struct.pack(">I",len(body)+8)+body
icns=chunk("icns",b"".join(chunk(k,data(f"icon{v}.png")) for k,v in [("icp4",16),("icp5",32),("icp6",64),("ic07",128),("ic08",256)]))
plist=plistlib.dumps(dict(CFBundleName="TradeLens",CFBundleIdentifier="com.systxm32.tradelens",CFBundleDisplayName="TradeLens",CFBundlePackageType="APPL",CFBundleExecutable="TradeLens",CFBundleIconFile="TradeLens.icns",CFBundleShortVersionString="15.3.0",CFBundleVersion="15300",NSHighResolutionCapable=True))
app=(data(src/"TradeLens.exe"),0o644)
readme=(text('README.md'),0o644)
prefix="TradeLens.app/Contents/"
mac={prefix+"Info.plist":(plist,0o644),prefix+"MacOS/TradeLens":(text("mac-launch"),0o755),prefix+"Resources/TradeLens.icns":(icns,0o644),prefix+"Resources/TradeLens.exe":app,"README.txt":readme}
archive("TradeLens-v15.3.0-macOS.zip",mac)
linux=(text("linux-launch"),0o755)
portable={"TradeLens/tradelens":linux,"TradeLens/TradeLens.exe":app,"TradeLens/README.txt":readme,"TradeLens/TradeLens.png":(data('icon256.png'),0o644)}
Path("TradeLens-v15.3.0-Linux.tar.gz").write_bytes(tar(portable))
desktop=b"""[Desktop Entry]
Version=1.0
Type=Application
Name=TradeLens
Comment=Plan Roblox limited trades and compare inventory values
Exec=/usr/bin/tradelens
Icon=tradelens
Categories=Utility;
Terminal=false
StartupNotify=false
"""
files={"./usr/lib/tradelens/TradeLens.exe":app,"./usr/bin/tradelens":linux,"./usr/share/applications/tradelens.desktop":(desktop,0o644),"./usr/share/doc/tradelens/README":readme}
for side in (16,32,64,128,256):
    files[f"./usr/share/icons/hicolor/{side}x{side}/apps/tradelens.png"]=(data(f"icon{side}.png"),0o644)
control=b"""Package: tradelens
Version: 15.3.0
Section: utils
Priority: optional
Architecture: all
Maintainer: TradeLens <systxm32@users.noreply.github.com>
Depends: mono-runtime (>= 6.8), libmono-system-windows-forms4.0-cil, libmono-system-web-extensions4.0-cil, libmono-system-net-http4.0-cil, libmono-system-security4.0-cil, libgdiplus, ca-certificates-mono, fonts-dejavu-core
Recommends: xdg-utils, tesseract-ocr, tesseract-ocr-eng
Homepage: https://github.com/TradeLensRBLX/TradeLens
Description: Desktop planner for Roblox limited trades
 Compare items and public inventories, plan upgrades and downgrades,
 and monitor price changes with the Mono desktop runtime.
"""
md5="".join(hashlib.md5(c).hexdigest()+"  "+n[2:]+"\n" for n,(c,m) in files.items()).encode()
deb=bytearray(b"!<arch>\n")
for n,c in [('debian-binary',b'2.0\n'),('control.tar.gz',tar({'./control':(control,0o644),'./md5sums':(md5,0o644)})),('data.tar.gz',tar(files))]:
    header=f"{n:<16}{int(time.time()):<12}{0:<6}{0:<6}{'100644':<8}{len(c):<10}\x60\n".encode()
    assert len(header)==60
    deb+=header+c+b'\n'*(len(c)%2)
Path("tradelens_15.3.0_all.deb").write_bytes(deb)
sources={f"Source/{p.name}":(data(p),0o755 if p.suffix=='.sh' else 0o644) for p in src.iterdir() if p.suffix in ['.cs','.ps1','.sh','.json','.ico'] or p.name in ('Wordmark.png','logo.png','Brand32.png')}
for n in ["README.md","mac-launch","linux-launch","package.py"]+[f"icon{s}.png" for s in (16,32,64,128,256)]:
    sources[n]=(data(n),0o755 if n.endswith("-launch") else 0o644)
archive("TradeLens-v15.3.0-Ports-Source.zip",sources)
print("Verified Mac bundle, Linux archive, Debian members and source ZIP.")
