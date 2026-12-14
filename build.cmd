@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /out:SkillShelf.exe /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll Library.cs Program.cs
exit /b %errorlevel%
