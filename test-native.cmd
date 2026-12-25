@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\run-native-tests.ps1" %*
if errorlevel 1 (
  echo.
  echo Native tests failed.
  exit /b 1
)
