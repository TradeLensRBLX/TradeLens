# TradeLens 15.3.0 for macOS and Linux

Experimental desktop compatibility builds by u1u (@systxm on Discord). Item data comes from Rolimon's. Built and checked on Windows. Real Mac and Linux sessions and live API calls have not been verified.

## macOS

1. Install a compatible Wine build for your Mac with Wine Mono support. WineHQ packages are available at https://github.com/Gcenx/macOS_Wine_builds/releases. Check the runtime's CPU and OS requirements. Apple Silicon may require Rosetta for Intel-only Wine builds.
2. Extract the ZIP and move TradeLens.app into Applications. Open it in Finder. This app is unsigned and unnotarized. macOS may block it. Follow your device's security policy.
3. The launcher looks for Wine Stable, Devel, Staging or Wine in Applications or the user Applications directory, then checks the usual Homebrew paths. Allow time on first launch for Wine to initialize. If Wine offers its Wine Mono installer, that runtime is needed for this app.
4. Wine uses a dedicated prefix under ~/Library/Application Support/TradeLens/Wine. An existing Wine Mono install in another prefix may not apply here. Wine Mono information is at https://github.com/wine-mono/wine-mono.

This is a Wine launcher with a managed desktop application. Wine is a separate download. Native macOS Discord Rich Presence is unavailable in this build.

## Linux

For Debian or Ubuntu, open the .deb in a graphical package installer with dependency resolution or run the following from the download directory.

    sudo apt install ./tradelens_15.3.0_all.deb

Open TradeLens in the Applications menu. For the portable archive, extract it, keep the files together and open the executable named tradelens. From a terminal in the extracted folder run ./tradelens. The .exe inside is a managed Mono assembly.

Use a desktop with X11 or XWayland, Mono 6.8+ with Windows Forms, System.Web.Extensions, System.Net.Http, libgdiplus, trusted CA certificates and fonts. On Debian or Ubuntu the full runtime can be installed with the following command.

    sudo apt install mono-complete libgdiplus ca-certificates-mono fonts-dejavu-core

Linux Discord Rich Presence is experimental and looks for desktop Discord's IPC socket in XDG_RUNTIME_DIR. Sandboxed clients may not expose that socket.

## Screenshot scanner

Under Trade Assistant choose Scan screenshot. Linux text recognition needs /usr/bin/tesseract and English language data. On macOS the Wine build supports image review, matching loaded thumbnails and manual entry only.

## First use

Open Planner and enter your Roblox username or ID for public lookup. Optional browser sign-in is available under Accounts. These experimental builds do not save sign-in credentials. Sign-in requires the browser and TradeLens to share localhost on port 43819. Use Market for all items and Watchlist for saved favorites. Refresh again after at least 90 seconds for price comparisons. No Roblox password or cookie is needed. Trade Bot offers preview matching only on these builds. Auto-send requires Windows.

## Differences from Windows

- The app uses the same v15.3.0 Planner, Home, Market, reports, simulator and trade logic. Fonts, icons and scaling can vary. Use a desktop resolution of at least 1200 by 750.
- Preferences and history stay in local files under the current user's local application data directory in TradeLens-Unix. The launcher sets private creation permissions. Settings are separate from Windows and are not encrypted. Webhook URLs are kept in memory only. Re-enter them after restarting.
- Closing during active monitoring minimizes the app. Stop monitoring in Webhooks before quitting. Keep the session running and online for background checks. Windows tray, sign-in startup and balloon notifications are unavailable. Local alerts appear in the app.
- The builds are unsigned. Neither the Mac nor Linux runtime is bundled.

## Source package

Build the managed app in Source with build.ps1 on Windows or sh build.sh on a Mono development system. Run package.py from the parent folder with Python 3.10+ to create the archives. The Windows check.ps1 suite uses local fixtures. A real desktop or virtual display is required for the GUI tests. No installer scripts run as root.
