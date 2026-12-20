<div align="center">

[Русский](README.md) &nbsp; | &nbsp; **English**

# ⚡ Pulse

**Check your mouse, headset and controller batteries at a glance.**

Windows 10 and 11 · USB receivers and Bluetooth

<img src="docs/screenshots/widget.png" width="382" alt="Pulse showing battery levels for a PRO X 2 headset and a Viper V4 Pro mouse">

**[Download PulseSetup.exe](https://github.com/zoomprog/BatteryWidget/releases/latest/download/PulseSetup.exe)** · [Release notes](https://github.com/zoomprog/BatteryWidget/releases/latest) · [Device support](#compatibility)

</div>

Check your headset before a game, then keep just the battery percentages in the corner of your screen. Click the eye in the header to switch to the mini panel. Hover over the panel to reveal the settings gear and the eye that brings back the full widget.

| Mini panel | On hover |
| :---: | :---: |
| ![Device icons and battery percentages](docs/screenshots/mini.png) | ![Settings and view controls appear on hover](docs/screenshots/hover.png) |

Prefer a clear desktop? Click the eye **next to a device** to show its battery level in the system tray. If Windows hides the icon, drag it from the hidden icons menu to the area next to the clock.

## Make Pulse fit your desktop

**Switch to English.** Right-click Pulse in the system tray and choose **Язык / Language → English**, or click **EN** at the top of the mini panel settings. Pulse switches immediately and remembers your choice.

Click the gear on the mini panel or choose **Mini panel settings…** from the tray menu. Pick any corner of your primary display. Use the three sliders to adjust the transparency of the background, numbers and icons independently.

| Position and transparency | Color picker and HEX input |
| :---: | :---: |
| ![Mini panel settings with three transparency sliders](docs/screenshots/settings-en.png) | ![Choosing a headset color inside the settings window](docs/screenshots/picker-en.png) |

**Try a transparent background.** Set background transparency to 100% and leave numbers and icons at 0%. Only the device icons and battery levels will appear over your wallpaper. Click **Reset** to restore the defaults.

## Get started

1. [Download the installer](https://github.com/zoomprog/BatteryWidget/releases/latest/download/PulseSetup.exe) and run it. Pulse installs for the current user in `%LOCALAPPDATA%\Pulse`. The installer uses a self-signed certificate, so Windows may display an unknown publisher warning.
2. Plug in your USB receiver or pair your device in Windows Bluetooth settings. Double-click the full widget to refresh battery levels immediately.
3. Drag the widget to move it. Scroll through long device lists with the mouse wheel. To launch Pulse at sign-in, check **Start Pulse when I sign in to Windows** in the installer or choose **Start at sign-in** in the tray menu. Startup is off by default. To pause it, use **Startup apps** in Task Manager. To remove the shortcut, choose **Remove from Windows startup** in the tray menu. If you delete the shortcut manually, Pulse may restore it on the next launch or update.

**When will I get a low battery alert?** Pulse checks at startup and every 30 minutes. Windows sends a notification the first time a device reports **20% or less**, unless it reports that it is charging. The alert resets once the level rises above 20%. You may see the alert some time after the battery crosses the threshold.

<a id="compatibility"></a>

## Device support

[Experimental USB profiles by VID and PID](docs/compatibility.md) · [Report an issue](https://github.com/zoomprog/BatteryWidget/issues/new)

Pulse also reads battery capacity from compatible controllers through Windows Gaming Input. The ≈ symbol indicates a stepped estimate. Sleeping devices may not respond.

| Device | What Pulse can display |
| --- | --- |
| Logitech G PRO X 2 LIGHTSPEED | Percentage and charging status. Tested with the USB receiver |
| Razer Viper V4 Pro | Percentage and charging status. Tested with the USB receiver |
| Razer DeathAdder V4 Pro | Experimental support. Hardware testing pending |
| ASUS ROG Keris Wireless, Keris AimPoint, Gladius III Wireless, Gladius III AimPoint, Chakram, Chakram X, Spatha X and Harpe Ace Aim Lab | Experimental support for select original USB receivers. Not yet tested on ASUS hardware |
| USB HID | Battery Strength or Relative State of Charge if exposed in a readable standard report |
| Flydigi VADER4 | Battery level in 20% steps, critical battery or charging status. Requires the Flydigi Space Station service |
| Other XInput controllers | Battery level category if the driver reports it |
| Bluetooth Classic and BLE | Percentage from Windows or the standard BLE Battery Service |
| Other mice, keyboards and headsets | Percentage if Windows exposes the Battery Level property |

Pulse no longer adds placeholder rows for PRO X 2 and Razer when they do not respond. Sleeping devices may disappear until the next refresh.

**Why is my 2.4 GHz device missing?** The radio frequency alone tells you little about how a receiver reports battery levels. Many receivers require vendor-specific commands. Some wireless controllers appear as wired devices in Windows and provide no battery data.

If a device is missing, wake the device, check the receiver and double-click the widget. If the problem persists, [open an issue](https://github.com/zoomprog/BatteryWidget/issues/new) with your device model and connection type. Mention whether Windows or the manufacturer's app shows the battery level.

## Updates and removal

- **Updates.** Pulse checks GitHub at startup and once an hour. The update button appears when a newer version is available. After you confirm, Pulse downloads the installer, verifies its size and SHA-256 hash, and restarts. You can turn off background checks in the tray menu.
- **Moving from a portable copy.** Remove the old copy from startup, exit it through the tray menu and run the installer. To transfer your settings, copy `position.txt` to the installation folder while Pulse is closed. Updating in the same folder preserves your settings.
- **Uninstalling.** Go to **Settings → Apps → Installed apps → Pulse → Uninstall**. Pulse removes its settings, shortcuts and temporary update files. Manually downloaded installers, separate portable copies and unrelated files stay in place.

<details>
<summary><strong>Build from source and technical references</strong></summary>

| Directory | Contents |
| --- | --- |
| [src/UI](src/UI) | Main widget, mini panel, settings and tray icons |
| [src/Devices](src/Devices) | Battery readings over USB, Bluetooth and system services |
| [src/Services](src/Services) | App updates and Windows startup |
| [assets](assets) | Pulse icon |
| [installer](installer) | Inno Setup script and installation marker |
| [docs/screenshots](docs/screenshots) | Interface screenshots |

Pulse uses C# and Windows Forms. Building requires the 64-bit .NET Framework 4.x C# compiler on Windows. To build the installer, add Inno Setup 7 to PATH or set the ISCC environment variable to the full path of ISCC.exe.

```powershell
# Build the app in the project root
.\build.cmd

# Build the app and installer in dist\release
.\build.cmd setup
```

Local builds are unsigned by default. BLE readings use the Battery Level characteristic (0x2A19) of the Battery Service (0x180F).

Device protocol references include [Lumen](https://github.com/rahmidaniel/Lumen/blob/main/docs/protocols.md), [HeadsetControl](https://github.com/Sapd/HeadsetControl), [OpenMouse](https://github.com/OpenMouse-Project/mouse-protocol) and [BatteryMonitor for Flydigi](https://github.com/JKWTCN/BatteryMonitor/blob/master/scripts/flydigi_controller_battery.py).

</details>
