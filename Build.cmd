@echo off
cd /d "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
"%fx%\csc.exe" /nologo /target:winexe /out:OrbitTranslate.exe /r:System.Web.Extensions.dll /r:"%fx%\WPF\WindowsBase.dll" /r:"%fx%\WPF\UIAutomationClient.dll" /r:"%fx%\WPF\UIAutomationTypes.dll" Orbit.cs
