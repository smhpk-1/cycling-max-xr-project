{
  "patcher": {
    "fileversion": 1,
    "appversion": {
      "major": 8,
      "minor": 6,
      "revision": 0,
      "architecture": "x64"
    },
    "classnamespace": "box",
    "rect": [50, 80, 1400, 900],
    "bglocked": 0,
    "openinpresentation": 1,
    "default_fontsize": 12.0,
    "default_fontface": 0,
    "default_fontname": "Arial",
    "gridonopen": 1,
    "gridsize": [15.0, 15.0],
    "gridsnaponopen": 1,
    "objectsnaponopen": 1,
    "statusbarvisible": 2,
    "toolbarvisible": 1,
    "description": "Unity XR OSC - Audio Reactive VR Control",
    "digest": "Send audio analysis to Unity VR, receive hand tracking from Quest 3S",
    "tags": "OSC, Unity, VR, Quest, XR, Audio",
    "boxes": [
      {
        "box": {
          "id": "title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [20, 20, 500, 35],
          "presentation": 1,
          "presentation_rect": [20, 15, 500, 35],
          "text": "🎵 Unity XR ↔ Max/MSP Audio Bridge",
          "fontsize": 24.0,
          "fontface": 1
        }
      },
      {
        "box": {
          "id": "subtitle",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [20, 55, 400, 20],
          "presentation": 1,
          "presentation_rect": [20, 50, 400, 20],
          "text": "USB Cable Connection (localhost) - Ports: In=8000, Out=9000"
        }
      },
      {
        "box": {
          "id": "panel-receive",
          "maxclass": "panel",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [20, 90, 400, 280],
          "presentation": 1,
          "presentation_rect": [20, 80, 400, 280],
          "bgcolor": [0.2, 0.2, 0.25, 1.0],
          "bordercolor": [0.4, 0.4, 0.5, 1.0]
        }
      },
      {
        "box": {
          "id": "receive-title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 100, 300, 24],
          "presentation": 1,
          "presentation_rect": [30, 90, 300, 24],
          "text": "📥 FROM UNITY (Hand Tracking)",
          "fontsize": 16.0,
          "fontface": 1,
          "textcolor": [0.9, 0.9, 0.9, 1.0]
        }
      },
      {
        "box": {
          "id": "udpreceive",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [30, 130, 100, 22],
          "text": "udpreceive 8000"
        }
      },
      {
        "box": {
          "id": "oscroute-main",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 4,
          "outlettype": ["", "", "", ""],
          "patching_rect": [30, 160, 350, 22],
          "text": "route /unity/hand/left /unity/hand/right /unity/head"
        }
      },
      {
        "box": {
          "id": "oscroute-left",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 4,
          "outlettype": ["", "", "", ""],
          "patching_rect": [30, 190, 200, 22],
          "text": "route /position /rotation /pinch"
        }
      },
      {
        "box": {
          "id": "left-pos-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 220, 100, 20],
          "presentation": 1,
          "presentation_rect": [30, 130, 100, 20],
          "text": "Left Hand X Y Z",
          "textcolor": [0.7, 0.7, 0.7, 1.0]
        }
      },
      {
        "box": {
          "id": "unpack-left",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 3,
          "outlettype": ["float", "float", "float"],
          "patching_rect": [30, 245, 100, 22],
          "text": "unpack f f f"
        }
      },
      {
        "box": {
          "id": "left-x",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [30, 275, 55, 22],
          "presentation": 1,
          "presentation_rect": [30, 150, 65, 22]
        }
      },
      {
        "box": {
          "id": "left-y",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [90, 275, 55, 22],
          "presentation": 1,
          "presentation_rect": [100, 150, 65, 22]
        }
      },
      {
        "box": {
          "id": "left-z",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [150, 275, 55, 22],
          "presentation": 1,
          "presentation_rect": [170, 150, 65, 22]
        }
      },
      {
        "box": {
          "id": "left-pinch-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [250, 220, 80, 20],
          "presentation": 1,
          "presentation_rect": [250, 130, 80, 20],
          "text": "Left Pinch",
          "textcolor": [0.7, 0.7, 0.7, 1.0]
        }
      },
      {
        "box": {
          "id": "left-pinch",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [250, 245, 70, 22],
          "presentation": 1,
          "presentation_rect": [250, 150, 70, 22]
        }
      },
      {
        "box": {
          "id": "left-pinch-meter",
          "maxclass": "meter~",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["float"],
          "patching_rect": [250, 275, 80, 20],
          "presentation": 1,
          "presentation_rect": [250, 175, 150, 20]
        }
      },
      {
        "box": {
          "id": "right-pos-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 310, 100, 20],
          "presentation": 1,
          "presentation_rect": [30, 210, 100, 20],
          "text": "Right Hand X Y Z",
          "textcolor": [0.7, 0.7, 0.7, 1.0]
        }
      },
      {
        "box": {
          "id": "right-x",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [30, 335, 55, 22],
          "presentation": 1,
          "presentation_rect": [30, 230, 65, 22]
        }
      },
      {
        "box": {
          "id": "right-y",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [90, 335, 55, 22],
          "presentation": 1,
          "presentation_rect": [100, 230, 65, 22]
        }
      },
      {
        "box": {
          "id": "right-z",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [150, 335, 55, 22],
          "presentation": 1,
          "presentation_rect": [170, 230, 65, 22]
        }
      },
      {
        "box": {
          "id": "right-pinch-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [250, 310, 80, 20],
          "presentation": 1,
          "presentation_rect": [250, 210, 80, 20],
          "text": "Right Pinch",
          "textcolor": [0.7, 0.7, 0.7, 1.0]
        }
      },
      {
        "box": {
          "id": "right-pinch",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [250, 335, 70, 22],
          "presentation": 1,
          "presentation_rect": [250, 230, 70, 22]
        }
      },
      {
        "box": {
          "id": "right-pinch-meter",
          "maxclass": "meter~",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["float"],
          "patching_rect": [250, 365, 80, 20],
          "presentation": 1,
          "presentation_rect": [250, 255, 150, 20]
        }
      },
      {
        "box": {
          "id": "head-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 380, 100, 20],
          "presentation": 1,
          "presentation_rect": [30, 290, 100, 20],
          "text": "Head Position",
          "textcolor": [0.7, 0.7, 0.7, 1.0]
        }
      },
      {
        "box": {
          "id": "head-x",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [30, 400, 55, 22],
          "presentation": 1,
          "presentation_rect": [30, 310, 65, 22]
        }
      },
      {
        "box": {
          "id": "head-y",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [90, 400, 55, 22],
          "presentation": 1,
          "presentation_rect": [100, 310, 65, 22]
        }
      },
      {
        "box": {
          "id": "head-z",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [150, 400, 55, 22],
          "presentation": 1,
          "presentation_rect": [170, 310, 65, 22]
        }
      },
      {
        "box": {
          "id": "panel-send",
          "maxclass": "panel",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [450, 90, 500, 350],
          "presentation": 1,
          "presentation_rect": [440, 80, 500, 350],
          "bgcolor": [0.15, 0.25, 0.2, 1.0],
          "bordercolor": [0.3, 0.5, 0.4, 1.0]
        }
      },
      {
        "box": {
          "id": "send-title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [460, 100, 300, 24],
          "presentation": 1,
          "presentation_rect": [450, 90, 300, 24],
          "text": "📤 TO UNITY (Audio Analysis)",
          "fontsize": 16.0,
          "fontface": 1,
          "textcolor": [0.9, 0.9, 0.9, 1.0]
        }
      },
      {
        "box": {
          "id": "udpsend",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [460, 400, 140, 22],
          "text": "udpsend 127.0.0.1 9000"
        }
      },
      {
        "box": {
          "id": "audio-toggle",
          "maxclass": "toggle",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["int"],
          "patching_rect": [460, 130, 30, 30],
          "presentation": 1,
          "presentation_rect": [450, 120, 30, 30]
        }
      },
      {
        "box": {
          "id": "audio-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [495, 137, 80, 20],
          "presentation": 1,
          "presentation_rect": [485, 127, 100, 20],
          "text": "Audio On/Off",
          "textcolor": [0.8, 0.8, 0.8, 1.0]
        }
      },
      {
        "box": {
          "id": "startwindow",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [460, 165, 80, 22],
          "text": "startwindow"
        }
      },
      {
        "box": {
          "id": "adc",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["signal", "signal"],
          "patching_rect": [560, 165, 50, 22],
          "text": "adc~ 1 2"
        }
      },
      {
        "box": {
          "id": "amplitude-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [460, 195, 100, 20],
          "presentation": 1,
          "presentation_rect": [450, 160, 100, 20],
          "text": "🔊 Amplitude",
          "textcolor": [0.8, 0.8, 0.8, 1.0]
        }
      },
      {
        "box": {
          "id": "peakamp",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["float"],
          "patching_rect": [560, 195, 80, 22],
          "text": "peakamp~ 50"
        }
      },
      {
        "box": {
          "id": "amplitude-meter",
          "maxclass": "meter~",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["float"],
          "patching_rect": [460, 220, 200, 25],
          "presentation": 1,
          "presentation_rect": [450, 180, 250, 30]
        }
      },
      {
        "box": {
          "id": "amplitude-num",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [560, 250, 70, 22],
          "presentation": 1,
          "presentation_rect": [710, 185, 70, 22]
        }
      },
      {
        "box": {
          "id": "amp-pak",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [560, 280, 180, 22],
          "text": "pak /max/audio/amplitude 0."
        }
      },
      {
        "box": {
          "id": "color-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [460, 315, 100, 20],
          "presentation": 1,
          "presentation_rect": [450, 225, 100, 20],
          "text": "🎨 Color (Hue)",
          "textcolor": [0.8, 0.8, 0.8, 1.0]
        }
      },
      {
        "box": {
          "id": "color-slider",
          "maxclass": "slider",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [460, 340, 300, 30],
          "presentation": 1,
          "presentation_rect": [450, 245, 300, 30],
          "size": 1.0
        }
      },
      {
        "box": {
          "id": "color-swatch",
          "maxclass": "swatch",
          "numinlets": 3,
          "numoutlets": 2,
          "outlettype": ["", "float"],
          "patching_rect": [770, 340, 80, 50],
          "presentation": 1,
          "presentation_rect": [760, 235, 80, 50]
        }
      },
      {
        "box": {
          "id": "color-pak",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [560, 375, 160, 22],
          "text": "pak /max/visual/color 0."
        }
      },
      {
        "box": {
          "id": "beat-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [770, 195, 80, 20],
          "presentation": 1,
          "presentation_rect": [790, 120, 80, 20],
          "text": "🥁 Beat",
          "textcolor": [0.8, 0.8, 0.8, 1.0]
        }
      },
      {
        "box": {
          "id": "beat-button",
          "maxclass": "button",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["bang"],
          "patching_rect": [770, 220, 60, 60],
          "presentation": 1,
          "presentation_rect": [790, 145, 60, 60],
          "bgcolor": [1.0, 0.3, 0.3, 1.0]
        }
      },
      {
        "box": {
          "id": "beat-msg",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [770, 290, 130, 22],
          "text": "/max/audio/beat 1"
        }
      },
      {
        "box": {
          "id": "metro-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [860, 195, 80, 20],
          "presentation": 1,
          "presentation_rect": [860, 120, 80, 20],
          "text": "Auto Beat",
          "textcolor": [0.8, 0.8, 0.8, 1.0]
        }
      },
      {
        "box": {
          "id": "metro-toggle",
          "maxclass": "toggle",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["int"],
          "patching_rect": [860, 220, 24, 24],
          "presentation": 1,
          "presentation_rect": [860, 145, 30, 30]
        }
      },
      {
        "box": {
          "id": "tempo-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [890, 217, 40, 20],
          "presentation": 1,
          "presentation_rect": [895, 147, 40, 20],
          "text": "BPM:",
          "textcolor": [0.8, 0.8, 0.8, 1.0]
        }
      },
      {
        "box": {
          "id": "tempo-num",
          "maxclass": "number",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [890, 240, 50, 22],
          "presentation": 1,
          "presentation_rect": [895, 180, 50, 22],
          "minimum": 30,
          "maximum": 300
        }
      },
      {
        "box": {
          "id": "tempo-to-ms",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["float"],
          "patching_rect": [890, 270, 80, 22],
          "text": "expr 60000./$f1"
        }
      },
      {
        "box": {
          "id": "metro",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": ["bang"],
          "patching_rect": [860, 300, 60, 22],
          "text": "metro 500"
        }
      },
      {
        "box": {
          "id": "status-panel",
          "maxclass": "panel",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [20, 450, 920, 50],
          "presentation": 1,
          "presentation_rect": [20, 445, 920, 50],
          "bgcolor": [0.1, 0.1, 0.15, 1.0]
        }
      },
      {
        "box": {
          "id": "status-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 460, 900, 30],
          "presentation": 1,
          "presentation_rect": [30, 455, 900, 30],
          "text": "💡 Connect Quest via USB → Run setup_adb_port_forwarding.sh → Start Unity app → Data flows here!",
          "fontsize": 14.0,
          "textcolor": [0.6, 0.8, 0.6, 1.0]
        }
      }
    ],
    "lines": [
      {
        "patchline": {
          "source": ["udpreceive", 0],
          "destination": ["oscroute-main", 0]
        }
      },
      {
        "patchline": {
          "source": ["oscroute-main", 0],
          "destination": ["oscroute-left", 0]
        }
      },
      {
        "patchline": {
          "source": ["oscroute-left", 0],
          "destination": ["unpack-left", 0]
        }
      },
      {
        "patchline": {
          "source": ["unpack-left", 0],
          "destination": ["left-x", 0]
        }
      },
      {
        "patchline": {
          "source": ["unpack-left", 1],
          "destination": ["left-y", 0]
        }
      },
      {
        "patchline": {
          "source": ["unpack-left", 2],
          "destination": ["left-z", 0]
        }
      },
      {
        "patchline": {
          "source": ["oscroute-left", 2],
          "destination": ["left-pinch", 0]
        }
      },
      {
        "patchline": {
          "source": ["audio-toggle", 0],
          "destination": ["startwindow", 0]
        }
      },
      {
        "patchline": {
          "source": ["audio-toggle", 0],
          "destination": ["adc", 0]
        }
      },
      {
        "patchline": {
          "source": ["adc", 0],
          "destination": ["peakamp", 0]
        }
      },
      {
        "patchline": {
          "source": ["adc", 0],
          "destination": ["amplitude-meter", 0]
        }
      },
      {
        "patchline": {
          "source": ["peakamp", 0],
          "destination": ["amplitude-num", 0]
        }
      },
      {
        "patchline": {
          "source": ["amplitude-num", 0],
          "destination": ["amp-pak", 1]
        }
      },
      {
        "patchline": {
          "source": ["amp-pak", 0],
          "destination": ["udpsend", 0]
        }
      },
      {
        "patchline": {
          "source": ["color-slider", 0],
          "destination": ["color-pak", 1]
        }
      },
      {
        "patchline": {
          "source": ["color-slider", 0],
          "destination": ["color-swatch", 0]
        }
      },
      {
        "patchline": {
          "source": ["color-pak", 0],
          "destination": ["udpsend", 0]
        }
      },
      {
        "patchline": {
          "source": ["beat-button", 0],
          "destination": ["beat-msg", 0]
        }
      },
      {
        "patchline": {
          "source": ["beat-msg", 0],
          "destination": ["udpsend", 0]
        }
      },
      {
        "patchline": {
          "source": ["metro-toggle", 0],
          "destination": ["metro", 0]
        }
      },
      {
        "patchline": {
          "source": ["tempo-num", 0],
          "destination": ["tempo-to-ms", 0]
        }
      },
      {
        "patchline": {
          "source": ["tempo-to-ms", 0],
          "destination": ["metro", 1]
        }
      },
      {
        "patchline": {
          "source": ["metro", 0],
          "destination": ["beat-button", 0]
        }
      }
    ],
    "parameters": {
      "tempo-num": {
        "value": 120
      }
    }
  }
}
