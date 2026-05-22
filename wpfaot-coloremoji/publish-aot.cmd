@echo off
:: Native AOT publish recipe for ColorEmojiTest. Mirrors the recipe in
:: wpfaot/integration-guide.md §2.5 and the build-presentationcore.cmd pattern
:: used during fork development.
::
:: Requires:
::   * Visual Studio 2022 BuildTools with the C++ workload (link.exe / lib.exe)
::   * The wpfaot fork built first:
::       cd ..\wpf && build.cmd -configuration Release -platform x64 -pack
::   * The fork's pinned .NET SDK at ..\wpf\.dotnet\
::
:: Run this from a plain cmd.exe — VsDevCmd is sourced inside.

setlocal
set _samplePath=%~dp0
set _repoRoot=%_samplePath%..
set _forkRoot=%_repoRoot%\wpf
set _dotnetRoot=%_forkRoot%\.dotnet

set PATH=%PATH%;C:\Program Files (x86)\Microsoft Visual Studio\Installer
call "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\Common7\Tools\VsDevCmd.bat" -arch=x64 -no_logo > nul

set DOTNET_ROOT=%_dotnetRoot%
set DOTNET_ROOT(x86)=%_dotnetRoot%\x86
set DOTNET_MULTILEVEL_LOOKUP=0
set PATH=%DOTNET_ROOT%;%PATH%

set WpfRepoRoot=%_forkRoot%

cd /d %_samplePath%
dotnet publish ColorEmojiTest.csproj -c Release -r win-x64 -p:Platform=x64 -p:IlcUseEnvironmentalTools=true %*
echo PUBLISH_EXIT=%ERRORLEVEL%
endlocal
