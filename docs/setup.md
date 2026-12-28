# Setup Guide

Windows 10/11 only (the desktop app uses WPF).

## 1. Install

- **Git**: https://git-scm.com/download/win (defaults are fine)
- **.NET 10 SDK**: https://dotnet.microsoft.com/download/dotnet/10.0
  The projects target .NET 10. A newer SDK alone is not enough, because
  running them needs the .NET 10 runtime. Check with `dotnet --list-runtimes`
  and look for `Microsoft.NETCore.App 10.0.x`.
- **An editor**: Cursor or VS Code
- **VB-CABLE** (virtual audio cable): https://vb-audio.com/Cable/
  Extract the zip, right-click `VBCABLE_Setup_x64.exe`, Run as administrator,
  click Install Driver, then restart. Afterwards, Sound settings should list
  "CABLE Input" (output) and "CABLE Output" (input).

## 2. Tell Git who you are

```
git config --global user.name "Your Name"
git config --global user.email "your-github-email"
```

## 3. Clone and verify

```
git clone https://github.com/OwenYang1109/cross-platform-microphone.git
cd cross-platform-microphone\desktop\MicCore.Tests
dotnet test
```

All tests should pass. They open real audio devices, so a microphone must exist.

## 4. Run it

Start both terminals in the main `cross-platform-microphone` folder.

1. Terminal 1: `cd desktop\MicUI`, `dotnet run`. In the window, check that
   **CABLE Input** is selected, then click **Start Receiving**.
2. Terminal 2: `cd mock-sender\MockSender`, `dotnet run` (stands in for the phone).
3. Open Settings > System > Sound > Input, select **CABLE Output**, and talk.
   The level bar should move.
4. Switch back to your normal microphone when you're done.

## Troubleshooting

- **"Application Control policy has blocked this file"**: Windows Smart App
  Control blocks unsigned builds. Turn it off under Windows Security >
  App & browser control > Smart App Control settings. Note this lowers
  protection for the whole PC.
- **"You must install or update .NET"**: install the .NET 10 SDK (see above).
- **No audio from the mock sender**: check Settings > Privacy & security >
  Microphone > "Let desktop apps access your microphone".
- **Device not found**: names differ between machines, so don't hardcode them.