@echo off
pushd "%~dp0.."
upx --best --ultra-brute game!.exe -ogame.exe
:: --force-overwrite
echo Creating output directory...
del /S/Q __FINAL
mkdir __FINAL
for %%I in (
	ASPYRCONFIG.bat
	AWL.dll
	binkw32.dll
	FastGH3.exe
	fmodex.dll
	game.exe
	IntelLaptopGaming.dll
	register.bat
	settings.bat
	shuffle.bat
) do copy %%I __FINAL /y
mkdir __FINAL\DATA __FINAL\PLUGINS
pushd __FINAL\DATA
mkdir CACHE HIGHWAYS MUSIC MUSIC\TOOLS MOVIES MOVIES\BIK PAK ZONES ..\THEMES
popd
::copy settings_Def.ini __FINAL\settings.ini /y
echo Copying files...
for %%I in (
	MUSIC\TOOLS
) do copy DATA\%%I\*.* __FINAL\DATA\%%I\ /y
echo off
for %%I in (
	HIGHWAYS\__change.bat
	HIGHWAYS\_black.dds
	HIGHWAYS\highwaygen.exe
	PAK\engine_params.qb.xen
	PAK\qb.pak.xen
	PAK\qb.pab.xen
	MOVIES\BIK\__change.bat
	MOVIES\BIK\__reset.bat
	MOVIES\BIK\usage.txt
	..\THEMES\__changePAK.bat
	..\THEMES\__changeTEX.bat
	"..\THEMES\FastGH3 Themes.url"
	..\THEMES\readme.txt
	ZONES\default.pak.xen
	ZONES\load_disc.img.xen
	ZONES\load_scr.img.xen
	ZONES\MaterialLibrary.bin.xen
) do copy DATA\%%I __FINAL\DATA\%%I /y
for %%I in (
	global.pab.xen
	global.pak.xen
	global_sfx.pak.xen
) do copy "DATA\ZONES\!%%I" "__FINAL\DATA\ZONES\%%I" /y
for %%I in (
	core
	FastGH3
	modifiers
	NoteLimitFix
	SongLimitFix
	TapHopoChord
) do copy PLUGINS\%%I.dll __FINAL\PLUGINS\%%I.dll /y
echo off
copy SOURCE\Misc\user.pak.xen __FINAL\DATA\user.pak.xen /y
pushd __FINAL
echo Compressing... (for whatever reason)
where compact >nul && compact /c /f /s /a /i /exe:lzx *
popd
popd

