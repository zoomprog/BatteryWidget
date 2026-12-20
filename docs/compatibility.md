# Pulse · USB compatibility / Совместимость USB

These are **experimental** protocol matches, not a list of hardware-tested products. The same retail name may ship with a different receiver. Check the VID and PID in Device Manager → Properties → Details → Hardware IDs. Only the model codes are needed, never the serial number.

Здесь перечислены экспериментальные обработчики. Для одной модели могут выпускаться разные приёмники. В Диспетчере устройств откройте «Свойства → Сведения → ИД оборудования» и сравните VID и PID. Серийный номер не нужен.

* Tested previously / Проверено ранее — Logitech PRO X 2 (046D:0AF7), Razer Viper V4 Pro (1532:00E6). A sleeping or disconnected mouse may not answer.
* Other existing IDs / Остальные ранее добавленные — Razer 1532:00E5, 00BE, 00BF. ASUS ROG 0B05:1960, 1A68, 197F, 1A72, 18E5, 1A1A, 1979, 1A94.
* HID++ 2.0 requires battery feature 1004 with percentage support or 1000. Pulse checks slots 1–6 on Unifying and 1–2 on the listed LIGHTSPEED receivers. A receiver ID alone does not ensure support for every paired device.
* Approximate / Приблизительно — ≈ marks stepped values. Some headsets report in 25% steps. Attack Shark and INZONE Buds need a passive report during the scan. Reports may be missed. Windows Gaming Input requires both remaining and full capacity.
* No brand-specific commands for unidentified models. Standard HID, Bluetooth, Windows battery properties, XInput and Flydigi Space Station are separate detection paths.

## New receiver profiles / Новые профили

