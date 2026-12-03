@echo off
REM %~dp0 = this bat file's dir
call "%~dp0StopNCrunch.cmd"
taskkill /im devenv.exe /f
taskkill /im dotnet.exe /f
taskkill /im msbuild.exe /f
taskkill /im VBCSCompiler.exe /f
taskkill /im copilot-language-server.exe /f
taskkill /im Microsoft.CodeAnalysis.LanguageServer.exe /f
taskkill /im vctip.exe /f
taskkill /im dotnet.exe /f
taskkill /im vstest.console.exe /f