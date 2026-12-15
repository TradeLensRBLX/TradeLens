#!/bin/sh
set -eu
mcs -sdk:4.8 -resource:logo.png,logo.png -resource:Wordmark.png,Wordmark.png -target:winexe -optimize+ -out:TradeLens.exe -r:System.Net.Http.dll -r:System.Web.Extensions.dll -r:System.Windows.Forms.dll -r:System.Drawing.dll -r:System.Security.dll -resource:LimitedIndex.json,LimitedIndex.json Scanner.cs ScanReview.cs Home.cs Insights.cs Navigation.cs Studio.cs Reports.cs Catalog.cs Tools.cs Alerts.cs Portfolio.cs Preferences.cs Journal.cs Dashboard.cs Tray.cs Inputs.cs Core.cs Layout.cs Images.cs Profile.cs Assistant.cs Owners.cs Discord.cs Hooks.cs Personal.cs Themes.cs
