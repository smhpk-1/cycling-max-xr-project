# 🚀 Quick Start Guide: Unity XR ↔ Max/MSP OSC

## Step-by-Step Setup (10 minutes)

---

## PART 1: Unity Setup (5 min)

### Step 1.1: Open Project in Unity
1. Open Unity Hub
2. Open this project: `cycling-max-xr-project`
3. Wait for Unity to compile scripts (first time takes a few minutes)

### Step 1.2: Install extOSC Package
If you see a popup about OpenUPM packages, click "Add".

If not, install manually:
1. Go to `Window > Package Manager`
2. Click `+` (top left) → `Add package by name`
3. Enter: `com.iam1337.extosc`
4. Click Add

### Step 1.3: Set Up Your Scene (One-Click!)
1. Open your scene: `Assets/Scenes/BasicScene.unity`
2. Go to menu: `Tools > OSC Setup > Setup Current Scene for OSC`
3. Done! This creates:
   - ✅ OSCManager (handles all communication)
   - ✅ XRHandTrackingOSCSender (on XR Origin)
   - ✅ XRControllerOSCSender (on XR Origin)
   - ✅ Demo reactive sphere (to test audio response)

### Step 1.4: Verify Setup
Check your Hierarchy window:
```
Hierarchy:
├── OSCManager          ← New! Handles OSC
├── XR Origin (XR Rig)  ← Should have tracking scripts
└── OSC_ReactiveDemo    ← New! Demo sphere
```

---

## PART 2: Max/MSP Setup (2 min)

### Step 2.1: Open the Max Patch
1. Open Max/MSP
2. File > Open: `Assets/MaxPatches/UnityXR_OSC_Template.maxpat`
3. Switch to Presentation Mode (`⌘ + Shift + E` or View > Presentation)

### Step 2.2: Enable Audio
1. Turn ON the audio toggle (top left in the patch)
2. You should see the amplitude meter responding to your mic

---

## PART 3: USB Connection (2 min)

### Step 3.1: Connect Quest
1. Connect Quest 3S to laptop via USB-C cable
2. Put on headset and accept "Allow USB Debugging" prompt

### Step 3.2: Run Port Forwarding
Open Terminal in this project folder and run:
```bash
./setup_adb_port_forwarding.sh
```

You should see:
```
✅ Port 8000 forwarded (Unity → Max)
✅ Port 9000 forwarded (Max → Unity)
```

### Step 3.3: Build & Run
Back in Unity:
1. `File > Build Settings`
2. Make sure Android is selected
3. Click `Build and Run`
4. Choose a filename and wait for build

---

## PART 4: Test It! (1 min)

### In the Quest:
- Put on headset
- Hold up your hands (tracked)
- Move hands around

### In Max/MSP:
- You should see Left/Right Hand X Y Z values updating!
- Pinch meters should respond to pinch gestures

### Test Audio Response:
1. In Max, drag the Color slider - should change sphere color in VR
2. Press the Beat button - sphere should pulse
3. Toggle Auto Beat and set BPM - sphere pulses rhythmically
4. Toggle Audio ON and make sounds - amplitude affects sphere size

---

## ✅ Success Checklist

- [ ] Unity project opens without errors
- [ ] extOSC package installed
- [ ] OSCManager exists in scene
- [ ] XR Origin has tracking sender scripts
- [ ] Max patch opens and audio works
- [ ] ADB port forwarding running
- [ ] Quest connected via USB
- [ ] Hand tracking data appears in Max
- [ ] Color/Beat changes appear in Unity

---

## 🔧 Troubleshooting

### "No hand data in Max"
- Is Quest connected? Run `adb devices`
- Did you run the port forwarding script?
- Is the Unity app running on Quest?

### "extOSC not found"
- Refresh Package Manager (click refresh icon)
- Try: `Window > Package Manager > + > Add package from git URL`
- Enter: `https://github.com/Iam1337/extOSC.git`

### "OSC Setup menu missing"
- Check Console for script errors
- Delete `Library` folder and reopen Unity

### "Sphere doesn't react to audio"
- Is OSCManager connected? (check Unity console for ✅ message)
- Is Max sending data? (check udpsend object)
- Does sphere have OSCVisualResponder component?

---

## 📁 Files Created by Setup

```
Assets/Scripts/
├── OSC/
│   ├── OSCManager.cs           # Main OSC communication
│   ├── OSCAddressConfig.cs     # All OSC addresses
│   ├── OSCMessageHandler.cs    # Event binding
│   ├── OSCConnectionConfig.cs  # USB/WiFi settings
│   └── Editor/
│       └── OSCSceneSetupEditor.cs  # One-click setup
├── VR/
│   ├── XRHandTrackingOSCSender.cs  # Hand → Max
│   └── XRControllerOSCSender.cs    # Controller → Max
└── Max/
    └── OSCVisualResponder.cs   # Audio → Visuals

Assets/MaxPatches/
└── UnityXR_OSC_Template.maxpat # Max patch
```

---

## 🎓 Next Steps

Once basic setup works, you can:

1. **Add more reactive objects**
   - Add `OSCVisualResponder` to any object
   - Customize amplitude/beat/color response

2. **Create complex audio analysis in Max**
   - Add FFT for frequency analysis
   - Add onset detection
   - Add pitch tracking

3. **Map hand gestures to sounds**
   - Use pinch value to control filter cutoff
   - Use hand position for spatialization
   - Use head position for reverb mix

4. **Build interactive instruments**
   - Virtual drum kit responding to hand hits
   - Theremin-style using hand distance
   - Gesture-controlled synthesizer

Happy creating! 🎵🥽
