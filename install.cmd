@echo off
setlocal

dotnet build "%~dp0RememberJumpDistance.csproj" -c Release -p:CopyToGame=true
