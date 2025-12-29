# Cycling Max XR Project

A Unity VR/AR/XR project template for Meta Quest 3S integration with Cycling '74 Max/MSP.

## 🎯 Project Purpose

This project serves as a clean template for creating XR experiences that interact with Cycling '74 Max/MSP music production software via OSC (Open Sound Control).

## 🛠️ Pre-configured Features

- ✅ **Meta Quest 3S Ready** - Android XR OpenXR configured
- ✅ **Hand Tracking** - XR Hands package with samples
- ✅ **XR Interaction Toolkit** - Ready for VR interactions
- ✅ **AR Foundation** - For mixed reality features
- ✅ **URP Rendering** - Universal Render Pipeline setup
- ✅ **OSC Communication** - extOSC library integration ready

## 📦 Included Packages

- `com.unity.xr.arfoundation` - AR Foundation
- `com.unity.xr.hands` - Hand tracking
- `com.unity.xr.interaction.toolkit` - VR interactions
- `com.unity.xr.openxr` - OpenXR runtime
- `com.unity.inputsystem` - New Input System
- `com.unity.render-pipelines.universal` - URP
- `com.iam1337.extosc` - OSC communication (via OpenUPM)

## 🚀 Getting Started

1. Open the project in Unity (2022.3 LTS or later recommended)
2. Unity will regenerate the Library folder (may take a few minutes)
3. **Install extOSC:** When prompted, or manually via Package Manager
4. Open `Assets/Scenes/BasicScene.unity` as your starting scene
5. Connect your Meta Quest 3S and build for Android

## 🔌 USB Cable Connection (Recommended)

**This project is configured for USB cable connection** - no WiFi needed!

### Why USB Cable?
- ✅ **No network required** - Works anywhere, even without WiFi
- ✅ **Ultra-low latency** - USB is much faster than WiFi (~5ms vs ~20-50ms)
- ✅ **No firewall issues** - Avoids school/corporate network restrictions
- ✅ **More reliable** - No packet loss or WiFi interference

### Setup Steps

1. **Connect Quest 3S to your laptop via USB-C cable**

2. **Enable USB debugging on Quest:**
   - Settings → System → Developer → USB Connection Dialog (Enable)
   - When you connect, accept the "Allow USB Debugging" prompt

3. **Run the ADB port forwarding script:**
   
   **macOS/Linux:**
   ```bash
   ./setup_adb_port_forwarding.sh
   ```
   
   **Windows:**
   ```batch
   setup_adb_port_forwarding.bat
   ```

4. **Start Max/MSP** with the template patch

5. **Build & Run** your Unity app to Quest

### How It Works

```
┌─────────────────┐     USB Cable      ┌─────────────────┐
│   Quest 3S      │◀═══════════════════▶│    Laptop       │
│   (Unity App)   │    ADB Tunnel      │   (Max/MSP)     │
└─────────────────┘                    └─────────────────┘
      │                                       │
      │ localhost:8000 ──────────────────────▶│ (OSC In)
      │◀────────────────────────── localhost:9000 (OSC Out)
```

ADB port forwarding creates a tunnel through the USB cable, so both Quest and your laptop 
communicate via `localhost` (`127.0.0.1`) - no network configuration needed!

---

## 🎵 Max/MSP Integration

### OSC Port Configuration

| Direction | Port | Description |
|-----------|------|-------------|
| Unity → Max | 8000 | Hand tracking, controller, head data |
| Max → Unity | 9000 | Audio analysis, visual control |

### Installing extOSC

1. Package Manager should auto-detect from OpenUPM registry
2. If not, add manually: `Window > Package Manager > + > Add package by name`
3. Enter: `com.iam1337.extosc`

### Setting Up OSC in Unity

1. Add `OSCManager` component to a persistent GameObject
2. Configure IP and ports:
   - **Max Host:** `127.0.0.1` (or your computer's IP)
   - **Send to Max Port:** `8000`
   - **Receive from Max Port:** `9000`
3. For hand tracking: Add `XRHandTrackingOSCSender` to your XR Rig
4. For controllers: Add `XRControllerOSCSender` to your XR Rig
5. For visual response: Add `OSCVisualResponder` to objects you want to react

### Starting the Max Patch

1. Open `Assets/MaxPatches/UnityXR_OSC_Template.maxpat` in Max/MSP
2. Make sure the ports match Unity configuration
3. Play your Unity scene and data should flow!

## 📡 OSC Address Reference

### Unity → Max (Tracking Data)

| Address | Data Type | Description |
|---------|-----------|-------------|
| `/unity/hand/left/position` | x, y, z floats | Left hand position |
| `/unity/hand/right/position` | x, y, z floats | Right hand position |
| `/unity/hand/left/pinch` | float 0-1 | Left pinch gesture |
| `/unity/hand/right/pinch` | float 0-1 | Right pinch gesture |
| `/unity/controller/left/trigger` | float 0-1 | Left trigger value |
| `/unity/controller/right/trigger` | float 0-1 | Right trigger value |
| `/unity/head/position` | x, y, z floats | Head/HMD position |

### Max → Unity (Visual/Audio Control)

| Address | Data Type | Description |
|---------|-----------|-------------|
| `/max/audio/amplitude` | float 0-1 | Audio amplitude |
| `/max/audio/beat` | float/trigger | Beat detection |
| `/max/visual/color` | float 0-1 | Color hue value |
| `/max/visual/scale` | float | Object scale |
| `/max/visual/particles` | float | Particle emission |

## 📂 Project Structure

```
Assets/
├── Scripts/
│   ├── OSC/                  # OSC communication scripts
│   │   ├── OSCManager.cs     # Central OSC hub
│   │   ├── OSCAddressConfig.cs # Address constants
│   │   └── OSCMessageHandler.cs # Reusable event handler
│   ├── VR/                   # VR tracking scripts
│   │   ├── XRHandTrackingOSCSender.cs
│   │   └── XRControllerOSCSender.cs
│   └── Max/                  # Max response scripts
│       └── OSCVisualResponder.cs
├── MaxPatches/               # Max/MSP patches
│   └── UnityXR_OSC_Template.maxpat
├── Samples/                  # XR Interaction Toolkit & Hands samples
├── Scenes/                   # Your scenes
├── Settings/                 # URP and XR settings
└── Prefabs/OSC/             # OSC-related prefabs
```

## 🔧 Build Settings

- **Target Platform:** Android
- **XR Plugin:** OpenXR with Meta Quest Support
- **Minimum API Level:** Android 10.0 (API level 29)

## 🐛 Troubleshooting

### No data in Max?
- Check that Unity is sending to the correct port (8000)
- Verify the `udpreceive 8000` object in Max
- Check firewall settings

### No visual response in Unity?
- Ensure OSCManager is connected (check console for ✅ messages)
- Verify Max is sending to port 9000
- Check object has `OSCVisualResponder` component

### Quest 3S hand tracking not working?
- Enable hand tracking in Quest settings
- Take off controllers (hand tracking activates when controllers are put down)
- Check that `XRHandTrackingOSCSender` is attached

## 📝 License

[Your License Here]

## 🤝 Contributing

[Your contribution guidelines]
