# 🌙 Screen Dimmer

**Still squinting at a bright screen with the brightness slider all the way down?** Screen Dimmer adds a dark, click-through layer over your primary Windows display. Keep reading, typing and clicking as usual.

[**Download Screen Dimmer for Windows**](https://github.com/eonforce-dotcom/screen-dimmer/releases/latest/download/ScreenDimmer.exe) · [Release notes and checksum](https://github.com/eonforce-dotcom/screen-dimmer/releases/latest)

## Try it tonight

1. Run **ScreenDimmer.exe**. No installer is needed. The screen dims immediately by applying a **40%** black overlay.
2. Find the yellow crescent moon near the clock. Open the **^** menu if Windows hides the icon.
3. Right-click the moon and choose a **Dimming level**. Higher percentages make the screen darker.

| To do this | Choose this |
| --- | --- |
| Pause dimming and keep the tray icon | **0%** |
| Soften a bright page | **15%** |
| Restore the startup level | **40%** |
| Apply the darkest setting | **80%** |
| Remove the filter and close the app | **Exit** |

Accidental double-clicks leave the filter running. Launching the app twice won't stack filters.

## How it works

The percentage controls overlay opacity. Your monitor's backlight setting stays unchanged. This version covers the primary display at launch. Restart the app after changing screen resolution or switching primary displays. Each launch starts at 40%.

## Build from source

On 64-bit Windows with the .NET Framework 4.x C# compiler installed, run `build.cmd` from the repository folder. It compiles `Shade.cs` and embeds `moon.ico` in `ScreenDimmer.exe`. No package restore is needed.
