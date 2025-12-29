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
    "rect": [100, 100, 1200, 800],
    "bglocked": 0,
    "openinpresentation": 0,
    "default_fontsize": 12.0,
    "default_fontface": 0,
    "default_fontname": "Arial",
    "gridonopen": 1,
    "gridsize": [15.0, 15.0],
    "gridsnaponopen": 1,
    "objectsnaponopen": 1,
    "statusbarvisible": 2,
    "toolbarvisible": 1,
    "lefttoolbarpinned": 0,
    "toptoolbarpinned": 0,
    "righttoolbarpinned": 0,
    "bottomtoolbarpinned": 0,
    "toolbars_unpinned_last_save": 0,
    "tallnewobj": 0,
    "boxanimatetime": 200,
    "enablehscroll": 1,
    "enablevscroll": 1,
    "devicewidth": 0.0,
    "description": "Unity XR OSC Communication Template",
    "digest": "Receive hand tracking from Quest 3S, send audio data back to Unity",
    "tags": "OSC, Unity, VR, Quest, XR",
    "boxes": [
      {
        "box": {
          "id": "obj-1",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 30, 400, 30],
          "text": "Unity XR ↔ Max/MSP OSC Communication",
          "fontsize": 20.0,
          "fontface": 1
        }
      },
      {
        "box": {
          "id": "obj-2",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 65, 500, 20],
          "text": "Receive hand/controller tracking from Unity, send audio analysis back"
        }
      },
      {
        "box": {
          "id": "obj-separator1",
          "maxclass": "panel",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 100, 550, 3],
          "bgcolor": [0.5, 0.5, 0.5, 1.0]
        }
      },
      {
        "box": {
          "id": "obj-receive-title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 115, 300, 24],
          "text": "📥 RECEIVE FROM UNITY (Port 8000)",
          "fontsize": 14.0,
          "fontface": 1
        }
      },
      {
        "box": {
          "id": "obj-udpreceive",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [30, 145, 100, 22],
          "text": "udpreceive 8000"
        }
      },
      {
        "box": {
          "id": "obj-route-main",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 6,
          "outlettype": ["", "", "", "", "", ""],
          "patching_rect": [30, 175, 520, 22],
          "text": "route /unity/hand/left /unity/hand/right /unity/controller/left /unity/controller/right /unity/head"
        }
      },
      {
        "box": {
          "id": "obj-route-left-hand",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 3,
          "outlettype": ["", "", ""],
          "patching_rect": [30, 210, 180, 22],
          "text": "route /position /rotation /pinch"
        }
      },
      {
        "box": {
          "id": "obj-left-hand-pos",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 240, 100, 20],
          "text": "Left Hand Pos"
        }
      },
      {
        "box": {
          "id": "obj-unpack-left-pos",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 3,
          "outlettype": ["float", "float", "float"],
          "patching_rect": [30, 260, 80, 22],
          "text": "unpack f f f"
        }
      },
      {
        "box": {
          "id": "obj-left-x",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [30, 290, 50, 22]
        }
      },
      {
        "box": {
          "id": "obj-left-y",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [85, 290, 50, 22]
        }
      },
      {
        "box": {
          "id": "obj-left-z",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [140, 290, 50, 22]
        }
      },
      {
        "box": {
          "id": "obj-left-pinch",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [220, 260, 70, 22]
        }
      },
      {
        "box": {
          "id": "obj-pinch-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [220, 240, 70, 20],
          "text": "Left Pinch"
        }
      },
      {
        "box": {
          "id": "obj-separator2",
          "maxclass": "panel",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 330, 550, 3],
          "bgcolor": [0.5, 0.5, 0.5, 1.0]
        }
      },
      {
        "box": {
          "id": "obj-send-title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 345, 300, 24],
          "text": "📤 SEND TO UNITY (Port 9000)",
          "fontsize": 14.0,
          "fontface": 1
        }
      },
      {
        "box": {
          "id": "obj-udpsend",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 580, 140, 22],
          "text": "udpsend 127.0.0.1 9000"
        }
      },
      {
        "box": {
          "id": "obj-amplitude-dial",
          "maxclass": "dial",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["float"],
          "patching_rect": [30, 375, 80, 80],
          "size": 1.0
        }
      },
      {
        "box": {
          "id": "obj-amp-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 460, 80, 20],
          "text": "Amplitude"
        }
      },
      {
        "box": {
          "id": "obj-amp-pack",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [30, 485, 180, 22],
          "text": "pak /max/audio/amplitude f"
        }
      },
      {
        "box": {
          "id": "obj-beat-button",
          "maxclass": "button",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["bang"],
          "patching_rect": [140, 405, 40, 40]
        }
      },
      {
        "box": {
          "id": "obj-beat-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [140, 450, 50, 20],
          "text": "Beat"
        }
      },
      {
        "box": {
          "id": "obj-beat-msg",
          "maxclass": "message",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [140, 485, 120, 22],
          "text": "/max/audio/beat 1"
        }
      },
      {
        "box": {
          "id": "obj-color-slider",
          "maxclass": "slider",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [280, 375, 150, 30],
          "size": 1.0
        }
      },
      {
        "box": {
          "id": "obj-color-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [280, 410, 100, 20],
          "text": "Color (Hue 0-1)"
        }
      },
      {
        "box": {
          "id": "obj-color-pack",
          "maxclass": "newobj",
          "numinlets": 2,
          "numoutlets": 1,
          "outlettype": [""],
          "patching_rect": [280, 485, 170, 22],
          "text": "pak /max/visual/color f"
        }
      },
      {
        "box": {
          "id": "obj-separator3",
          "maxclass": "panel",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 620, 550, 3],
          "bgcolor": [0.5, 0.5, 0.5, 1.0]
        }
      },
      {
        "box": {
          "id": "obj-audio-title",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [30, 635, 300, 24],
          "text": "🎵 AUDIO ANALYSIS (Example)",
          "fontsize": 14.0,
          "fontface": 1
        }
      },
      {
        "box": {
          "id": "obj-toggle-audio",
          "maxclass": "toggle",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["int"],
          "patching_rect": [30, 665, 24, 24]
        }
      },
      {
        "box": {
          "id": "obj-audio-label",
          "maxclass": "comment",
          "numinlets": 1,
          "numoutlets": 0,
          "patching_rect": [60, 665, 100, 20],
          "text": "Audio On/Off"
        }
      },
      {
        "box": {
          "id": "obj-adc",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["signal", "signal"],
          "patching_rect": [30, 695, 40, 22],
          "text": "adc~"
        }
      },
      {
        "box": {
          "id": "obj-peakamp",
          "maxclass": "newobj",
          "numinlets": 1,
          "numoutlets": 1,
          "outlettype": ["float"],
          "patching_rect": [30, 725, 80, 22],
          "text": "peakamp~ 50"
        }
      },
      {
        "box": {
          "id": "obj-amp-out",
          "maxclass": "flonum",
          "numinlets": 1,
          "numoutlets": 2,
          "outlettype": ["", "bang"],
          "patching_rect": [30, 755, 70, 22]
        }
      }
    ],
    "lines": [
      {
        "patchline": {
          "source": ["obj-udpreceive", 0],
          "destination": ["obj-route-main", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-route-main", 0],
          "destination": ["obj-route-left-hand", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-route-left-hand", 0],
          "destination": ["obj-unpack-left-pos", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-unpack-left-pos", 0],
          "destination": ["obj-left-x", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-unpack-left-pos", 1],
          "destination": ["obj-left-y", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-unpack-left-pos", 2],
          "destination": ["obj-left-z", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-route-left-hand", 2],
          "destination": ["obj-left-pinch", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-amplitude-dial", 0],
          "destination": ["obj-amp-pack", 1]
        }
      },
      {
        "patchline": {
          "source": ["obj-amp-pack", 0],
          "destination": ["obj-udpsend", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-beat-button", 0],
          "destination": ["obj-beat-msg", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-beat-msg", 0],
          "destination": ["obj-udpsend", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-color-slider", 0],
          "destination": ["obj-color-pack", 1]
        }
      },
      {
        "patchline": {
          "source": ["obj-color-pack", 0],
          "destination": ["obj-udpsend", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-toggle-audio", 0],
          "destination": ["obj-adc", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-adc", 0],
          "destination": ["obj-peakamp", 0]
        }
      },
      {
        "patchline": {
          "source": ["obj-peakamp", 0],
          "destination": ["obj-amp-out", 0]
        }
      }
    ]
  }
}
