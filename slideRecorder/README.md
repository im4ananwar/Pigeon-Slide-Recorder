# Pigeon Slide Recorder

[![Language](https://img.shields.io/badge/Language-VB.NET-blue.svg)](#)
[![Framework](https://img.shields.io/badge/Framework-WinForms-lightgrey.svg)](#)
[![Audio](https://img.shields.io/badge/Audio-NAudio-orange.svg)](#)
[![Automation](https://img.shields.io/badge/Automation-Office%20Interop-brightgreen.svg)](#)

**Pigeon Slide Recorder** is a lightweight, high-performance Windows desktop utility built to automatically capture on-screen slide transitions and overlay high-fidelity audio streams. Instead of recording massive gigabyte-sized video files, Pigeon monitors a designated screen area, cleanly captures slide changes when they happen, records system/loopback audio streams, and automatically packages everything into a crisp, native Microsoft PowerPoint presentation (`.pptx`).

---

## 🚀 Features

- **Smart Transition Detection:** Uses optimized pixel-grid sampling algorithms to detect slide changes under a 5% delta threshold, bypassing animation noise with a safety buffer.
- **Internal Audio Loopback:** Leverages NAudio's `WasapiLoopbackCapture` to record crisp audio straight from the soundcard without background room microphone noise.
- **Dynamic Path Compacting:** Smart path management utilizing native Windows `shlwapi.dll` APIs to seamlessly format long folder paths into clean middle-ellipsis structures (e.g., `C:\Users\...\Screenshots`).
- **Modern Borderless Interface:** Features a fully custom visual workspace layout engine containing sleek rounded corners, smooth anti-aliased status blink indicators, and premium high-DPI aware elements.
- **Custom High-DPI Tooltips:** Custom-drawn OwnerDraw tooltips running at 16pt crisp text matrices that scale beautifully on modern monitors and persist even over disabled buttons.
- **Escape-Key Abort:** Instant structural cleanup routine mapping the `Esc` key to wipe canvas layouts and unbind image hooks instantly prior to active records.

---

## 🛠️ Tech Stack & Requirements

- **Language:** VB.NET (.NET Framework 4.7.2 or newer)
- **UI Framework:** Windows Forms (WinForms)
- **Audio Engine:** NAudio (Wasapi Loopback Stream Container Processing)
- **Office Suite Automation:** Microsoft.Office.Interop.PowerPoint

---

## 📥 Installation & Maintenance

The application is shipped using a native Windows Installer configuration package (`.msi`):
- **First-time Install:** Deploys all application runtime files, assets, and settings safely.
- **Re-running Installer:** Automatically triggers Windows **Maintenance Mode**, presenting the user with safe options to either *Repair* or *Remove* the existing deployment cleanly.
- **Updates:** Installing a newer package automatically detects the original setup signature, wipes older builds safely to prevent file locking issues, and deploys updates seamlessly.

---

## 📖 Usage

1. Launch **Pigeon Slide Recorder**.
2. Select your preferred recording layout modes (Toggle *Slides* and/or *Audio* tracking frames).
3. Click the `[+]` button to open the transparent workspace overlay canvas frame. Drag and size it directly over your presentation screen layout area.
4. Click `Play` to initiate capture routines. The controller wraps dynamically, enabling a quick `Pause` or `Stop` flow context. (Press `Esc` at any point prior to clicking play to clear your canvas).
5. When recording finishes, click `Stop`. The engine purges temporary system captures, converts assets, generates a completed PowerPoint deck, and pops open the destination directory automatically.

> ⚠️ **Note:** Make sure Microsoft PowerPoint is installed on the target machine to enable the Office Interop engine to generate presentation files successfully.