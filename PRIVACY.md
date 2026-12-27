# TradeLens Privacy Policy

**Last updated December 15, 2026** · [Terms of Service](TERMS.md) · [TradeLens home](README.md)

TradeLens is an independent desktop tool maintained by u1u (@systxm). This policy covers the official TradeLens desktop builds, including features available only in builds with optional Roblox sign-in.

**You can use TradeLens without connecting a Roblox account.** You can look up a public inventory by username or numeric ID, or build a list manually. TradeLens runs on your device. It does not send your portfolio or saved offers to a TradeLens account server, sell personal information or use advertising trackers.

## What the app uses

| When you use | Information and purpose |
| --- | --- |
| Public lookup and item search | TradeLens requests usernames, numeric IDs, avatars, public collectible inventories, hold indicators, item images, prices, owner listings and trade ads to display items, calculate totals and suggest trades. This can include information about other players you look up. |
| Owner search | Roblox receives public asset owner, seller and inventory lookups for candidate trades. Owner search does not require a trade ad. |
| Windows Trade Bot | Optional auto-send uses a separate Roblox browser profile. Private login discards the session when closed. Saved login lets WebView2 retain Roblox cookies and site data on this Windows account until cleared or expired. Close the login window and use Roblox sign-in > Clear saved Roblox session to erase this local profile data. Roblox receives account and tradable inventory requests and, on a match, the offer with account and collectible instance IDs. Roblox manages session cookies inside WebView2. TradeLens does not export them. Item groups and thresholds are saved locally per Roblox account. Windows protects the optional separate receipt webhook with the same user protection as saved inputs. If receipts are enabled, Discord receives the trade ID, recipient ID, item names and estimated amounts. |
| Optional Roblox sign-in | Roblox handles sign-in in your browser. TradeLens uses your Roblox ID, username, display name and avatar to identify your account. If you grant inventory access, the app reads inventory data to match limited items and track changes. It requests no permission to submit trades. |
| Planner, Trade Viewer and reports | The app uses item selections, offer amounts, watchlists, saved outcomes, inventory snapshots and market history to compare offers, calculate estimates and generate reports. |
| Screenshot scanning | Text recognition runs on your device. TradeLens does not upload the screenshot for recognition. Recognized items can trigger normal catalog and thumbnail requests. Confirmed items and amounts may remain in your draft or saved offers. |
| Preferences and alerts | TradeLens remembers settings such as theme choices, local wallpaper paths, alert rules, monitored account IDs and webhook destinations so it can restore your setup. |

## What leaves your device

- **Roblox** receives account, inventory and item requests. In builds with sign-in, TradeLens uses a one-time authorization code and tokens to access the permissions you approve. The browser returns the code to a temporary listener on your own computer. TradeLens does not ask for your Roblox password or read your browser cookies.
- **Rolimon’s** receives requests for market data, trade ads and profile history. A history request includes the player’s numeric Roblox ID.
- **Rolimon's Deals**. Opening Rolimon's Deals under Tools > Deals & sales on Windows loads the official deals website in an isolated private WebView2 session. Rolimon's and embedded content providers receive web requests, including IP address and browser information. This session is separate from the Trade Bot login.
- **Community widget**. Home requests the public online count from Discord about once a minute while visible, even when Rich Presence is off. On Windows, opening the Discord tab loads the official widget in a dedicated local WebView2 profile. Discord may use browser storage and cookies in this profile. Discord receives standard network information such as your IP address. The widget does not send your Roblox account or inventory. TradeLens does not save a member list.
- **Discord** receives the active tab if you enable Rich Presence. Depending on your choices and build, it may also receive an avatar, Value and RAP. Webhooks send selected alerts to the channels you configure. Messages can include player IDs, inventory totals, item names, images, price changes and offer details. Anyone with channel access may see or copy them.
- **GitHub** receives requests when you check for updates or open repository and release links.

These services can receive your IP address and ordinary request information, such as the app or browser version. Their own policies apply to their handling of that information. Review [Roblox’s privacy policy](https://www.roblox.com/info/privacy), [Discord’s privacy policy](https://discord.com/privacy) and [GitHub’s privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement). Market data comes from [Rolimon’s](https://www.rolimons.com/).

## Storage and retention

Windows builds protect saved inputs, including webhook URLs and supported OAuth refresh credentials, using Windows data protection for your user account. Short-lived OAuth access tokens stay in memory. Other files, including cached prices, inventory selections, historical totals and exported reports, may be readable by anyone with access to them. Experimental macOS and Linux builds keep OAuth credentials and webhook URLs in memory only. Their saved settings and history are unencrypted.

Local settings and saved records can remain after you exit or replace the app. Some histories rotate as new entries arrive. Others remain until you remove them. Closing the window while monitoring is active can leave TradeLens running in the Windows system tray.

## Your choices

1. **Stop sharing.** Disable Rich Presence in Discord settings inside TradeLens. Stop monitoring in Webhooks and clear any saved webhook URLs, including additional destinations and account alerts. If a URL leaks, delete or replace the webhook in Discord.
2. **Disconnect Roblox.** In builds with sign-in, open **Accounts**, select the connection and choose **Disconnect**. This removes the local sign-in credentials and attempts to revoke access with Roblox. You can also revoke access in your Roblox account settings. Disconnecting leaves saved snapshots and journal entries on your device.
3. **Remove local data.** To reset everything, first disconnect linked accounts and disable any launch-at-sign-in option. Exit TradeLens fully, including the tray icon. Delete only the TradeLens data folder. On Windows, it is `%LOCALAPPDATA%\TradeLens`. The compatibility builds use `TradeLens-Unix` in the current user’s local application data directory. This permanently removes local settings and history. Delete exported files and backups separately.
4. **Remove shared copies.** Local deletion cannot remove messages already delivered to Discord or files someone else has saved. Contact the channel administrator or relevant service for help with those copies.

## Privacy questions and changes

Contact **u1u (@systxm on Discord)** privately through the [TradeLens community](https://discord.gg/D6SyGsvt9U) for privacy questions or access, correction or deletion requests. Include only the minimum details needed to identify the issue. Never post passwords, cookies, tokens, webhook URLs or sensitive screenshots in a public issue or channel.

If you contact the maintainer, the information you choose to share is used to handle your request. The maintainer cannot remotely access or erase files on your device. Changes to this policy will appear here with a revised date.
