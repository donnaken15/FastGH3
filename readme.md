
# ![FastGH3](https://donnaken15.com/fastgh3/assets/logo.svg)
(or lesser known as FastGH3 ain't smaller than Guitar Hero 3, for longer)

<p>Play Guitar Hero better than ever before!<br>
Optimized and reworked for speed, portability, accessibility, and QOL.<br>
The days of GHTCP, slow songlist batching, and janky-to-use tools are no longer, so we bring you THIS!</p>

![version](https://img.shields.io/github/v/release/donnaken15/FastGH3)
![mod size](https://img.shields.io/endpoint?url=https%3A%2F%2Fdonnaken15.com%2Ffastgh3%2F__final_size.php)
![launcher code size](https://img.shields.io/github/size/donnaken15/FastGH3/SOURCE/FastGH3/Launcher.cs?label=launcher%20code%20size)
![qb.pak size](https://img.shields.io/github/size/donnaken15/FastGH3/DATA/PAK/qb.pab.xen?label=qb.pak)
![zone size](https://img.shields.io/github/size/donnaken15/FastGH3/DATA/ZONES/global.pab.xen?label=global.pak)
<br>
![last release build](https://img.shields.io/github/release-date/donnaken15/FastGH3?label=last%20release%20build)
![commit activity](https://img.shields.io/github/commit-activity/m/donnaken15/FastGH3)
![update frequency](https://img.shields.io/badge/update%20frequency-2/year-blue)
![obviously more time spent than this, i installed waka for VS15 in like 2024](https://wakatime.com/badge/user/fbd9c0e0-c9f8-4df2-8961-0ac0c40d564e/project/72bc886a-fca0-4ad0-b44f-2167adb139aa.svg)
<br>
[![download count (EXE)](https://img.shields.io/github/downloads/donnaken15/FastGH3/latest/FastGH3_1.1.exe)![download count (ZIP)](https://img.shields.io/github/downloads/donnaken15/FastGH3/latest/FastGH3_1.1.zip)](https://tooomm.github.io/github-release-stats/?username=donnaken15&repository=FastGH3)

PLAY NOW! <sub>This mod runs independently of whether you have retail GH3 installed or not.</sub>
* [Download (installer)](https://github.com/donnaken15/FastGH3/releases/latest/download/FastGH3_1.1.exe)
* [Download (portable)](https://github.com/donnaken15/FastGH3/releases/latest/download/FastGH3_1.1.zip)
* [Download (one EXE demo)](https://github.com/donnaken15/FastGH3/releases/latest/download/FastGH3_LITE.EXE)
* [Latest Dev Build](https://github.com/donnaken15/FastGH3/archive/refs/heads/main.zip)
<br>![last commit](https://img.shields.io/github/last-commit/donnaken15/FastGH3)
* [Q Unpack (Experimental)](https://github.com/donnaken15/FastGH3/tree/unpak)
  * [Download](https://github.com/donnaken15/FastGH3/archive/refs/heads/unpak.zip)
<br>![last commit](https://img.shields.io/github/last-commit/donnaken15/FastGH3/unpak)
<br>![unpak size](https://img.shields.io/endpoint?url=https%3A%2F%2Fdonnaken15.com%2Ffastgh3%2F__final_size.php?unpak)
* [Previous Releases + Changelog](https://donnaken15.com/fastgh3/dev.html)
* [Previous Dev Builds](https://donnaken15.com/fastgh3/unstab.html)

[Features/Planned list](https://github.com/users/donnaken15/projects/3)

Keep a watch on upcoming updates!
* Commits: [![Subscribe to RSS](https://static.addtoany.com/buttons/subscribe_106_16.gif)](https://github.com/donnaken15/FastGH3/commits/main.atom)
* Releases: [![Subscribe to RSS](https://static.addtoany.com/buttons/subscribe_106_16.gif)](https://github.com/donnaken15/FastGH3/releases.atom)

https://github.com/donnaken15/FastGH3/assets/20864393/01756e3a-45da-49b8-9d02-49f7c08fd877

## Instructions

* Download.
<br>![download](https://i.ibb.co/xzfZ4wb/image.png)
* Install. (or extract, and run register.bat on portable)
<br>![installer](https://i.ibb.co/0hW8jVT/image.png)
* Open a chart.
<br>![clicky](https://i.ibb.co/DPJq9tN/image.png)
* ROCK OUT!
<br>![video game](https://i.ibb.co/W6ZL1Wc/s1.jpg)
* For an extensive list of settings, open settings.bat, or in a command prompt in the game folder,<br>run `fastgh3 -settings`.
(Installer adds a shortcut for this)

### Extra steps
* To enable file association (that is when you click on a file, the computer opens the program that supports it),
you must use the installer or run register.bat, or click "Open with" on a chart or MIDI and select this program.
<!--
now asking user if game should boot song automatically or manually due to controller stuff
* To play with keyboard, or if you have a controller that's not the first player,
open settings.bat, and in tweaks, enable Keyboard mode, launch the game,
and then press any button on your keyboard or controller to play.
-->

## Additions

* Breakneck audio conversion speed (Even faster if [ffmpeg](https://www.ffmpeg.org/download.html) is installed)
* Open sustains
* Open notes, taps (by ExileLord)
* Overlapping starpower
* Load charts stored in archive files (ZIP, RAR, 7Z)
* Dynamically loadable [QbScript mods](https://donnaken15.com/fastgh3/mods.html), which includes
  * Input viewer and gameplay stats (like two other rhythm games)
  * QbScript interpreter/executor/console (unstable, WIP)
  * FPS display
* Custom themes [available here](https://donnaken15.com/fastgh3/zones.html), createable and pre-existing ones
* [GH3+ plugin system](https://github.com/donnaken15/GH3-Plus) (originally by ExileLord)
* Windowed mode (and borderless)
* Toggleable VSync
* Dynamic note limit (1 million by default)
* Easy highway and zone swapping for ultimate personalization
* Background images and videos
* Easy chart downloads and instant play through fastgh3:// links
* Play charts straight from [Google Drive and Chorus Encore](https://donnaken15.com/fastgh3/gdrive.html)
* Song caching (songs converted at least once are saved for later play)
* Autoplay with automatic starpower activation, and automated battle attacks
* A multitude of fixes, such as for:
  * Audio calibration slow down
  * Particle velocity/friction tied to frame rate (somehow still a little unstable)
  * Whammy width looking smaller on higher resolutions
  * Leftover starpower FX glitch
  * Holding sustains when unpausing
  * Frame rate based scripts
* Boss battle charts
* Rock Band Solos
* Toggle particles
* Toggle highway/HUD intro
* Hide notes upon hitting them
* Removed venues and models for max performance
* Rich Presence
* Optimized and heavily compressed zones
* Modifiers
  * All strums, or doubles, or taps
  * Hopos to taps
  * Mirror mode
  * Color shuffle

AND A LOT MORE!
<br>AND EVEN MORE TO COME IN THE FUTURE!


