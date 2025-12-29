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

## 📦 Included Packages

- `com.unity.xr.arfoundation` - AR Foundation
- `com.unity.xr.hands` - Hand tracking
- `com.unity.xr.interaction.toolkit` - VR interactions
- `com.unity.xr.openxr` - OpenXR runtime
- `com.unity.inputsystem` - New Input System
- `com.unity.render-pipelines.universal` - URP

## 🚀 Getting Started

1. Open the project in Unity (2022.3 LTS or later recommended)
2. Unity will regenerate the Library folder (may take a few minutes)
3. Open `Assets/Scenes/BasicScene.unity` as your starting scene
4. Connect your Meta Quest 3S and build for Android

## 🎵 Max/MSP Integration (TODO)

For OSC communication with Max/MSP, you'll need to add:

1. **OscJack** or **extOSC** package for Unity
2. Configure OSC sender/receiver components
3. Set up Max/MSP patch with matching ports

### Recommended OSC Packages:

- [OscJack](https://github.com/keijiro/OscJack) - Lightweight OSC implementation
- [extOSC](https://github.com/Iam1337/extOSC) - Feature-rich OSC library

## 📂 Project Structure

```
Assets/
├── Samples/           # XR Interaction Toolkit & Hands samples
├── Scenes/            # Your scenes (BasicScene, SampleScene)
├── Settings/          # URP and XR settings
├── TextMesh Pro/      # Text rendering
├── VRTemplateAssets/  # VR template utilities
├── XR/                # XR configuration
└── XRI/               # XR Interaction settings
```

## 🔧 Build Settings

Target Platform: **Android**
XR Plugin: **OpenXR with Meta Quest Support**
Minimum API Level: **Android 10.0 (API level 29)**

## 📝 License

[Your License Here]

## 🤝 Contributing

[Your contribution guidelines]
