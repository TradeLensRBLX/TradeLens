# TradeLens v12.1.4 - Inventory sync and held items

## Plan ahead with held items

- Check held copies in Planner to preview upgrades and downgrades. You can mix held and available items. Previews show a warning until the hold expires.
- Held copies count toward Value, RAP and inventory totals. Insights > Accounts now shows how many copies are on hold. Automatic offers still use available items only.

## Inventory updates

- Planner checks the linked public inventory every minute while visible, when you return after at least 15 seconds since the last check, and when you click Refresh.
- Add items directly from Market. Manual additions persist per account, and each newly received matching copy replaces one manual addition.

## Desktop fixes

- Trade Assistant uses the available window width and keeps item search inside the selected card. Several other pages now resize with the window.
- Windows remembers whether webhook monitoring was running. Stop monitoring to keep it off on normal launch.

## Updating

Exit the old version from the Windows system tray before opening **TradeLens-v12.1.4.exe**. Click **Refresh** to update your inventory. If upgrading from v12.1.0, start webhook monitoring once to enable automatic restoration. Each restart establishes a fresh baseline.

The builds are unsigned. [macOS and Linux packages](https://github.com/TradeLensRBLX/TradeLens/blob/v12.1.4/Ports/README.md) are experimental and were tested on Windows only. TradeLens never submits trades.

# TradeLens v12.1.0 — Trade Scanner

Open **Trade Assistant → Scan screenshot**. Paste with Ctrl+V, drop an image, or open a file. Review both sides and the Robux amounts, then select **Analyze trade** to replace your draft. Cancel leaves your draft unchanged.

- Read visible item names and labeled Robux from side-by-side or stacked trades.
- Correct suggestions, swap sides, and match cropped item pictures against loaded thumbnails.
- Process screenshots locally. No screenshot is uploaded. Analyzing a trade resets USD fields and saves the new draft using your usual settings.

## Choose your download

- **Windows** — Open the EXE or extract the Windows ZIP. Exit any previous instance from the system tray first. Automatic recognition uses Windows OCR with an installed language. Use PNG or JPEG if WebP is unavailable.
- **Linux beta** — Use the Debian package or portable archive with Mono. Install Tesseract with English data for automatic text recognition.
- **macOS beta** — Requires Wine and Wine Mono. Supports manual review and thumbnail matching only.

These builds are unsigned. The compatibility builds were tested on Windows only. [Mac and Linux setup](https://github.com/TradeLensRBLX/TradeLens/blob/v12.1.0/Ports/README.md). Confirm every item and amount before relying on a verdict. TradeLens never submits trades.

## v12.0.1

- Market opens All items and clears the previous search, even after using Watchlist. Saved stars are preserved.

# TradeLens v12.0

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

Exit the previous version through its system tray menu first. The unsigned Windows app uses .NET Framework 4.8 and the existing local TradeLens settings. Reconfigure any optional Windows sign-in launch path after moving the executable. TradeLens never sends trades.
