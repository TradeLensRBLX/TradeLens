> [!IMPORTANT]
> **[Download TradeLens](https://github.com/TradeLensRBLX/TradeLens/releases/latest)** under **Assets**. Windows users can open the unsigned EXE or extract the Windows ZIP. Experimental [macOS and Linux packages](Ports/README.md) require Wine or Mono respectively.

> [!CAUTION]
> TradeLens never needs your Roblox password or browser cookies. Keep your Discord webhook URL private. Anyone with that URL can post to your channel.

> [!NOTE]
> **Background alerts** Start monitoring in **Webhooks**, then close the window. TradeLens keeps checking every three minutes from the Windows system tray while your PC is awake and online.

<h1 align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="./assets/tradelens-dark.svg">
    <img alt="TradeLens" src="./assets/tradelens-light.svg" width="410">
  </picture>
</h1>

<p align="center">
  <a href="https://github.com/TradeLensRBLX/TradeLens/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/TradeLensRBLX/TradeLens?label=release&amp;color=8957e5"></a>
  <a href="https://github.com/TradeLensRBLX/TradeLens/releases"><img alt="Total release downloads" src="https://img.shields.io/github/downloads/TradeLensRBLX/TradeLens/total?color=2ea043"></a>
  <img alt="Windows 10 and 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078d4">
  <img alt=".NET Framework 4.8" src="https://img.shields.io/badge/.NET%20Framework-4.8-7755cc">
  <a href="https://discord.gg/D6SyGsvt9U"><img alt="Join our Discord" src="https://img.shields.io/badge/Discord-Join%20us-5865f2?logo=discord&amp;logoColor=white"></a>
</p>

<p align="center">
  Plan Roblox limited trades, compare offers, and track your inventory on Windows.
</p>

<p align="center">
  <a href="./PRIVACY.md"><strong>Privacy Policy</strong></a>
  &nbsp; · &nbsp;
  <a href="./TERMS.md"><strong>Terms of Service</strong></a>
</p>

<p align="center">
  <strong><a href="https://github.com/TradeLensRBLX/TradeLens/releases/latest">Download TradeLens</a></strong>
  &nbsp; · &nbsp; <a href="#your-first-trade">Getting started</a>
  &nbsp; · &nbsp; <a href="https://discord.gg/D6SyGsvt9U">Join our community server!</a>
</p>

---

## v15.3.1 - Trade Bot search fixes

- In Planner > Trade Bot, choose Find owners. Enter a target asset ID for a specific item or use your existing rules. For Planner selections, Use offer sets the target to the estimate for your selected items. Each pass checks up to four targets, trying up to eight owners per target until four usable inventories are found. Preview results appear during the scan. If no matches qualify, check the message in the results area. It verifies that each proposed bundle comes from one inventory. Roblox may withhold owners, in which case the bot tries public sellers. A listing does not indicate agreement to trade.
- Auto-send is optional on Windows. It sends one proposal, then stops. Confirmed submissions can trigger a receipt. Use Roblox Outbound to check pending offers before restarting.
- When assigned values yield no matches, Planner shows labeled RAP alternatives within the same limits. Trade Finder remains available separately for ads.

## v15.2.1 - Original interface restored

- Home and navigation use the original layout again. The layout switch has been removed.
- Open Planner > Trade Bot for item rules and Discord receipts. The loading improvements remain in place.
- Open Tools > Deals & sales > Rolimon's Deals to see the live page. It loads only when opened. Use Tools > Profit calendar for your recorded changes.

## v15.2.0 - Trade Bot item rules

1. Load your account in Planner. Open Trade Bot > Select items / rules. Check available copies, pick a direction and set the minimum estimated gain. Use Add rule for each alternative and Save rules to keep them for this account.
2. A downgrade exchanges 1-3 copies for more items. An upgrade exchanges 2-4 copies for fewer items. An optional incoming item filter applies to that rule only. You can reuse one group member in a separate downgrade with a higher threshold. Use Load rule, edit and Replace selected to change a rule.
3. Use saved rules checks enabled rules together. Turn it off to use the original Planner selection and target range. Find owners previews proposals from public inventories. Estimated values use RAP when Value is missing. The matching trade must meet the minimum gain at current prices. A match is not a guarantee of acceptance.
4. Windows auto-send is opt-in. The highest percentage gain wins, with newer ads breaking ties. The first submission ends the session for every rule, including overlapping groups. Check Outbound before starting another session. Held, hidden, manually added and protected copies are ineligible. If a limited has multiple available copies, select all copies for auto-send to avoid sending the wrong serial.
5. On Windows, choose Trade Bot > Webhook, save an optional separate Discord URL, and enable Send Discord receipt. Blank uses the Webhooks tab URL. Only confirmed sends generate receipts. Clear and save to remove the override. Other alerts keep their existing destinations.
6. The sidebar uses the original icon and wordmark at native size. The app shows cached prices during startup refresh, loads older chart history in the background.

## v15.1.1 - Roblox sessions and Rolimon's Deals

- Windows Trade Bot > Roblox sign-in offers private login or a saved Roblox session. Sign in on the Roblox page once for the saved option. Roblox controls expiration. Keep the sign-in window open or minimized while using the bot. Closing the window stops scanning.
- Use saved login only on a trusted Windows account. To remove the saved sign-in from this PC, close the login window, then choose Roblox sign-in > Clear saved Roblox session. This clears the local TradeLens profile only. Auto-send stays off until enabled. Never paste a session cookie into chat or a third-party app.

## v15.1.0 - Overview and trading tools

- Scan a watchlist or check individual items under Tools > Deals & sales. Verify the listing before acting. A scan never buys or sends anything.
- Tools > Profit calendar tracks estimated changes to retained copies between recorded snapshots. Missing days roll forward to the next observation. Click a recorded day for historical holdings. These figures exclude realized proceeds.
- Tools > Cost & risk saves a per-item average cost for each Planner account. Manually adjust your basis when holdings change. Risk combines position size, projection or hype, weak or unknown demand, and trend.
- Market radar filters estimates, values and RAP, flags unusual spreads or spikes and shows market breadth. Price history uses locally recorded RAP samples and demand. Daily candles represent observed snapshots. Dream items tracks multiple goals with one primary route.
- Trade Assistant adds return grades. S+ starts at 10%, S at 7%, A at 3%, B at -2%, C at -5%, D at -10%, and F below that. Incoming projection costs 20 points or hype costs 5. These are heuristics.
- Reports > Trade ad exports your current Assistant draft to a 1600 x 900 PNG. Names are hidden by default. New limited alerts appear in the local inbox on catalog refresh after a baseline exists.

## v15.0.0 - Trade Bot and Planner thumbnails

1. In Planner, load your Roblox account. Check one to four available items and open Trade Bot. Each suggested upgrade or downgrade now has a thumbnail.
2. Set the total value you want to receive and a tolerance from 0 to 25%. You can require a specific item by ID or filter by name. Find owners checks public Roblox inventories. The bot uses assigned Value, falling back to RAP. It excludes Robux, projected and hyped items, and estimates below your outgoing total. A match is not a guarantee of profit.
3. Windows only, optional. Use Roblox sign-in in the bot and sign in to the same account on Roblox. Leave the selected WebView2 session open. Do not paste cookies into TradeLens or share them. Standard Accounts sign-in is separate.
4. To get Discord receipts, enter the webhook in Webhooks and select Send receipt in Trade Bot. A confirmed trade ID triggers one receipt with the items and estimated values. Receipts work independently of inventory monitoring.
5. Enabling auto-send and pressing Start authorizes one real offer without another prompt. It checks immediately, then every three minutes for up to 30 minutes. Only verified tradable asset instances are eligible. The bot checks up to 250 inventory entries per side. Choose all available copies of a duplicate item or stay in preview. Auto-send resets after a run. Stop cancels future scans, not an offer already being submitted.

Roblox can block sign-in, require verification or reject offers. Check Outbound on Roblox before restarting after an uncertain result. TradeLens does not automatically accept trades. Use preview mode if you are unsure.

## v14.0.2 - Discord community

Click the Discord online count on Home to open Discord’s official dark server widget. Windows uses Microsoft Edge WebView2. Use Open in browser if WebView2 is unavailable or you are on macOS or Linux. The Home count refreshes about once a minute and works independently of Rich Presence.

## v14.0.0 - Market redesign

Market now shows the combined percentage change of matched prices, counts of rising and falling items, and new limiteds from the last seven days. Switch between RAP and Value. The comparison uses the saved snapshot nearest 24 hours ago. Check the footer for the actual dates. The chart uses up to 150 local snapshots and starts with your available history.

Select an item, click Compare and choose another item from the list. What if (%) shows how a price change affects your inventory and includes your goal. Top listings shows the cheapest public user offers from the first page Roblox returns for an asset. View opens the seller profile. For bundles use the Roblox button.

## v13.0.2 - New limiteds on Home

- Browse up to 30 recent limiteds, three at a time, above **Top movers**.
- See each item's thumbnail, date, Value and RAP. Click a row to open it in **Item Search**.
- Items are sorted by when they became limited. Older Roblox items that just went limited can appear first.

Use **Refresh** to update the list with catalog prices. Items without a known limited date are skipped. If you just upgraded and see an older cached catalog, wait 90 seconds and refresh again.

## v13.0.1 - Item links

In Market or Item Search, select a limited and click Rolimon's or Roblox next to its name to open the listing in your default browser.

## v13.0.0 - Optional Roblox accounts

**Without connecting** open Planner, type a username or numeric Roblox ID, and click **Load inventory**. Public lookup uses the public collectibles list and never starts sign-in. You can still add items manually in Market and Item Search.

**With Roblox** open Home > Accounts > Connect with Roblox. Approve access on Roblox in your default browser, then return to TradeLens. Leave inventory access unchecked if you only want profile sign-in and public inventory lookup. Choose a saved connection and click **Use account** to switch. Disconnect removes local sign-in credentials, clears that account's extra webhook and attempts to revoke authorization. Saved inventory history and journal entries remain on the device.

### Account center

- **Trade Viewer** searches saved offers for the selected player and legacy entries. Scan a screenshot, review both sides, then click **Save offer** in Trade Assistant. Ctrl-click rows to compare. Select a status to mark a completion, decline or reusable template. Counter opens Trade Builder. Risk is an estimate based on the receiving items' scores, projection and hype flags. The Roblox inbox shortcut opens your browser. Trade Viewer cannot read your private inbox, confirm a sale or submit trades.
- **Portfolio** compares recorded inventory snapshots and separates price changes on retained copies from changes in copy counts. Goal and health indicators are estimates. Completed-trade results use saved estimates and the time each offer was saved. These figures are not realized cash profits. History starts at the first complete sync and keeps up to 160 snapshots, fewer for large inventories.
- **Activity** shows observed arrivals, removals and hold changes. Where release dates are unavailable, the app waits for a confirmed inventory change. Unverified copies are excluded from automatic offers. Ownership badges and account history exclude manual additions.
- **Trade ideas** uses your available Planner items and a trading style to suggest upgrade and downgrade targets. Dream-item steps are illustrative value milestones. Review the draft before using it.
- **Alert settings** applies to the current account during foreground sync. Account alerts appear in Insights. A separate, optional Discord webhook can receive these alerts. Alerts and summaries require a successful sync with matched prices. The existing background Webhooks monitor remains independent.
- **Use for Discord** links the active Roblox account to Rich Presence. Enable sharing on the Discord page. Avatar display depends on Discord support. Ctrl+Shift+P covers the main window and pauses presence. This local cover does not prevent other applications, system notifications or screen capture from exposing information.

### Sign-in configuration for the app owner

The desktop client uses authorization code with PKCE (S256). Configure Roblox OAuth client `8578836617597781331` with the exact redirect `http://localhost:43819/oauth/callback` and permissions `openid`, `profile` and `user.inventory-item:read`. Enable public-client sign-in where applicable. The callback listens only on IPv4 loopback for up to three minutes. No client secret belongs in a desktop build. If the browser is on another machine or port 43819 is in use, sign-in cannot complete. The user must have access to the registered app.

Windows encrypts saved refresh credentials with the current Windows user's data protection key. Short-lived access tokens stay in memory. The compatibility builds keep OAuth sessions and webhook URLs in memory only. Inventory snapshots, reports and other local history may contain personal data. Keep the app data folder private. Signing in does not guarantee access to all limiteds. Public collectibles provide hold information when available. If only Open Cloud inventory is accessible, TradeLens uses matched assets without assuming they are tradable.

[Roblox OAuth](https://create.roblox.com/docs/cloud/auth/oauth2-overview) · [Inventory API](https://create.roblox.com/docs/cloud/guides/inventory) · [Trading API](https://create.roblox.com/docs/cloud/reference/features/trades)

## v12.1.5 - Window redraw fix

The app redraws visible controls after you switch back to TradeLens, restore a minimized window or reopen it from the tray. The redraw preserves your current tab, wallpaper and selections.

## v12.1.4 - Plan with held items

Check an [On hold] item in Planner to preview an upgrade or downgrade, alone or alongside available items. Held copies stay out of automatic offers and cannot be imported into Trade Assistant with Use checked items. When the hold expires, refresh to update the selection.

## v12.1.3 - On-hold inventory totals

Held copies count toward inventory Value, RAP and estimated totals. Insights > Accounts lists holds separately and excludes manual additions. Held copies are visible in Trade Assistant but cannot be picked from inventory for outgoing offers. Refresh older accounts to retrieve missing hold data.

## v12.1.2 - Planner inventory sync

Load a public account in Planner to enable inventory checks. Refresh checks immediately. TradeLens also checks every minute while visible and on return if the last check was at least 15 seconds ago. On hold copies appear separately and are excluded from offers. Market and Item Search additions are marked Manual and saved per account. Planner estimates include manual copies. Each newly received matching copy replaces one manual copy, including copies on hold. Remove row hides a live copy until you reload that account or removes a manual copy. Clear inventory disconnects the account and clears this list.

## v12.1.1 - Window scaling and webhook restart

Trade cards resize with the window and the item picker stays inside its card. On Windows, start monitoring once after updating. TradeLens remembers whether you left monitoring on or stopped it. Each restart takes a fresh inventory snapshot. Changes while the app was fully closed are not replayed.

## v12.1.0 — Screenshot scanner

In **Trade Assistant**, select **Scan screenshot**, paste an image with Ctrl+V or drop an image. Windows OCR reads visible item names and labeled Robux locally. Use a clear crop of the two trade panels. Pick a slot and drag over one picture to search loaded thumbnails. Check the suggestions, edit any errors and choose **Analyze trade** to replace the draft. USD resets to zero. [Compatibility build details](Ports/README.md).

## v12.0.1

[Release notes](CHANGELOG.md) · [Mac and Linux setup](Ports/README.md)


- Market opens All items and clears the previous search, even after using Watchlist. Saved stars are preserved.

## TradeLens v12.0

![TradeLens dashboard with test data](assets/dashboard.png)

## New dashboard

- Home shows Planner totals, account history, top movers, a milestone and a trade to review. Select the RAP or Value heading to change the movers metric. The chart uses account history, while totals reflect the current Planner including manual edits and excluding holds.
- Use the sidebar in wide windows or the top tabs in compact windows. Press Ctrl + K to search. Open Insights for the analysis tools.

## Trading tools

- Trade Builder generates offers using up to four outgoing copies. Analyze a public partner, lock outgoing items, block targets or generate counteroffers. Large inventories are sampled. Partner scans check up to 35 targets and 20 candidate copies per target.
- Inventory optimizer recommends a group of four similar items or a downgrade candidate. Select a row to apply it to Planner.
- Dream item tracks a goal against your Planner and opens the target in Builder.
- Trade simulator supports consecutive item-only swaps and 20 undo steps. Copy Planner first, build each draft in Assistant, then apply it in Simulator.
- Overpay calculator estimates a target from the item counts, demand, trend, hype and available prices. Adjust the percentage to try a different target.
- Trade autopsy compares completed journal entries at saved and current prices. Mark completion manually through Trade Assistant and Compare.

## Market and accounts

- TradeLens Score weights demand at 25%, RAP stability at 20%, trend at 20%, seven-day sales at 15%, RAP versus Value at 10% and projection risk at 10%. Only available factors contribute. Three snapshots unlock stability. Check an item under Deals & sales to add volume during this session. Projected items cap at 25 and sparse data caps at 50 when less than 25% of weights are available. Scores and premiums are estimates.
- Daily briefing shows inventory risks and market movement relative to the last reading before today, falling back to the preceding snapshot. Heatmap shows the 30 largest recorded moves. Refresh at least 90 seconds apart to collect snapshots.
- Accounts stores up to 25 public inventory snapshots for switching and combined totals. Counts can overlap after transfers. Refresh each account for a current inventory. Discord and webhook accounts remain separate.
- Notifications stores up to 100 local events. Refresh checks assigned value changes and RAP moves of at least 2% for up to 500 watched and owned IDs. Running monitor events also appear here.
- Reports exports inventory showcases and Trader Wrapped cards, with a trading coach based on completed journal entries across accounts. Identity is hidden by default.

## Upgrading

Exit the previous version through its system tray menu first. The unsigned Windows app uses .NET Framework 4.8 and the existing local TradeLens settings. Reconfigure any optional Windows sign-in launch path after moving the executable. Only Trade Bot can send offers when explicitly enabled on Windows.

## Your first trade

1. Open **Planner** for public username or ID lookup. Optional sign-in is under **Accounts**.
2. Click **Load inventory**. Leave the boxes unchecked for an automatic suggestion, or check up to four items to build your own offer.
3. Choose a **Trade type**. For example, check two items and select **Downgrade to 3** to compare three-item bundles.
4. Open **Trade Assistant** and click **Use checked items**. Add the items you would receive and any Robux, then read the verdict and notes.

TradeLens uses Rolimon’s assigned Value when available and Recent Average Price (RAP) otherwise. Suggestions are estimates. You decide whether to send an offer on Roblox.

## Explore the app

| Tab | What you can do |
| --- | --- |
| **Planner** | Track Value, RAP, and collectible count over time. Find upgrades and downgrades within your chosen range. |
| **Item Search** | Look up a limited by name, acronym, or asset ID. Browse public owners or available seller listings and open Roblox trade links. |
| **Tools** | Match trade ads, check listings, compare items, practice swaps, and manage account and alert preferences. |
| **Market** | Find gainers and losers, watch items, track a dream item, and simulate price changes across your inventory. |
| **Trade Assistant** | Compare offers, set a target gain, and reprice saved trades using current catalog prices. |
| **Discord** | Show your active tab through Rich Presence. Optionally share Value and RAP for a separate Roblox account. |
| **Webhooks** | Get alerts in Discord when prices change or a copy leaves your inventory. |
| **Themes** | Pick from ten presets or customize colors for each tab. Share palettes using theme files. |

## v11.0.2 catalog audit

TradeLens checks Rolimon’s v2 item feed against its public catalog and recognizes both bundle and asset IDs where available. The December 14, 2026 audit found 2,592 entries, including 160 bundles. Of these, 2,564 had a positive Value or RAP. The other 28 remain searchable. No prices are embedded in the offline index. Coverage refers to Rolimon’s catalog, not every Roblox UGC collectible.

[Public catalog](https://www.rolimons.com/catalog) · [Item table](https://www.rolimons.com/itemtable)

## v11.0.1 catalog fix

TradeLens now requests the v2 catalog first. Refresh after 90 seconds if the app reports legacy prices. Search by asset ID, acronym or words in any order. Item Search can display entries without a usable price. These stay out of trade calculations until a price is available.

## What's new in v11.0

Choose **Tools** and use the search box at the top right to select an item.

| Tool | How to use it |
| --- | --- |
| Trade finder | Load recent Rolimon's ads and filter by matching requests or selected item. Review an offer in Trade Assistant. Verify ownership and terms yourself. |
| Deals & sales | Check the lowest returned Roblox listing and seven days of reported sales for one limited or up to five watched items. The check runs on demand. |
| Compare items | Compare up to eight items and see how repeating the median local RAP change would affect each price. |
| Heatmap | Open any of the 30 largest observed RAP or Value moves in Market. Drag the divider in Market to adjust the chart. |
| Portfolio | Review concentration, profile changes, and a hypothetical path toward your goal. |
| Trade simulator | Copy Planner or add items manually. Simulate an item-only Assistant trade without changing your Planner or Roblox account. |
| Alert settings | Add target crossings, milestones, daily summaries, Windows notifications, separate webhook destinations, and card colors. |
| Accounts & app | Switch saved accounts, choose a background, set optional Windows sign-in behavior, or check for releases. |

Trade ads show requests, not completed sales. Pricing and activity depend on public feeds. A blank or unavailable result may indicate privacy restrictions, rate limiting, or a changed endpoint. The app never buys items.

## Market and trade history

Select **Watch** in Market or Item Search. Open **Webhooks** and enable **Include watchlist price changes** before starting your monitor to receive alerts for watched items.

Market compares the two most recent local catalog snapshots. To start a chart, refresh the catalog again after 90 seconds. Background monitoring also records snapshots. Refresh the open catalog to see newer readings. Imported prices stay separate. The TradeLens score is a local heuristic based on demand, trend, available pricing, and risk flags. Open **Score guide** for the breakdown.

In Trade Assistant, choose a target gain percentage to see how much more you need. Click **Save offer**, then **Compare** to see original and current differences. Mark completed trades manually. The Assistant does not submit offers.

## Discord alerts

Stop monitoring before editing additional destinations. Inventory exits and reports can use separate URLs. Blank fields use the primary URL. The test button sends only to the primary URL. A target triggers when a new reading crosses it. Optional daily reports run on the first complete scan at or after the local hour.

Enter a numeric Roblox user ID and a Discord webhook URL in **Webhooks**. Click **Test webhook** to check delivery, then **Start monitoring**. The first scan records your starting inventory.

| Color | What changed |
| --- | --- |
| 🟢 Green | Value or RAP increased. |
| 🔴 Red | Value or RAP decreased. |
| 🔵 Blue | Two consecutive scans found fewer copies. A sale or trade is possible, but public data cannot confirm which. |

Double-click the tray icon to reopen TradeLens. Right-click it to stop monitoring or exit. After signing out or restarting Windows, open TradeLens and start monitoring again.

<details>
<summary><strong>Saved settings and privacy</strong></summary>

TradeLens saves preferences under <code>%LOCALAPPDATA%\TradeLens</code>. Windows encrypts saved inputs, including your webhook URL, for your Windows account. To forget a webhook, stop monitoring and clear the URL field. Keep this folder out of public uploads.

</details>

<details>
<summary><strong>Build and test on Windows</strong></summary>

TradeLens uses Windows Forms and .NET Framework 4.8. From the repository root, run these commands in Windows PowerShell.

~~~powershell
Set-Location Source
.\build.ps1
.\check.ps1
~~~

The build creates <code>Source\TradeLens.exe</code>. The executable is unsigned.

</details>

---

<p align="center">Creator - <strong>u1u</strong> · @systxm on Discord<br>
Item data provided by the <a href="https://api.rolimons.com/items/v2/itemdetails">Rolimon's API</a></p>
