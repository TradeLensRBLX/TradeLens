TradeLens for Windows 10/11
Open TradeLens.exe directly. This unsigned Windows Forms app uses .NET Framework 4.8.
Enter your Roblox username and click Load inventory. Your inventory must be public.
Check the items you want to give. Under Trade type choose Upgrade to 1 or Downgrade to the desired count.
Two items can downgrade into three or four. Three can downgrade into four. Clear checks restores automatic mode.
The highlighted rows are totals for the items directly below them. Value and RAP are separate.
A dash means unavailable and * indicates a partial total. Est. substitutes RAP for missing Value.
These are possible trades, not live offers. No trades are submitted. No passwords are needed.
The app stores selection IDs and catalog data under LocalAppData/TradeLens.
Import JSON accepts the saved response from
https://api.rolimons.com/items/v2/itemdetails
The source folder is optional. It includes the C# sources and build and test scripts.

Version 5
Load an inventory in Planner. The profile graph appears below the header.
The graph tries to read public Rolimon's history and keeps readings under LocalAppData/TradeLens.
Hover for exact totals. Use 1w, 1m, 3m, 6m or All and toggle the three series.
Each complete inventory lookup with fresh catalog data adds a snapshot including held items.
The planner excludes known holds. Local graph Value uses RAP when an assigned value is missing.
Incomplete inventories and manually edited selections do not generate new readings.
When external data is unavailable, only cached readings will appear. One reading makes one point.
Open Item Search and type a name, acronym or asset ID. Select a result and click Add to inventory.
Press Escape to clear search. Use Planner to return to the trade. Real inventory and search images come from Roblox thumbnails.
Unavailable images may stay blank.

Version 6 - Trade Assistant
Choose + or any slot to search the catalog. Click a result or press Enter.
Right-click to remove a copy. Use checked items copies your checked Planner selection into You Give.
The center button swaps the sides. Reset clears both sides.
Estimated cost uses assigned values or RAP for unvalued items, plus outgoing Robux.
Estimated return includes incoming Robux after a 30% fee, rounded down.
A difference within 2% of estimated cost is Fair. A larger gain is a Win and a larger deficit is a Loss.
The notes explain risk and demand separately. USD is an optional manual comparison only.
The app does not verify ownership, eligibility or acceptance and cannot send trades.

Version 7 - Current Owners
Select a limited in Item Search. TradeLens asks Roblox for public owners, 100 copies per page.
Click an owner to view their profile, Trade to open the Roblox trade page, or Copy link to copy its URL.
Load more appends public owners and updates copy counts. Refresh starts over from the first page.
Hidden and non-user records are omitted. Owners may have trading disabled. Links do not send offers.
If a direct link is unavailable, use the profile menu to check whether Trade Items is offered.


Version 7.3
When the initial public owner page has no usable accounts, TradeLens tries the public
Roblox reseller listings. Marketplace Sellers counts listed copies only. The seller
list is not a complete ownership list. Refresh retries the owner endpoint.
No browser records, stored sign-ins, or browser cookies are read.

Version 8 - Discord
Open the Discord desktop client. Under Discord enable active tab sharing and optionally Value and RAP.
Enter a public username or numeric user ID directly on Discord and click Load account each session. Planner and Webhooks are independent. Clear removes the Discord totals.
Missing prices suppress the totals. Tab changes can take several seconds. Sharing preferences are saved locally.
Webhooks runs independently. Enter a numeric Roblox user ID and a Discord text-channel webhook URL
in the Webhooks tab, choose alerts and start monitoring. Keep the URL private. Windows encrypts the saved webhook for your Windows user account.
The first successful scan sets the baseline. Every 3 minutes the app compares the current inventory and prices.
An item count drop must persist for two successful scans. A sale and a trade cannot be distinguished.
Changes between scans and exchanges for the same item with no net count change can be missed.
Stopping monitoring or exiting TradeLens clears the baseline and any unsent alerts.


Version 8.2 - Trade Assistant
My inventory starts with Planner items. Enter a public Roblox username or user ID and click Load inventory to load an independent list. Held and unmatched copies are excluded. Filter by name, acronym or ID. Click a row to add one available copy to You Give. Use Planner switches the source back.
Quick buttons adjust Robux in increments of 50, 100 or 500. Clear resets one amount. Balance replaces the selected side's amount to try to equalize estimated totals, using a 30% fee on incoming Robux. Check actual limits in Roblox.
Quality notes are estimates separate from the 2% Win/Fair/Loss rule. Incoming projected items, excessive Robux and losses above 2% count against a trade. A sharp demand drop or risky incoming trend requires a 5% buffer. Other upgrades allow a small premium for stronger demand. Downgrades generally require a 2% gain or stronger demand without a loss. Equal item counts are sidegrades.

Version 9 - Themes
Choose Entire app, Header or an individual tab under Apply to.
Select one of ten presets or choose a swatch. You can also type #RRGGBB and press Enter.
Each area remembers its last custom colors. Choose My custom theme to restore them.
Entire app applies changes to every area. Graph settings affect Planner.
Undo switches back to the previous palette. Reset to Graphite affects the selected area.
Press Ctrl+Shift+R anywhere in the main window to restore Graphite across the app.
Colors save automatically under LocalAppData/TradeLens/themes-v1.txt.