| Brand | Device / Устройство | VID | PID | Protocol |
| --- | --- | --- | --- | --- |
| Razer | Atheris | 1532 | 0062 | Razer |
| Razer | Lancehead | 1532 | 006F | Razer |
| Razer | Mamba Wireless | 1532 | 0072 | Razer |
| Razer | Pro Click | 1532 | 0077 | Razer |
| Razer | DeathAdder V2 Pro | 1532 | 007D | Razer |
| Razer | Basilisk Ultimate | 1532 | 0088 | Razer |
| Razer | Naga Pro | 1532 | 0090 | Razer |
| Razer | Orochi V2 | 1532 | 0094 | Razer |
| Razer | Pro Click Mini | 1532 | 009A | Razer |
| Razer | DeathAdder V2 X | 1532 | 009C | Razer |
| Razer | Viper Mini SE | 1532 | 009F | Razer |
| Razer | Viper V2 Pro | 1532 | 00A6 | Razer |
| Razer | Naga V2 Pro | 1532 | 00A8 | Razer |
| Razer | Basilisk V3 Pro | 1532 | 00AB | Razer |
| Razer | Cobra Pro | 1532 | 00B0 | Razer |
| Razer | HyperPolling | 1532 | 00B3 | Razer |
| Razer | Naga V2 HyperSpeed | 1532 | 00B4 | Razer |
| Razer | DeathAdder V3 Pro | 1532 | 00B7, 00C3 | Razer |
| Razer | Viper V3 HyperSpeed | 1532 | 00B8 | Razer |
| Razer | Basilisk V3 X | 1532 | 00B9 | Razer |
| Razer | Viper V3 Pro | 1532 | 00C1 | Razer |
| Razer | DeathAdder V3 HyperSpeed | 1532 | 00C5 | Razer |
| Razer | Pro Click V2 Vertical | 1532 | 00C8 | Razer |
| Razer | Basilisk V3 Pro 35K | 1532 | 00CD, 00D7 | Razer |
| Razer | Pro Click V2 | 1532 | 00D1 | Razer |
| Razer | Basilisk Mobile | 1532 | 00D4 | Razer |
| Razer | Cobra HyperSpeed | 1532 | 00DB | Razer |
| Razer | Viper V3 Pro SE | 1532 | 00DF | Razer |
| Razer | Orochi V2 2026 | 1532 | 00E0 | Razer |
| Razer | BlackWidow V3 Pro | 1532 | 025C | Razer |
| Razer | BlackWidow V3 Mini | 1532 | 0271 | Razer |
| Razer | DeathStalker V2 Pro | 1532 | 0290 | Razer |
| Razer | DeathStalker V2 Pro TKL | 1532 | 0296 | Razer |
| Razer | BlackWidow V4 Mini | 1532 | 02BA | Razer |
| Razer | BlackWidow V4 TKL | 1532 | 02D5 | Razer |
| Glorious | Model O | 258A | 2022 | Core |
| Glorious | Model D | 258A | 2023 | Core |
| Glorious | Model O- | 258A | 2024 | Core |
| Glorious | Model D- | 258A | 2025 | Core |
| Glorious | Model O Pro | 258A | 2027 | Core |
| Glorious | Series One Pro | 258A | 2031 | Core |
| Glorious | Model O 2 Pro | 258A | 2033 | Core |
| Glorious | Model D 2 Pro | 258A | 2034 | Core |
| Glorious | Model O 2 Pro 4K/8K | 258A | 2035 | Core |
| Glorious | Model D 2 Pro 4K/8K | 258A | 2036 | Core |
| Glorious | Series 2 Pro | 258A | 2039 | Core |
| SteelSeries | Aerox Wireless | 1038 | 1838, 1878, 1852, 185C, 1860, 1858, 1874 | Aerox |
| SteelSeries | Prime Wireless | 1038 | 1840 | Aerox |
| SteelSeries | Prime Mini | 1038 | 1848 | Aerox |
| SteelSeries | Arctis 1 | 1038 | 12B3, 12B6 | Arctis1 |
| SteelSeries | Arctis 7X | 1038 | 12D7 | Arctis1 |
| SteelSeries | Arctis 7P | 1038 | 12D5 | Arctis1 |
| SteelSeries | Arctis 7 | 1038 | 1260, 12AD | Arctis7 |
| SteelSeries | Arctis Pro | 1038 | 1252 | Arctis7 |
| SteelSeries | Arctis 7+ | 1038 | 220E, 2212, 2216, 2236 | Plus |
| SteelSeries | Arctis Nova 7 | 1038 | 2202, 223A, 227A | NovaSteps |
| SteelSeries | Arctis Nova 7X | 1038 | 2206, 22A4 | NovaSteps |
| SteelSeries | Arctis Nova 7P | 1038 | 220A | NovaSteps |
| SteelSeries | Arctis Nova 7 | 1038 | 22A1, 227E, 22A9 | Nova |
| SteelSeries | Arctis Nova 7X | 1038 | 2258, 229E, 22AD, 22A5 | Nova |
| SteelSeries | Arctis Nova 7P | 1038 | 22A7, 2298 | Nova |
| Corsair | Dark Core RGB Pro | 1B1C | 1B81 | Bragi |
| Corsair | Dark Core RGB Pro SE | 1B1C | 1B7F | Bragi |
| Corsair | Ironclaw RGB Wireless | 1B1C | 1B66 | Bragi |
| Corsair | Harpoon RGB Wireless | 1B1C | 1B65 | Bragi |
| Corsair | K57 RGB Wireless | 1B1C | 1B62 | Bragi |
| Corsair | Slipstream | 1B1C | 1BA6 | Bragi |
| Corsair | K63 Wireless | 1B1C | 1B45, 1B8C, 1B50, 1B8F | Nxp |
| Corsair | Dark Core RGB | 1B1C | 1B64 | Nxp |
| HyperX | Pulsefire Haste 2 | 03F0 | 0F98 | Haste |
| HyperX | Cloud II Wireless | 03F0 | 0696, 018B | Cloud2 |
| HyperX | Cloud III S Wireless | 03F0 | 02CC | Cloud3 |
| MCHOSE | X9 | 3837 | 6045 | X9 |
| MCHOSE | V9 Pro | 291D | 385D | X9 |
| ATK | Neptune N9 V2 Ultra | 373B | 12D6 | Neptune |
| VGN | Y2 Ultra / MAD R | 3554 | FB3E | Compx |
| VXE | MAD G | 373B | 104D | Compx |
| Logitech | LIGHTSPEED | 046D | C539, C53A, C53D, C53F, C541, C543, C545, C547, C54D | HidPlus |
| Logitech | Unifying | 046D | C52B, C532, C534 | HidPlus |
| WLMouse | Beast X | 36A7 | A887 | Core |
| WLMouse | Beast X Mini Pro | 36A7 | A868 | Core |
| Lenovo | Wireless VoIP | 17EF | A07D | Lenovo |
| Sony | INZONE H5 | 054C | 0EBF | Inzone |
| Sony | INZONE Buds | 054C | 0EC2 | Buds |
| SteelSeries | Arctis Nova 5 / 5X | 1038 | 2232, 2253 | Nova5 |
| SteelSeries | Arctis GameBuds | 1038 | 230A | GameBuds |
| Attack Shark | Attack Shark Mouse | 1D57 | FA60 | Shark |
| Attack Shark | Attack Shark X6 | 1D57 | FA62 | Shark |

## Protocol references / Источники

- [OpenRazer drivers](https://github.com/openrazer/openrazer/tree/master/driver) — Razer product IDs, transaction selection.
- [Lumen protocol notes](https://github.com/rahmidaniel/Lumen/blob/main/docs/protocols.md) — Logitech, ASUS, Glorious, SteelSeries, Corsair and HyperX mice.
- [HeadsetControl](https://github.com/Sapd/HeadsetControl/tree/master/lib/devices) — headset IDs and report formats.
- [Mouse Battery Tray](https://github.com/lerrk/mouse-battery-tray1) — Beken, WLMouse and Compx.
- [Microsoft HID value capabilities](https://learn.microsoft.com/en-us/windows-hardware/drivers/hid/value-capability-arrays) and [controller battery reports](https://learn.microsoft.com/en-us/windows/uwp/gaming/input-practices-for-games).

Run `build.cmd test` on Windows for offline parser checks. No external program is required by these USB profiles.
