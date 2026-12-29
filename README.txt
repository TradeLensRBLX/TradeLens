TradeLens 15.3.1 - Windows
Exit the older version from the system tray first. Open TradeLens-v15.3.1.exe.

v15.3.1 - Trade Bot search fixes

- In Planner > Trade Bot, choose Find owners. Enter a target asset ID for a specific item or use your existing rules. For Planner selections, Use offer sets the target to the estimate for your selected items. Each pass checks up to four targets, trying up to eight owners per target until four usable inventories are found. Preview results appear during the scan. If no matches qualify, check the message in the results area. It verifies that each proposed bundle comes from one inventory. Roblox may withhold owners, in which case the bot tries public sellers. A listing does not indicate agreement to trade.
- Auto-send is optional on Windows. It sends one proposal, then stops. Confirmed submissions can trigger a receipt. Use Roblox Outbound to check pending offers before restarting.
- When assigned values yield no matches, Planner shows labeled RAP alternatives within the same limits. Trade Finder remains available separately for ads.

v15.2.1 - Original interface restored

- Home and navigation use the original layout again. The layout switch has been removed.
- Open Planner > Trade Bot for item rules and Discord receipts. The loading improvements remain in place.
- Open Tools > Deals & sales > Rolimon's Deals to see the live page. It loads only when opened. Use Tools > Profit calendar for your recorded changes.

v15.2.0 - Trade Bot item rules

1. Load your account in Planner. Open Trade Bot > Select items / rules. Check available copies, pick a direction and set the minimum estimated gain. Use Add rule for each alternative and Save rules to keep them for this account.
2. A downgrade exchanges 1-3 copies for more items. An upgrade exchanges 2-4 copies for fewer items. An optional incoming item filter applies to that rule only. You can reuse one group member in a separate downgrade with a higher threshold. Use Load rule, edit and Replace selected to change a rule.
3. Use saved rules checks enabled rules together. Turn it off to use the original Planner selection and target range. Find owners previews proposals from public inventories. Estimated values use RAP when Value is missing. The matching trade must meet the minimum gain at current prices. A match is not a guarantee of acceptance.
4. Windows auto-send is opt-in. The highest percentage gain wins, with newer ads breaking ties. The first submission ends the session for every rule, including overlapping groups. Check Outbound before starting another session. Held, hidden, manually added and protected copies are ineligible. If a limited has multiple available copies, select all copies for auto-send to avoid sending the wrong serial.
5. On Windows, choose Trade Bot > Webhook, save an optional separate Discord URL, and enable Send Discord receipt. Blank uses the Webhooks tab URL. Only confirmed sends generate receipts. Clear and save to remove the override. Other alerts keep their existing destinations.
6. The sidebar uses the original icon and wordmark at native size. The app shows cached prices during startup refresh, loads older chart history in the background.

v15.1.1 - Roblox sessions and Rolimon's Deals

- Windows Trade Bot > Roblox sign-in offers private login or a saved Roblox session. Sign in on the Roblox page once for the saved option. Roblox controls expiration. Keep the sign-in window open or minimized while using the bot. Closing the window stops scanning.
- Use saved login only on a trusted Windows account. To remove the saved sign-in from this PC, close the login window, then choose Roblox sign-in > Clear saved Roblox session. This clears the local TradeLens profile only. Auto-send stays off until enabled. Never paste a session cookie into chat or a third-party app.

v15.1.0 - Overview and trading tools

- Scan a watchlist or check individual items under Tools > Deals & sales. Verify the listing before acting. A scan never buys or sends anything.
- Tools > Profit calendar tracks estimated changes to retained copies between recorded snapshots. Missing days roll forward to the next observation. Click a recorded day for historical holdings. These figures exclude realized proceeds.
- Tools > Cost & risk saves a per-item average cost for each Planner account. Manually adjust your basis when holdings change. Risk combines position size, projection or hype, weak or unknown demand, and trend.
- Market radar filters estimates, values and RAP, flags unusual spreads or spikes and shows market breadth. Price history uses locally recorded RAP samples and demand. Daily candles represent observed snapshots. Dream items tracks multiple goals with one primary route.
- Trade Assistant adds return grades. S+ starts at 10%, S at 7%, A at 3%, B at -2%, C at -5%, D at -10%, and F below that. Incoming projection costs 20 points or hype costs 5. These are heuristics.
- Reports > Trade ad exports your current Assistant draft to a 1600 x 900 PNG. Names are hidden by default. New limited alerts appear in the local inbox on catalog refresh after a baseline exists.