Version 9.1 hides the Discord application ID. Click Test webhook to send one sample message without a Roblox ID or monitoring. Check Monitor status for the result.

Version 9.2 adds a community invite on the Discord tab. Green cards show increases, red cards show decreases and blue cards indicate a confirmed copy count drop. Public data cannot identify why a copy left. RAP sale estimates assume one sale between scans and may be inaccurate. Item pictures depend on Roblox availability.

Version 9.3 - Saved inputs
TradeLens saves edits automatically every 1.5 seconds and on normal close. The new settings file at %LOCALAPPDATA%\TradeLens\inputs-v1.dat uses Windows current-user encryption. Clear an input to forget it. To remove all saved inputs together, exit TradeLens completely and delete that file. Themes, sharing preferences, planner inventory, cached prices and history are stored separately.
Enter the webhook once after upgrading. Stop monitoring to edit or clear it. Monitoring starts only when you click Start monitoring. Reload accounts to refresh saved inventory snapshots or show current Discord totals. Trade drafts and checked items restore when prices load.

Version 9.4 - Background monitoring
Click Start monitoring in Webhooks. Closing the window with X or Alt+F4 keeps the same 3-minute checks running in the Windows system tray. The inventory baseline and queued alerts stay in memory. Rich Presence pauses while hidden.
Double-click the tray icon or launch TradeLens again to reopen the window. Right-click the icon for Stop monitoring or Exit TradeLens. With monitoring off, closing the window exits normally.
The computer must stay awake, online and signed in. Monitoring does not start automatically after a restart or sign-out.

Credits
Creator - u1u @systxm on discord
Item data provided by the Rolimon's API

Version 10.0
Market shows gainers, losers, projected and hyped items, scores, watchlist and Planner holdings. Select RAP or Value for the change column. View item opens Item Search, which now includes Import JSON. The price simulator and goal compare against your Planner inventory. The portfolio change reprices the same holdings at prior prices and does not measure realized profit.
Market history starts with a locally observed catalog. The app keeps up to 48 snapshots including the latest two and older hourly samples. When a monitor has refreshed prices in the background, use Refresh to load those prices into the main catalog. An imported catalog does not enter price history.
Watch an item, then opt into Include watchlist price changes under Webhooks. Monitoring still requires a public account and a webhook. The first successful check sets a baseline. No extra API keys are needed.
Trade Assistant lets you enter a target gain percentage and compare up to 200 offers. Save offer creates a local record. Compare opens the journal. Load into Assistant replaces the current draft. Completed status is manual.
Themes exports and imports all current tab colors in .tltheme files. Your webhook and other settings are never included.

Version 11.0
Tools includes eight views. The upper-right field selects the limited. Select a suggestion or press Enter. The catalog status is in the Tools sidebar.
Trade finder reads recent public ads on request. Ads may have expired. Matching checks requested item quantities against the Planner list. It does not verify Robux balances, ownership, holds, tags, or trade permissions. Median premiums use explicit single-item asks. A review replaces the current Assistant draft.
Deals & sales checks one selected item or the first five items on the watchlist. The best returned resale listing is compared to assigned Value or RAP. Projected items are excluded from qualifying deals. Sales activity uses reported sales over seven calendar days. These are on-demand checks, not automatic purchases.
Compare items shows up to eight limiteds. The median-change scenario requires four local readings and is not a calibrated forecast. Heatmap uses the most recent saved change. In Market, drag the divider to resize, or double-click it to reset.
Portfolio compares saved profile snapshots and shows simple concentration and trend suggestions. The goal calculation assumes repeated percentage gains. It cannot guarantee a trade route. Practice trades use a separate inventory and never affect Roblox.
Optional daily reports and milestone alerts require a complete inventory price match. Thresholds monitor either direction for any catalog item. The first reading sets a baseline. Reports and exits can be routed to separate webhook URLs. Keep all URLs private. Alerts require starting the monitor and an awake, online computer.
Switch accounts from Tools. Windows sign-in launch, automatic monitoring at sign-in and GitHub update checks are disabled by default. The launch option registers the current EXE path for your own Windows account. Turn it off before moving the EXE. Update checks open GitHub with your approval and installation is manual. Local backgrounds should stay in their original folder.

Version 11.0.1
TradeLens now requests the v2 catalog first. Refresh after 90 seconds if the app reports legacy prices. Search by asset ID, acronym or words in any order. Item Search can display entries without a usable price. These stay out of trade calculations until a price is available.

Version 11.0.2
TradeLens checks Rolimon’s v2 item feed against its public catalog and recognizes both bundle and asset IDs where available. The December 14, 2026 audit found 2,592 entries, including 160 bundles. Of these, 2,564 had a positive Value or RAP. The other 28 remain searchable. No prices are embedded in the offline index. Coverage refers to Rolimon’s catalog, not every Roblox UGC collectible.
Bundle-only entries do not use asset-only owner or resale lookups. Public Roblox inventory coverage depends on the inventory endpoint.
To repeat the audit in Source, save the v2 itemdetails JSON, original itemapi/itemdetails JSON, and www.rolimons.com/catalog HTML. Run .\audit.ps1 v2.json legacy.json catalog.html results.csv to generate a CSV and matching JSON snapshot. Use new output filenames.
