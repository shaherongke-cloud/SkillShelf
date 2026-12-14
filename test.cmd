@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /out:Tests.exe /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll Library.cs Tests.cs
if errorlevel 1 exit /b 1
Tests.exe
