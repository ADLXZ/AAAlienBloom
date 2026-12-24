@echo off
setlocal
pushd "%~dp0"
set "fx=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
"%fx%\csc.exe" /nologo /target:winexe /out:Bloom.exe /r:System.Web.Extensions.dll /lib:"%fx%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll,UIAutomationClient.dll,UIAutomationTypes.dll Bloom.cs
popd
