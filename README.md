# BotClicker2

A Windows desktop application for automating mouse clicks, built on top of [oriash93/AutoClicker](https://github.com/oriash93/AutoClicker) and enhanced with additional features.

Written in **C# / WPF**, targeting **.NET 8 (Windows)**.

---

## Features

All features from the original AutoClicker, plus new enhancements:

### Core (from oriash93/AutoClicker)
- Choose a custom interval (hours / minutes / seconds / milliseconds).
- Perform **left**, **right**, or **middle** button mouse clicks.
- Perform **single** or **double** click tasks.
- Perform clicks **infinitely**, or for a fixed number of repetitions.
- Perform clicks at the **current cursor position**, or a **custom picked position**.
- Configurable **hotkeys** (Start / Stop / Toggle), with optional modifier support.
- Minimize to **system tray**.
- Settings are **persisted** across sessions (JSON file in `%APPDATA%`).

### Enhancements
| Feature | Description |
|---|---|
| **Live Click Counter** | Displays the total number of click actions performed in the current/last session, updated in real time. A **Reset** button clears the counter. |
| **Random Interval Jitter** | Enter a jitter percentage (0–50 %). Each click interval is randomly varied by ±that percentage, making the clicking pattern more human-like and harder to detect as automated. |

---

## Platform

Windows OS only (uses Win32 API for mouse simulation and hotkey registration).

---

## Build

1. Install [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Open `BotClicker/BotClicker.sln` in **Visual Studio 2022** (or later), build and run.

   *Or from the command line (Windows only):*
   ```
   cd BotClicker
   dotnet build
   dotnet run
   ```

---

## Usage

1. Set the **Click Interval** (e.g. `0h 0m 0s 100ms` for 10 clicks/second).
2. (Optional) Set a **Jitter %** (e.g. `10` to vary each interval by ±10 %).
3. Choose **Mouse Button** and **Click Type**.
4. Choose **Click Position** (current cursor or a fixed coordinate).
5. Choose **Click Repeat** mode (infinite or N times).
6. Press **Start (F6)** — or use your configured hotkey — to begin clicking.
7. Press **Stop (F7)** to stop. The **Clicks** counter shows how many clicks were performed.
8. Press **Reset** next to the counter to clear it.

---

## Screenshots

> *(Run the application to see the UI)*

---

## Credits

Based on [AutoClicker](https://github.com/oriash93/AutoClicker) by Ori Ashual (MIT License).
