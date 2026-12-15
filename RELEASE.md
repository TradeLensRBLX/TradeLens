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
