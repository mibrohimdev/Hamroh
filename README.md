# Hamroh

A lightweight Windows 11 companion with prayer times, a taskbar widget and system monitoring.
It was previously called Namoz Monitor; see [Upgrading from Namoz Monitor](#upgrading-from-namoz-monitor).

![Platform](https://img.shields.io/badge/platform-Windows%2011%20x64-0078D4)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![Language](https://img.shields.io/badge/language-C%23%205-239120)

- **Prayer times are calculated offline.**
- **No build tools to install:** it builds with the C# compiler that ships with Windows.
- **No third-party libraries**, and the app code makes no internet requests.

> [!NOTE]
> The user interface is available in **Uzbek (Latin and Cyrillic) and Russian**. Uzbek (Latin)
> is the default; you can change it in settings under **Til** (Language). This README shows UI
> labels as they appear in Uzbek (Latin), followed by an English translation.

## Contents

- [Features](#features)
- [Requirements](#requirements)
- [Quick start](#quick-start)
- [Upgrading from Namoz Monitor](#upgrading-from-namoz-monitor)
- [Usage](#usage)
- [Blocking](#blocking)
- [Prayer time accuracy](#prayer-time-accuracy)
- [Data and privacy](#data-and-privacy)
- [Uninstall](#uninstall)
- [Limitations](#limitations)
- [Troubleshooting](#troubleshooting)
- [Development](#development)

## Features

### Prayer times

- 14 cities in Uzbekistan: Toshkent, Andijon, Namangan, Farg'ona, Qo'qon, Guliston, Jizzax,
  Samarqand, Buxoro, Navoiy, Qarshi, Termiz, Urganch and Nukus.
- A countdown to the next time and the progress of the current interval.
- A notification when a prayer time begins, plus an optional reminder 5, 10, 15, 20 or
  30 minutes earlier. Sunrise is shown but never announced.
- Azan playback from an audio file you choose (`mp3`, `wav`, `m4a`, `wma`).
  Fajr can use a separate file or stay silent. The azan has its own volume slider
  (50% by default), which also changes the volume while the azan is playing. It doesn't
  affect the notification chime.
- Per-time adjustment from -30 to +30 minutes.

### Home page and menu

- The home page shows today's unfinished and upcoming reminders (the first three), the number of
  open tasks and a **+ Eslatma** button. A `!` marks an unfinished reminder.
- When a data limit is set, the internet card shows how much of it is used, with a `!` from 80%.
- Under **Sozlamalar → Umumiy** you can hide the Prayer, Plans, Network and System pages and the
  home page's plan and system cards. Hidden sections keep working in the background.

### Timetables

The **Namoz** (Prayer) page has three tabs. They use your city, madhab, time adjustments and
Hijri date adjustment.

- **Oylik taqvim** (Month): every day of a month with its Hijri date and six times. Move between
  months, and use **+ Shu kunga eslatma** to start a reminder on a selected day that isn't past.
- **Ramazon** (Ramadan): the Ramadan under way, or else the next one: each day with the end of
  sahar (Fajr) and iftar (Maghrib). It is shown even when Ramadan mode is off.
- **Muhim sanalar** (Important dates): the next six of the Hijri new year, Ashura, the first day
  of Ramadan, Eid al-Fitr, the day of Arafah and Eid al-Adha, with the days left.

Dates follow the Umm al-Qura calendar, so officially announced dates may differ.

### Ramadan mode

- The Hijri date, based on the Umm al-Qura calendar. The officially announced start of a month
  may differ, so you can shift the date by up to 2 days.
- During Ramadan, a card counts down to the end of sahar or to iftar, and notifications name
  sahar and iftar.
- An optional sahar wake-up reminder 30, 45, 60, 90 or 120 minutes before Fajr (45 by default).
- The mode is on by default and has an effect only during Ramadan.

### Reminders and tasks

The **Rejalar** (Plans) page has three tabs:

- **Bugun** (Today): today's prayer times and reminders in one timeline. Unfinished reminders
  from earlier days are on top.
- **Eslatmalar** (Reminders): a title, an optional note, and either a clock time or a prayer with
  an offset from 60 minutes before to 60 minutes after, such as "15 minutes after Asr". The
  time follows the prayer when you change the city or adjust times. A reminder can happen once,
  daily, on chosen weekdays, monthly or yearly. In a shorter month, the 31st becomes the last
  day. Reminders can be searched, edited, paused and deleted. Editing starts a reminder over.
- **Vazifalar** (Tasks): things to do without a set time, with three priorities. Open tasks
  are listed by importance.

A reminder's banner stays on screen with **Bajarildi** (Done) and buttons to postpone it by 5,
10 or 30 minutes. The copy in the Windows notification center has no buttons. If the computer
was asleep or Hamroh wasn't running, you get one notification afterwards: with buttons if only
one reminder was missed, otherwise a summary. A repeating reminder reports only its latest
missed time.

### Taskbar widget

- Download and upload speed, CPU, RAM and the time left until the next prayer.
- Never covers app buttons. When the taskbar fills up, it first drops the network speed, then
  CPU and RAM, and hides only if even the prayer time doesn't fit.
- Hides itself when a full-screen app is active or the taskbar is hidden.

### System monitoring

The **Tizim** (System) page has two tabs: **Ko'rsatkichlar** (Indicators) with the graphs and
**Dasturlar** (Apps) with the process list, which is sampled only while that tab is open.

- CPU, RAM and network speed graphs for the last 60 seconds.
- The top 12 apps by RAM or CPU usage. Processes with the same name are grouped.
  No administrator rights are required.
- Daily and monthly traffic totals.
- An optional alert when CPU or RAM stays at 90% or higher for about 30 seconds,
  with at least 10 minutes between alerts. It is off by default.

### Network traffic and data limit

The **Tarmoq** (Network) page has five tabs:

- **Trafik** (Traffic): the current speed, today's and this month's totals, and a history chart
  for the last 30 days, 12 weeks or 12 months. Point at a bar to see its download and upload.
- **Limit**: enter your monthly data plan in GB and the day on which it renews. The tab shows
  the used and remaining amount, the days left and, from the third day of a period, a forecast.
  Downloads and uploads both count. 1 GB is 1024 MB.
- **Ulanishlar** (Connections): which programs are connected where. It lists the program, the
  remote address and port, the TCP state, the direction (incoming or outgoing, as Windows
  reports it), the domain name when Windows knows it (otherwise the program's path), and when
  the connection was first seen. Filter it by internet, local, open ports or all, search it,
  pause it, copy an address or open the program's folder. No administrator rights are needed.
  The list is read every 2 seconds, only while the tab is open, and it isn't saved.
- **Tarix** (History): two switches, both **off by default**.
  - Saving the history of internet connections for 7 or 30 days. There is one entry per day for
    each program and address, with the first and last time it was seen. Incoming connections are
    grouped by your local port. You can search it and clear it.
  - A notification when a program connects to the internet for the first time. Programs that are
    connected when you turn it on for the very first time are taken as known. Programs are told
    apart by file path, so an update that installs into a new folder is reported again. Several
    new programs share one notification.

  While either switch is on, connections are read every 5 seconds in the background.
  You can mark a program as **Ishonchli** (Trusted) and hide trusted programs. A trusted
  program isn't reported as new. It is only a label based on the file path: it allows nothing,
  and a file replaced at the same path keeps it.
- **Bloklanganlar** (Blocked): the addresses and programs you blocked, with **Blokdan
  chiqarish** (Unblock) and **Hammasini ochish** (Unblock all). Each shows when it was added
  and what the connection history knows about it: the programs, ports, domain and times, and
  whether a connection was still listed after the block. That doesn't mean data got through.
  The content and amount of the data aren't recorded. See [Blocking](#blocking).
- A notification at 80% and 100% of the plan, once per period. You can turn it off.

Traffic from before Hamroh started counting, or while it wasn't running, is missing from these
numbers, so keep a margin below your provider's limit.

### Windows integration

- Light and dark mode, the system accent color and Windows high contrast themes. Text in the
  accent color is lightened or darkened when needed to stay readable. Windows build 22621 or newer also gets
  the Mica backdrop.
- Notifications appear as the app's own banner in the bottom-right corner, with the full text, and
  are also kept in the Windows notification center. Prayer notifications and reminders stay on
  screen until you close them or they become outdated; other banners close after 10 seconds.
- Notifications with sound play the app's own bell chime instead of a Windows system sound.

## Requirements

| Requirement | Notes |
|---|---|
| Windows 11, 64-bit | The app is built for `x64` and targets Windows 11 |
| .NET Framework 4.8 | Included with Windows 11 |
| Git (optional) | Only needed to clone the repository |

You don't need Visual Studio or the .NET SDK.

## Quick start

The repository doesn't include a prebuilt executable, so you build the app yourself.

1. Clone the repository and enter the folder:

   ```powershell
   git clone https://github.com/mibrohimdev/Hamroh.git
   ```

   ```powershell
   cd Hamroh
   ```

2. Build:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\Hamroh\build.ps1
   ```

   `-ExecutionPolicy Bypass` applies to this run only. It doesn't change your system settings.

3. Run:

   ```powershell
   .\Hamroh\dist\Hamroh.exe
   ```

If you move the app elsewhere, keep `Hamroh.exe`, `Hamroh.exe.config` and
`Hamroh.Firewall.exe` together.

> [!IMPORTANT]
> The first run **enables auto-start**, so the app launches in the background when you sign in
> to Windows. You can turn this off in settings. To prevent it from being enabled at all,
> pass `--no-autostart` on the first run.

### Command-line options

| Option | Effect |
|---|---|
| `--tray` | Starts in the background without opening the main window (used by auto-start) |
| `--no-autostart` | Skips the automatic auto-start setup for this run (useful for testing) |

Only one instance runs at a time. Launching the app again opens the window of the running instance.

## Upgrading from Namoz Monitor

Quit Namoz Monitor (tray menu → **Chiqish**), then start Hamroh. While the old app is running,
Hamroh only asks you to quit it, and while Hamroh is running, the old app doesn't start.

On start, Hamroh:

- Copies `settings.txt` and `traffic.txt` from `%APPDATA%\NamozMonitor` to `%APPDATA%\Hamroh`.
  It copies only files that don't exist in the new folder yet, and it leaves the old ones in place.
- Moves auto-start to the new app, only if it was enabled for the old one.
- Removes the old app's notification registry key.

With `--no-autostart`, only the files are copied and the registry entries of the old app stay.

Once Hamroh works, you can delete the old app files and the `%APPDATA%\NamozMonitor` folder.

## Usage

Closing the window **doesn't quit** the app. It keeps running in the background.
The window has six pages: **Asosiy** (Home), **Namoz** (Prayer), **Rejalar** (Plans),
**Tarmoq** (Network), **Tizim** (System) and **Sozlamalar** (Settings).

| Action | How to do it |
|---|---|
| Open the window | Left-click the widget or the tray icon |
| Open a page from the widget | Click the network speed (**Tarmoq**), CPU and RAM (**Tizim**) or the prayer time (**Namoz**). A hidden page opens the home page instead |
| Move the widget | Drag it left or right |
| Reset the widget position | Right-click the widget → **Joyini tiklash** (Reset position) |
| Show or hide the widget | Tray menu → **Vidjetni ko'rsatish / yashirish** (Show / hide widget) |
| Stop the azan | Tray or widget menu → **Azonni to'xtatish** (Stop azan), or **To'xtatish** (Stop) in settings |
| Quit the app | Tray or widget menu → **Chiqish** (Exit), or **Dasturdan chiqish** (Quit app) in settings |

Settings are grouped into four tabs: **Umumiy** (General), **Namoz** (Prayer),
**Bildirishnoma** (Notifications) and **Vidjet** (Widget). Network settings are on the
**Tarmoq** page itself. In settings you can choose the language, city, madhab (Hanafi or Shafi'i), reminder time, notification and azan options, time
adjustments, auto-start, the widget and the speed unit (KB/s or Mbit/s).
Changes are saved immediately.

Good to know:

- No azan audio is bundled with the app. Nothing plays until you select a file.
- Turning off **Namoz bildirishnomalari** (Prayer notifications) doesn't mute the azan.
  It has its own switch, **Namoz vaqtida azon chalinsin** (Play azan at prayer time).
- After the computer wakes from sleep, events that are 2 minutes or more overdue are skipped,
  including their azan.

## Blocking

Select a row on the **Ulanishlar** tab, choose the direction (both, outgoing only or incoming
only) and click **IP bloklash** (Block IP) or **Dasturni bloklash** (Block program). After a
confirmation, Windows asks for administrator rights.

- A block is a Windows Firewall rule in the group `Hamroh`, one per direction. It **stays in
  force after you close or delete Hamroh**. Blocking the same target again replaces its
  directions.
- Hamroh itself never runs elevated. `Hamroh.Firewall.exe` makes the change and exits. It
  accepts only a few fixed commands, checks the target again, and removes only rules that Hamroh
  created.
- These can't be blocked: this computer's own addresses, loopback, multicast and broadcast
  addresses, your routers, DNS servers and DHCP servers, programs in the Windows folder and
  Hamroh itself. These checks use the network settings at the moment of blocking. If you later
  connect to a network that uses a blocked address for its router or DNS, unblock it.
- One IP address can serve many websites, so blocking it can break more than you expect. A
  site can also use many addresses. A program block doesn't depend on addresses, but it stops
  working if the program moves, for example to a new version folder after an update.
- Blocks don't work when Windows Firewall is off (the tab warns you), and a third-party
  firewall may ignore them. Check whether a connection that was already open really stopped.

> [!WARNING]
> `Hamroh.Firewall.exe` runs with administrator rights. If it sits in a folder that you can
> write to without those rights, such as the build folder, malware running as you could replace
> it, or put a DLL next to it, and get administrator rights when you approve the prompt. For
> regular use, copy the app to Program Files.

To do that, quit Hamroh, open PowerShell **as administrator** in the repository folder and run:

```powershell
New-Item -ItemType Directory -Force "$env:ProgramFiles\Hamroh"
```

```powershell
Copy-Item .\Hamroh\dist\Hamroh.exe, .\Hamroh\dist\Hamroh.exe.config, .\Hamroh\dist\Hamroh.Firewall.exe, .\Hamroh\dist\Hamroh.Traffic.exe "$env:ProgramFiles\Hamroh"
```

Then start `Hamroh.exe` from there as usual (not as administrator). It updates the auto-start
path. Repeat the copy after each new build.

Hamroh.Traffic.exe is the second elevated helper; see **Counting bytes**. The warning above
applies to it too.

## Counting bytes

On the **Tarix** (History) tab, **Hajmni sanash** (Count bytes) counts the data each internet TCP
connection sends and receives. It needs the history to be on. Windows asks for administrator
rights, and `Hamroh.Traffic.exe` runs until you stop counting or quit Hamroh. Counting never
starts by itself.

- Only sizes are recorded, never contents.
- UDP (such as QUIC in browsers) is not counted. Connections shorter than a few seconds and the
  last bytes before a connection closes can be missed, so treat the numbers as a lower bound.
- Bytes from before counting started are not included.
- The helper only writes counts to a pipe that Hamroh reads; it takes no commands.

## Prayer time accuracy

Times follow [islom.uz](https://islom.uz/taqvim/oylik). When checked on November 30, 2026, the
site didn't download its timetable. It calculated it in the browser with the
[adhan-js](https://github.com/batoulapps/adhan-js) library. The app contains a C# port of that
algorithm and uses the coordinates from the site's region list, so it works offline.

| Parameter | Value |
|---|---|
| Fajr angle | 15.5° |
| Isha angle | 15.5° |
| Asr | Hanafi (shadow factor 2, default) or Shafi'i (shadow factor 1) |
| Sun altitude for sunrise and Maghrib | -0.833° |
| Maghrib adjustment | +4 minutes |

Choose the madhab in settings under **Mazhab (Asr vaqti)** (Madhab, Asr time). It changes only
Asr. islom.uz shows the Hanafi time only. The Shafi'i time is what the same library returns
with its Shafi'i setting.

The tests require an exact match, to the minute, for:

- Tashkent on 5 days of the site's November 2026 monthly page.
- Reference values produced by running the site's own calculation code: Tashkent, Andijon,
  Nukus and Termiz on 7 dates each, from January 2026 to February 2028.

> [!NOTE]
> The app doesn't read islom.uz at run time. If the site changes its method or coordinates, the
> app has to be updated. If your mosque's timetable differs, use **Vaqtlarni tuzatish**
> (Adjust times) in settings.

The calculation uses your computer's time zone. Choosing a city doesn't change it, so make sure
the Windows time zone is correct (UTC+5 for Uzbekistan).

## Data and privacy

The app code has no internet requests, telemetry or automatic updates. Network speed comes from
the adapter counters exposed by the Windows API. To find the adapter that connects to the
internet, the app only looks up the routing table. No packets are sent.

The connections tab, the history and the new-program alert read the TCP and UDP tables of Windows. Domain names come from the local
Windows DNS cache; the app doesn't send DNS queries to find them. It never reads the contents
of network traffic.

Blocks are kept only as Windows Firewall rules; the app saves no list of its own. Adding and
removing them needs administrator rights, and so does counting bytes.

Files are stored in `%APPDATA%\Hamroh`:

| File | Contents |
|---|---|
| `settings.txt` | Settings, including the paths of your selected azan files |
| `planner.txt` | Your reminders and tasks. If it can't be read at startup, it isn't overwritten, and changes made in that session aren't saved |
| `trusted.txt` | Paths of the programs you marked as trusted |
| `traffic.txt` | Daily traffic. Entries older than 400 days are dropped when the file is saved |
| `connections.txt` | Connection history: programs, their paths, internet addresses, ports, domain names, times and counted bytes. Only if you turn the history on |
| `programs.txt` | Paths of the programs that have connected to the internet. Only if you turn the new-program alert on |
| `error.log` | Unhandled UI errors. Once it exceeds 256 KB, the next error starts a new log |

`settings.txt`, `traffic.txt` and `planner.txt` are written to a temporary file first, which then replaces the
original. This protects the old file if a write is interrupted. Traffic is saved once a minute,
when you quit the app and when the Windows session ends.

The history shows which servers your computer talks to, so treat the file as private. It stays
on your computer and isn't encrypted. Turning the history off stops recording but keeps what was
saved until it expires or you click **Tarixni tozalash** (Clear history); a cleared history is
removed from disk within a minute, or when you quit. It holds at most 20,000 entries; when it is
full, new entries are skipped until old ones expire.

The app writes the following to the current user's registry (`HKEY_CURRENT_USER`):

| Key | Purpose |
|---|---|
| `Software\Microsoft\Windows\CurrentVersion\Run`, value `Hamroh` | Auto-start (present only when enabled) |
| `Software\Classes\AppUserModelId\Hamroh.App` | Shows the app name on notifications (written on every launch) |

If you move the app while auto-start is enabled, run it once from the new location to update the
auto-start path.

## Uninstall

1. If you blocked anything, click **Tarmoq → Bloklanganlar → Hammasini ochish** (Unblock all).
   Otherwise the firewall rules stay. You can also delete the rules of the `Hamroh` group in
   **Windows Defender Firewall with Advanced Security** (`wf.msc`).
2. In settings, turn off **Windows bilan birga fonda ishga tushsin** (Start in the background with Windows).
3. Click **Dasturdan chiqish** (Quit app).
4. Delete the app files (`Hamroh.exe`, `Hamroh.exe.config` and `Hamroh.Firewall.exe`).
5. Optional: delete the `%APPDATA%\Hamroh` folder and the
   `HKEY_CURRENT_USER\Software\Classes\AppUserModelId\Hamroh.App` registry key.
   Deleting the folder also removes your settings and traffic history.

## Limitations

- The widget appears on the primary monitor only. Windows 11 doesn't allow widgets inside the
  taskbar, so the widget is a separate window placed on top of it.
- Traffic is counted only while the app is running. It includes all traffic on the
  internet-facing adapter, including local network traffic, so totals may differ from your
  provider's figures.
- The city list is fixed. You can't enter custom coordinates.
- The connection list is incomplete. Windows doesn't report the remote address of UDP traffic
  (such as QUIC in browsers), and a connection that opens and closes between two reads is
  missed. With a VPN or proxy you may see its address instead of the real destination.
- A domain name is shown only if it is in the Windows DNS cache. Programs with their own DNS
  resolver don't appear there, and one address can serve many domains. The history reads the
  cache every minute and as soon as a new internet address appears.
- If Windows can't report a connection's direction, for example because it closed while the
  list was being read, the direction is guessed from the program's listening ports and marked
  as a guess. History saved by an earlier version keeps that mark until the same connection is
  seen again on the same day.
- The user interface isn't available in English.

## Troubleshooting

| Problem | What to check |
|---|---|
| `build.ps1` fails | Quit the running app first (**Chiqish**), because an open executable can't be overwritten. Otherwise, check the compiler output |
| No notifications | Click **Sinov bildirishnomasini yuborish** (Send test notification) in settings. Check that prayer notifications are turned on there, and check `error.log` |
| The azan doesn't play | Make sure a file is selected and still exists, then click **Eshitib ko'rish** (Preview) |
| The widget is missing | Make sure it's enabled in settings. It stays hidden in full-screen mode or while the taskbar is hidden, and when app buttons leave no room for it. Try resetting its position |
| Times are off by hours | Check the Windows time zone |
| Times are off by a few minutes | Check the selected city and add a per-time adjustment if needed |
| Unexpected errors | Look in `%APPDATA%\Hamroh\error.log` |

Report bugs through [GitHub Issues](https://github.com/mibrohimdev/Hamroh/issues).
Include your Windows version and the steps to reproduce the problem. Before attaching
`error.log`, check that it doesn't contain personal information such as file paths.

## Development

The app uses C#, WPF and .NET Framework 4.8. There's no `.csproj` file: `build.ps1` and
`test.ps1` call `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe` directly.
Shared compiler settings live in `common.ps1`.

### Coding rules

- The compiler supports **C# 5** only: `$"..."`, `?.`, `nameof` and `out var` aren't available.
- Save files as UTF-8 (`/codepage:65001`).
- `.cs`, `.ps1` and `.xaml` files are checked out with CRLF line endings (`.gitattributes`).
- The folder of a file matches its namespace: `src\Core\Prayers` is `Hamroh.Core.Prayers`.
  Keep to the [layer rules](#architecture).
- Every `*.cs` file under `src` is included in the build automatically.
- Every `*.xaml` file under `src` is embedded under its file name, so XAML file names must be
  unique. XAML is loaded at run time, so XAML errors don't show up at compile time. The UI test
  catches errors that throw, but a missing `DynamicResource` is silent: check the window after
  changing XAML.
- Don't add third-party libraries.
- Write code comments and documentation in English.
- Don't hardcode UI or notification text. Add it to a `Localization\L.Texts.*.cs` file in all
  three languages.

### Tests

```powershell
powershell -ExecutionPolicy Bypass -File .\Hamroh\test.ps1
```

No test framework is needed. `TestRunner.cs` finds and runs static methods marked with `[Test]`.
The script returns a non-zero exit code if a test fails. Errors that tests cause on purpose are
logged to a temporary folder, not to your `error.log`.

| File (`Hamroh\tests`) | Coverage |
|---|---|
| `App\ConnectionMonitorTests.cs` | The history (merging, expiry, saving, clearing) and the new-program alert |
| `App\PrayerAnnouncerTests.cs` | Which notification and azan a due prayer event produces |
| `Core\TrafficTests.cs` | Traffic history periods, the data plan period, forecast and alerts |
| `Core\ReminderTests.cs` | Repeats, prayer-based times, missed and postponed reminders, banner buttons, saving the planner |
| `Core\TimetableTests.cs` | Month and Ramadan timetables, important dates |
| `Core\PolishTests.cs` | Today's agenda, saving trusted programs, reading block dates |
| `Core\PrayerTests.cs` | Time calculation, current status and reminders |
| `Core\RamadanTests.cs`, `Core\RamadanTimetableTests.cs` | Hijri dates, fasting countdown and reminders, comparison with the islom.uz Ramadan timetable |
| `Infrastructure\StorageTests.cs` | Saving settings and traffic, azan file selection, copying the former app's files |
| `Infrastructure\ConnectionTests.cs` | Address scopes, connection tracking and filters, finding real local sockets, reading the DNS cache |
| `Infrastructure\FirewallTests.cs` | What can't be blocked, the helper's commands against a fake firewall, building a rule object and reading rules. The real firewall isn't changed |
| `Infrastructure\SystemTests.cs` | Load alerts, formatting, system and process measurements |
| `Infrastructure\NotificationTests.cs` | Toast XML and the notification chime |
| `UI\UiSmokeTests.cs` | Every window page, the widget and the banner render without errors |
| `UI\WidgetTests.cs` | Which widget parts are dropped as the free taskbar space shrinks |
| `Localization\LocalizationTests.cs` | Translation completeness, XAML text keys, language switching and saving |

`Framework\TestRunner.cs` holds the runner and its helpers. Settings and traffic tests use a
temporary folder and don't write to your real files. System tests read your computer's actual
CPU, RAM, network and process data. The UI test opens the window and widget off-screen. Run the
tests in an interactive Windows session.

### Architecture

The code is split into layers. A layer only uses the layers listed in its row.

| Folder (`Hamroh\src`) | Responsibility | May use |
|---|---|---|
| `Core` | Prayer times, Ramadan, settings data, traffic and data limit rules, load alerts and the notification interfaces. No windows, files or registry | Nothing else |
| `Localization` | UI and notification texts in all three languages | `Core` |
| `Infrastructure` | Files, Windows API, registry, audio and Windows toasts | `Core`, `Localization` |
| `UI` | Main window, taskbar widget, tray icon, banners, charts and theme | The layers above |
| `App` | Startup and wiring | Everything |

`AppController` in `App` creates the components and connects them. Every second it takes
measurements, checks for due reminders and updates the UI. `PrayerAnnouncer` turns a due event
into a notification and the azan. It depends on the `INotifier` and `IAudioPlayer` interfaces,
so it's tested without showing or playing anything.

```mermaid
flowchart TD
    Program --> AppController
    AppController --> PrayerScheduler --> PrayerCalculator
    AppController --> PrayerAnnouncer --> Alerts["INotifier, IAudioPlayer"]
    AppController --> Monitoring["SystemStats, TrafficLog, ResourceWatcher"]
    AppController --> SettingsStore
    AppController --> UI["MainView, WidgetHost, TrayIcon"]
    UI --> Pages["HomePage, PrayersPage, PlansPage, NetworkPage, SystemPage, SettingsPage"]
```

| Folder | Contents |
|---|---|
| `App` | Entry point, `AppController`, `PrayerAnnouncer`, `WidgetHost`, `ConnectionMonitor`, `ReminderAnnouncer`, startup registration, the upgrade from Namoz Monitor |
| `Core\Prayers` | Astronomical calculation, cities, current status and reminder timing |
| `Core\Ramadan` | Hijri date and the fasting countdown |
| `Core\Timetable` | Month and Ramadan timetables, important dates |
| `Core\Reminders` | Reminders, their schedule, and tasks |
| `Core\Network` | Traffic periods, the data plan period, its status and alerts; the connection model, tracking, filters, history and known programs |
| `Infrastructure\Network` | TCP and UDP tables, program names and paths, the DNS cache, Windows Firewall and starting the helper |
| `..\helper` | `Hamroh.Firewall.exe` and, in `traffic`, `Hamroh.Traffic.exe`, the elevated helpers. `build.ps1` compiles them from `helper` and the few `src` files it lists; it may use `Core` and `Infrastructure` |
| `Core\Configuration`, `Core\Monitoring`, `Core\Notifications` | Settings data; load alerts, graph history and formatting; notification model and interfaces |
| `Infrastructure\Storage` | File paths, settings and traffic files, safe file writes |
| `Infrastructure\Monitoring` | CPU, RAM, network and processes |
| `Infrastructure\Audio`, `Infrastructure\Notifications` | Azan and chime playback; Windows toasts |
| `Infrastructure\Platform`, `Infrastructure\Diagnostics` | Auto-start, system colors; the error log |
| `UI\Main` | Window shell, styles, pages (`Pages`) and settings groups (`Sections`) |
| `UI\Widget`, `UI\Tray`, `UI\Notifications` | Taskbar widget, tray icon, notification banner |
| `UI\Common`, `UI\Charts`, `UI\Theming`, `UI\Branding` | Overlay window base, graphs, theme, app icon. `make-icon.ps1` generates `app.ico` from the icon code |

### Common changes

| To add | Do this |
|---|---|
| Tabs on a page | Name the buttons `TabX` and their panels `PanelX`, then call `Tabs.Wire` |
| A setting | Add a field to `Settings`, a line to the table in `SettingsFormat`, and a control to a settings section |
| A settings group | Derive from `SettingsSection`, add its XAML to a tab panel in `SettingsPage.xaml` and register it in `SettingsPage` |
| A page | Derive from `Page`, add its XAML and a menu button in `MainWindow.xaml`, and register it in `MainView` |
| A text | Add a key with all three languages to the matching `L.Texts.*.cs` file |

### Contributing

Run the tests before submitting a change. If you change the prayer time calculation, state which
source and dates you compared the results against.

## License

Hamroh is released under the [MIT License](LICENSE).
