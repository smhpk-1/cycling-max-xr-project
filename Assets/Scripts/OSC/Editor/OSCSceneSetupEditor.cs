using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Editor utility to set up OSC communication in any scene with one click
/// </summary>
public class OSCSceneSetupEditor : EditorWindow
{
    [MenuItem("Tools/OSC Setup/Setup Current Scene for OSC")]
    public static void SetupCurrentScene()
    {
        // 1. Create OSC Manager
        CreateOSCManager();
        
        // 2. Find XR Origin and add senders
        SetupXROrigin();
        
        // 3. Create a demo reactive object
        CreateDemoReactiveObject();
        
        Debug.Log("✅ OSC Scene Setup Complete!");
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    [MenuItem("Tools/OSC Setup/Create OSC Manager Only")]
    public static void CreateOSCManagerOnly()
    {
        CreateOSCManager();
    }

    [MenuItem("Tools/OSC Setup/Add XR Tracking Senders")]
    public static void AddXRTrackingSenders()
    {
        SetupXROrigin();
    }

    private static void CreateOSCManager()
    {
        // Check if OSCManager already exists
        var existingManager = Object.FindObjectOfType<OSCManager>();
        if (existingManager != null)
        {
            Debug.Log("OSCManager already exists in scene");
            Selection.activeGameObject = existingManager.gameObject;
            return;
        }

        // Create new OSCManager
        GameObject oscManagerGO = new GameObject("OSCManager");
        oscManagerGO.AddComponent<OSCManager>();
        
        // Position at origin
        oscManagerGO.transform.position = Vector3.zero;
        
        Debug.Log("✅ Created OSCManager");
        Selection.activeGameObject = oscManagerGO;
        Undo.RegisterCreatedObjectUndo(oscManagerGO, "Create OSCManager");
    }

    private static void SetupXROrigin()
    {
        // Find XR Origin
        var xrOrigin = Object.FindObjectOfType<Unity.XR.CoreUtils.XROrigin>();
        
        if (xrOrigin == null)
        {
            Debug.LogWarning("⚠️ No XR Origin found in scene. Please add an XR Origin first.");
            return;
        }

        // Add Hand Tracking Sender if not present
        if (xrOrigin.GetComponent<XRHandTrackingOSCSender>() == null)
        {
            xrOrigin.gameObject.AddComponent<XRHandTrackingOSCSender>();
            Debug.Log("✅ Added XRHandTrackingOSCSender to XR Origin");
        }
        else
        {
            Debug.Log("XRHandTrackingOSCSender already exists on XR Origin");
        }

        // Add Controller Sender if not present
        if (xrOrigin.GetComponent<XRControllerOSCSender>() == null)
        {
            var sender = xrOrigin.gameObject.AddComponent<XRControllerOSCSender>();
            // Auto-assign head transform
            sender.headTransform = xrOrigin.Camera?.transform;
            Debug.Log("✅ Added XRControllerOSCSender to XR Origin");
        }
        else
        {
            Debug.Log("XRControllerOSCSender already exists on XR Origin");
        }

        Selection.activeGameObject = xrOrigin.gameObject;
        Undo.RegisterCompleteObjectUndo(xrOrigin.gameObject, "Add XR Tracking Senders");
    }

    private static void CreateDemoReactiveObject()
    {
        // Check if demo object already exists
        var existing = GameObject.Find("OSC_ReactiveDemo");
        if (existing != null)
        {
            Debug.Log("Demo reactive object already exists");
            return;
        }

        // Create a sphere that responds to audio
        GameObject demoSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        demoSphere.name = "OSC_ReactiveDemo";
        demoSphere.transform.position = new Vector3(0, 1.5f, 2f); // In front of user at eye level
        demoSphere.transform.localScale = Vector3.one * 0.3f;

        // Add visual responder
        var responder = demoSphere.AddComponent<OSCVisualResponder>();
        responder.respondToAmplitude = true;
        responder.respondToBeat = true;
        responder.respondToColor = true;
        responder.respondToEmission = true;
        responder.minScale = 0.8f;
        responder.maxScale = 1.5f;
        responder.beatScaleBoost = 0.4f;

        // Create and assign an emissive material
        var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.name = "OSC_ReactiveMaterial";
        material.SetColor("_BaseColor", new Color(0.2f, 0.5f, 1f));
        material.SetColor("_EmissionColor", new Color(0.2f, 0.5f, 1f) * 2f);
        material.EnableKeyword("_EMISSION");
        demoSphere.GetComponent<Renderer>().material = material;

        Debug.Log("✅ Created demo reactive sphere at position (0, 1.5, 2)");
        Undo.RegisterCreatedObjectUndo(demoSphere, "Create Demo Reactive Object");
    }

    [MenuItem("Tools/OSC Setup/Open Documentation")]
    public static void OpenDocumentation()
    {
        // Open the README
        string readmePath = "Assets/../README.md";
        Application.OpenURL("file://" + System.IO.Path.GetFullPath(readmePath));
    }
}
