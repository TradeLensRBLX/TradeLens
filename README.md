> [!IMPORTANT]
> **Looking for the Windows app?** Open the [latest TradeLens release](https://github.com/systxm32/TradeLens/releases/latest) and download the **.exe** under **Assets**. The source code ZIP is for developers.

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
  <a href="https://github.com/systxm32/TradeLens/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/systxm32/TradeLens?label=release&amp;color=8957e5"></a>
  <a href="https://github.com/systxm32/TradeLens/releases"><img alt="Total release downloads" src="https://img.shields.io/github/downloads/systxm32/TradeLens/total?color=2ea043"></a>
  <img alt="Windows 10 and 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078d4">
  <img alt=".NET Framework 4.8" src="https://img.shields.io/badge/.NET%20Framework-4.8-7755cc">
  <a href="https://discord.gg/D6SyGsvt9U"><img alt="Join our Discord" src="https://img.shields.io/badge/Discord-Join%20us-5865f2?logo=discord&amp;logoColor=white"></a>
</p>

<p align="center">
  Plan Roblox limited trades, compare offers, and track your inventory on Windows.
</p>

<p align="center">
  <strong><a href="https://github.com/systxm32/TradeLens/releases/latest">Download TradeLens</a></strong>
  &nbsp; · &nbsp; <a href="#your-first-trade">Getting started</a>
  &nbsp; · &nbsp; <a href="https://discord.gg/D6SyGsvt9U">Join our community server!</a>
</p>

---

## Your first trade

1. Open **TradeLens** and enter your Roblox username in **Planner**. Your inventory must be public.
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
| Practice trades | Copy Planner or add items manually. Simulate an item-only Assistant trade without changing your Planner or Roblox account. |
| Alert settings | Add target crossings, milestones, daily summaries, Windows notifications, separate webhook destinations, and card colors. |
| Accounts & app | Switch saved accounts, choose a background, set optional Windows sign-in behavior, or check for releases. |

Trade ads show requests, not completed sales. Pricing and activity depend on public feeds. A blank or unavailable result may indicate privacy restrictions, rate limiting, or a changed endpoint. The app never buys items or sends trades.

## Market and trade history

Select **Watch** in Market or Item Search. Open **Webhooks** and enable **Include watchlist price changes** before starting your monitor to receive alerts for watched items.

Market compares the two most recent local catalog snapshots. To start a chart, refresh the catalog again after 90 seconds. Background monitoring also records snapshots. Refresh the open catalog to see newer readings. Imported prices stay separate. The TradeLens score is a local heuristic based on demand, trend, available pricing, and risk flags. Open **Score guide** for the formula.

In Trade Assistant, choose a target gain percentage to see how much more you need. Click **Save offer**, then **Compare** to see original and current differences. Mark completed trades manually. TradeLens never submits offers.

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