Trade Bot and Planner thumbnails

1. In Planner, load your Roblox account. Check one to four available items and open Trade Bot. Each suggested upgrade or downgrade now has a thumbnail.
2. Set the total value you want to receive and a tolerance from 0 to 25%. You can require a specific item by ID or filter by name. Find owners checks public Roblox inventories. The bot uses assigned Value, falling back to RAP. It excludes Robux, projected and hyped items, and estimates below your outgoing total. A match is not a guarantee of profit.
3. Windows only, optional. Use Roblox sign-in in the bot and sign in to the same account on Roblox. Leave the selected WebView2 session open. Do not paste cookies into TradeLens or share them. Standard Accounts sign-in is separate.
4. To get Discord receipts, enter the webhook in Webhooks and select Send receipt in Trade Bot. A confirmed trade ID triggers one receipt with the items and estimated values. Receipts work independently of inventory monitoring.
5. Enabling auto-send and pressing Start authorizes one real offer without another prompt. It checks immediately, then every three minutes for up to 30 minutes. Only verified tradable asset instances are eligible. The bot checks up to 250 inventory entries per side. Choose all available copies of a duplicate item or stay in preview. Auto-send resets after a run. Stop cancels future scans, not an offer already being submitted.

Roblox can block sign-in, require verification or reject offers. Check Outbound on Roblox before restarting after an uncertain result. TradeLens does not automatically accept trades. Use preview mode if you are unsure.

Click the Discord online count on Home to open Discord’s official dark server widget. Windows uses Microsoft Edge WebView2. Use Open in browser if WebView2 is unavailable or you are on macOS or Linux. The Home count refreshes about once a minute and works independently of Rich Presence.

Market now shows the combined percentage change of matched prices, counts of rising and falling items, and new limiteds from the last seven days. Switch between RAP and Value. The comparison uses the saved snapshot nearest 24 hours ago. Check the footer for the actual dates. The chart uses up to 150 local snapshots and starts with your available history.

Select an item, click Compare and choose another item from the list. What if (%) shows how a price change affects your inventory and includes your goal. Top listings shows the cheapest public user offers from the first page Roblox returns for an asset. View opens the seller profile. For bundles use the Roblox button.

In Market or Item Search, select a limited and click Rolimon's or Roblox next to its name to open the listing in your default browser.

Optional Roblox accounts

Without connecting open Planner, type a username or numeric Roblox ID, and click Load inventory. Public lookup uses the public collectibles list and never starts sign-in. You can still add items manually in Market and Item Search.

With Roblox open Home > Accounts > Connect with Roblox. Approve access on Roblox in your default browser, then return to TradeLens. Leave inventory access unchecked if you only want profile sign-in and public inventory lookup. Choose a saved connection and click Use account to switch. Disconnect removes local sign-in credentials, clears that account's extra webhook and attempts to revoke authorization. Saved inventory history and journal entries remain on the device.

 Account center

