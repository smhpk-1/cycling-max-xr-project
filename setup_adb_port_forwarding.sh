#!/bin/bash

# =============================================================================
# ADB Port Forwarding Setup for Unity XR ↔ Max/MSP OSC Communication
# =============================================================================
# This script sets up USB-based OSC communication between Quest and your laptop.
# Run this BEFORE starting your Unity app on the Quest.
#
# Requirements:
# - Android SDK Platform Tools (adb) installed
# - Quest connected via USB cable
# - USB debugging enabled on Quest
# =============================================================================

echo "🔌 Setting up ADB Port Forwarding for OSC over USB..."
echo ""

# Check if adb is available
if ! command -v adb &> /dev/null; then
    echo "❌ ADB not found! Please install Android SDK Platform Tools."
    echo ""
    echo "   macOS: brew install android-platform-tools"
    echo "   Or download from: https://developer.android.com/studio/releases/platform-tools"
    exit 1
fi

# Check for connected devices
echo "📱 Checking for connected Quest device..."
DEVICES=$(adb devices | grep -v "List" | grep "device$")

if [ -z "$DEVICES" ]; then
    echo "❌ No Quest device found!"
    echo ""
    echo "   Make sure:"
    echo "   1. Quest is connected via USB cable"
    echo "   2. USB debugging is enabled in Quest settings"
    echo "   3. You've allowed USB debugging when prompted on Quest"
    exit 1
fi

echo "✅ Quest device found!"
echo ""

# Port configuration (must match your Unity OSCManager settings)
UNITY_TO_MAX_PORT=8000  # Quest sends TO this port on laptop
MAX_TO_UNITY_PORT=9000  # Quest receives FROM this port

echo "🔧 Setting up port forwarding..."
echo ""

# Forward port for Unity → Max (Quest sends data to laptop)
# 'reverse' means: laptop:8000 ← Quest:8000
echo "   Unity → Max: Forwarding port $UNITY_TO_MAX_PORT..."
adb reverse tcp:$UNITY_TO_MAX_PORT tcp:$UNITY_TO_MAX_PORT

if [ $? -eq 0 ]; then
    echo "   ✅ Port $UNITY_TO_MAX_PORT forwarded (Unity → Max)"
else
    echo "   ❌ Failed to forward port $UNITY_TO_MAX_PORT"
fi

# Forward port for Max → Unity (Quest receives data from laptop)
# 'forward' means: laptop sends to Quest
echo "   Max → Unity: Forwarding port $MAX_TO_UNITY_PORT..."
adb forward tcp:$MAX_TO_UNITY_PORT tcp:$MAX_TO_UNITY_PORT

if [ $? -eq 0 ]; then
    echo "   ✅ Port $MAX_TO_UNITY_PORT forwarded (Max → Unity)"
else
    echo "   ❌ Failed to forward port $MAX_TO_UNITY_PORT"
fi

echo ""
echo "=============================================="
echo "✅ ADB Port Forwarding Setup Complete!"
echo "=============================================="
echo ""
echo "📡 Port Configuration:"
echo "   Quest → Max/MSP: localhost:$UNITY_TO_MAX_PORT"
echo "   Max/MSP → Quest: localhost:$MAX_TO_UNITY_PORT"
echo ""
echo "📋 Next Steps:"
echo "   1. Open Max/MSP and load UnityXR_OSC_Template.maxpat"
echo "   2. Start your Unity app on the Quest"
echo "   3. OSC data will flow through the USB cable!"
echo ""
echo "💡 Tip: Keep this terminal open while using the app."
echo "   Run this script again if you reconnect the Quest."
echo ""

# Optional: Show current port forwarding status
echo "📊 Current ADB Port Forwarding Status:"
echo "   Reverse (Quest → Laptop):"
adb reverse --list
echo "   Forward (Laptop → Quest):"
adb forward --list
