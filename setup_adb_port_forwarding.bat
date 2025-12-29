@echo off
REM =============================================================================
REM ADB Port Forwarding Setup for Unity XR - Max/MSP OSC Communication (Windows)
REM =============================================================================
REM Run this BEFORE starting your Unity app on the Quest.
REM =============================================================================

echo.
echo ===================================================
echo   ADB Port Forwarding for OSC over USB Cable
echo ===================================================
echo.

REM Check for connected devices
echo Checking for connected Quest device...
adb devices | findstr /C:"device" > nul
if errorlevel 1 (
    echo.
    echo ERROR: No Quest device found!
    echo.
    echo Make sure:
    echo   1. Quest is connected via USB cable
    echo   2. USB debugging is enabled in Quest settings
    echo   3. You allowed USB debugging when prompted on Quest
    echo.
    pause
    exit /b 1
)

echo Quest device found!
echo.

REM Port configuration
set UNITY_TO_MAX_PORT=8000
set MAX_TO_UNITY_PORT=9000

echo Setting up port forwarding...
echo.

REM Unity to Max (Quest sends to laptop)
echo   Unity - Max: Forwarding port %UNITY_TO_MAX_PORT%...
adb reverse tcp:%UNITY_TO_MAX_PORT% tcp:%UNITY_TO_MAX_PORT%

REM Max to Unity (Laptop sends to Quest)  
echo   Max - Unity: Forwarding port %MAX_TO_UNITY_PORT%...
adb forward tcp:%MAX_TO_UNITY_PORT% tcp:%MAX_TO_UNITY_PORT%

echo.
echo ===================================================
echo   Port Forwarding Setup Complete!
echo ===================================================
echo.
echo Port Configuration:
echo   Quest to Max/MSP: localhost:%UNITY_TO_MAX_PORT%
echo   Max/MSP to Quest: localhost:%MAX_TO_UNITY_PORT%
echo.
echo Next Steps:
echo   1. Open Max/MSP and load UnityXR_OSC_Template.maxpat
echo   2. Start your Unity app on the Quest
echo   3. OSC data will flow through the USB cable!
echo.
echo Keep this window open while using the app.
echo.
pause