- Trade Viewer searches saved offers for the selected player and legacy entries. Scan a screenshot, review both sides, then click Save offer in Trade Assistant. Ctrl-click rows to compare. Select a status to mark a completion, decline or reusable template. Counter opens Trade Builder. Risk is an estimate based on the receiving items' scores, projection and hype flags. The Roblox inbox shortcut opens your browser. Trade Viewer cannot read your private inbox, confirm a sale or submit trades.
- Portfolio compares recorded inventory snapshots and separates price changes on retained copies from changes in copy counts. Goal and health indicators are estimates. Completed-trade results use saved estimates and the time each offer was saved. These figures are not realized cash profits. History starts at the first complete sync and keeps up to 160 snapshots, fewer for large inventories.
- Activity shows observed arrivals, removals and hold changes. Where release dates are unavailable, the app waits for a confirmed inventory change. Unverified copies are excluded from automatic offers. Ownership badges and account history exclude manual additions.
- Trade ideas uses your available Planner items and a trading style to suggest upgrade and downgrade targets. Dream-item steps are illustrative value milestones. Review the draft before using it.
- Alert settings applies to the current account during foreground sync. Account alerts appear in Insights. A separate, optional Discord webhook can receive these alerts. Alerts and summaries require a successful sync with matched prices. The existing background Webhooks monitor remains independent.
- Use for Discord links the active Roblox account to Rich Presence. Enable sharing on the Discord page. Avatar display depends on Discord support. Ctrl+Shift+P covers the main window and pauses presence. This local cover does not prevent other applications, system notifications or screen capture from exposing information.

 Sign-in configuration for the app owner

The desktop client uses authorization code with PKCE (S256). Configure Roblox OAuth client 8578836617597781331 with the exact redirect http://localhost:43819/oauth/callback and permissions openid, profile and user.inventory-item:read. Enable public-client sign-in where applicable. The callback listens only on IPv4 loopback for up to three minutes. No client secret belongs in a desktop build. If the browser is on another machine or port 43819 is in use, sign-in cannot complete. The user must have access to the registered app.

Windows encrypts saved refresh credentials with the current Windows user's data protection key. Short-lived access tokens stay in memory. The compatibility builds keep OAuth sessions and webhook URLs in memory only. Inventory snapshots, reports and other local history may contain personal data. Keep the app data folder private. Signing in does not guarantee access to all limiteds. Public collectibles provide hold information when available. If only Open Cloud inventory is accessible, TradeLens uses matched assets without assuming they are tradable.

[Roblox OAuth](https://create.roblox.com/docs/cloud/auth/oauth2-overview) - [Inventory API](https://create.roblox.com/docs/cloud/guides/inventory) - [Trading API](https://create.roblox.com/docs/cloud/reference/features/trades)

The app redraws visible controls after you switch back to TradeLens, restore a minimized window or reopen it from the tray. The redraw preserves your current tab, wallpaper and selections.

Check an [On hold] item in Planner to preview an upgrade or downgrade, alone or alongside available items. Held copies stay out of automatic offers and cannot be imported into Trade Assistant with Use checked items. When the hold expires, refresh to update the selection.

Held copies count toward inventory Value, RAP and estimated totals. Insights > Accounts lists holds separately and excludes manual additions. Held copies are visible in Trade Assistant but cannot be picked from inventory for outgoing offers. Refresh older accounts to retrieve missing hold data.

Load a public account in Planner to enable inventory checks. Refresh checks immediately. TradeLens also checks every minute while visible and on return if the last check was at least 15 seconds ago. On hold copies appear separately and are excluded from offers. Market and Item Search additions are marked Manual and saved per account. Planner estimates include manual copies. Each newly received matching copy replaces one manual copy, including copies on hold. Remove row hides a live copy until you reload that account or removes a manual copy. Clear inventory disconnects the account and clears this list.

Trade cards resize with the window and the item picker stays inside its card. On Windows, start monitoring once after updating. TradeLens remembers whether you left monitoring on or stopped it. Each restart takes a fresh inventory snapshot. Changes while the app was fully closed are not replayed.

Refresh prices and open Trade Assistant. Click Scan screenshot at the top of You give.
Open an image, paste with Ctrl+V, or drag it onto Trade Assistant.
Crop out chat and unrelated items. Include the two sides and visible names.
If auto layout is incorrect, choose a layout before editing. The manual split is at the midpoint.
Check every item, duplicate and Robux amount. Only clearly labeled amounts can be detected reliably.
Click a slot and drag a tight box around a picture to compare it with already loaded thumbnails.
Edit a name or asset ID and select the correct suggestion. Delete text to remove extra items.
Analyze trade replaces your draft and clears USD. Cancel preserves the original draft.
Windows OCR runs locally with an installed OCR language. Some WebP files need a Windows codec.
No screenshot is uploaded. The resulting draft follows normal TradeLens local autosave.
This build is unsigned.

## v12.0.1

- Market opens All items and clears the previous search, even after using Watchlist. Saved stars are preserved.

 TradeLens v12.0

 New dashboard

- Home shows Planner totals, account history, top movers, a milestone and a trade to review. Select the RAP or Value heading to change the movers metric. The chart uses account history, while totals reflect the current Planner including manual edits and excluding holds.
- Use the sidebar in wide windows or the top tabs in compact windows. Press Ctrl + K to search. Open Insights for the analysis tools.

 Trading tools

- Trade Builder generates offers using up to four outgoing copies. Analyze a public partner, lock outgoing items, block targets or generate counteroffers. Large inventories are sampled. Partner scans check up to 35 targets and 20 candidate copies per target.
- Inventory optimizer recommends a group of four similar items or a downgrade candidate. Select a row to apply it to Planner.
- Dream item tracks a goal against your Planner and opens the target in Builder.
- Trade simulator supports consecutive item-only swaps and 20 undo steps. Copy Planner first, build each draft in Assistant, then apply it in Simulator.
- Overpay calculator estimates a target from the item counts, demand, trend, hype and available prices. Adjust the percentage to try a different target.
- Trade autopsy compares completed journal entries at saved and current prices. Mark completion manually through Trade Assistant and Compare.

 Market and accounts

- TradeLens Score weights demand at 25%, RAP stability at 20%, trend at 20%, seven-day sales at 15%, RAP versus Value at 10% and projection risk at 10%. Only available factors contribute. Three snapshots unlock stability. Check an item under Deals & sales to add volume during this session. Projected items cap at 25 and sparse data caps at 50 when less than 25% of weights are available. Scores and premiums are estimates.
- Daily briefing shows inventory risks and market movement relative to the last reading before today, falling back to the preceding snapshot. Heatmap shows the 30 largest recorded moves. Refresh at least 90 seconds apart to collect snapshots.
- Accounts stores up to 25 public inventory snapshots for switching and combined totals. Counts can overlap after transfers. Refresh each account for a current inventory. Discord and webhook accounts remain separate.
- Notifications stores up to 100 local events. Refresh checks assigned value changes and RAP moves of at least 2% for up to 500 watched and owned IDs. Running monitor events also appear here.
- Reports exports inventory showcases and Trader Wrapped cards, with a trading coach based on completed journal entries across accounts. Identity is hidden by default.

 Upgrading

Exit the previous version through its system tray menu first. The unsigned Windows app uses .NET Framework 4.8 and the existing local TradeLens settings. Reconfigure any optional Windows sign-in launch path after moving the executable. Only Trade Bot can send offers when explicitly enabled on Windows.

TradeLens for Windows 10/11
Open TradeLens.exe directly. This unsigned Windows Forms app uses .NET Framework 4.8.
Enter your Roblox username or ID and click Load inventory for public lookup.
Check the items you want to give. Under Trade type choose Upgrade to 1 or Downgrade to the desired count.
Two items can downgrade into three or four. Three can downgrade into four. Clear checks restores automatic mode.
The highlighted rows are totals for the items directly below them. Value and RAP are separate.
A dash means unavailable and * indicates a partial total. Est. substitutes RAP for missing Value.
These are possible trades, not live offers. Planner suggestions alone never send trades. No passwords are needed.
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
Local drafts do not verify ownership, eligibility or acceptance.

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
My inventory starts with Planner items. Enter a public Roblox username or user ID and click Load inventory to load an independent list. Held copies appear separately. Unmatched copies are excluded. Filter by name, acronym or ID. Click a row to add one available copy to You Give. Use Planner switches the source back.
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
