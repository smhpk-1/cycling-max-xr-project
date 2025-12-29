using UnityEngine;
using UnityEngine.XR.Hands;

/// <summary>
/// Sends hand tracking data from Quest 3S to Max/MSP via OSC
/// Works with Unity XR Hands package
/// </summary>
public class XRHandTrackingOSCSender : MonoBehaviour
{
    [Header("=== Hand Tracking Settings ===")]
    [Tooltip("How often to send hand data (per second)")]
    [Range(10, 60)]
    public int sendRate = 30;
    
    [Tooltip("Send hand position")]
    public bool sendPosition = true;
    
    [Tooltip("Send hand rotation")]
    public bool sendRotation = true;
    
    [Tooltip("Send pinch detection")]
    public bool sendPinch = true;
    
    [Tooltip("Send individual finger data")]
    public bool sendFingerData = false;

    [Header("=== Pinch Detection ===")]
    [Tooltip("Threshold for pinch gesture (0-1)")]
    [Range(0.5f, 1f)]
    public float pinchThreshold = 0.8f;

    [Header("=== Debug ===")]
    public bool showDebug = true;

    // Private variables
    private XRHandSubsystem _handSubsystem;
    private float _sendInterval;
    private float _lastSendTime;
    
    // Pinch tracking
    private float _lastLeftPinch = 0f;
    private float _lastRightPinch = 0f;

    private void Start()
    {
        _sendInterval = 1f / sendRate;
        FindHandSubsystem();
    }

    private void OnEnable()
    {
        // Try to get hand subsystem when enabled
        FindHandSubsystem();
    }

    private void FindHandSubsystem()
    {
        var subsystems = new System.Collections.Generic.List<XRHandSubsystem>();
        SubsystemManager.GetSubsystems(subsystems);
        
        if (subsystems.Count > 0)
        {
            _handSubsystem = subsystems[0];
            Debug.Log("[XRHandTrackingOSCSender] Hand subsystem found!");
        }
        else
        {
            Debug.LogWarning("[XRHandTrackingOSCSender] No hand subsystem found. Hand tracking not available.");
        }
    }

    private void Update()
    {
        if (_handSubsystem == null)
        {
            // Try to find it again (might not be ready at start)
            FindHandSubsystem();
            return;
        }

        if (Time.time - _lastSendTime < _sendInterval) return;
        _lastSendTime = Time.time;

        ProcessHand(_handSubsystem.leftHand, true);
        ProcessHand(_handSubsystem.rightHand, false);
    }

    private void ProcessHand(XRHand hand, bool isLeft)
    {
        if (!hand.isTracked) return;

        string prefix = isLeft ? "left" : "right";
        
        // Get wrist joint as "hand position"
        if (hand.GetJoint(XRHandJointID.Wrist).TryGetPose(out Pose wristPose))
        {
            if (sendPosition)
            {
                string address = isLeft ? OSCAddressConfig.HAND_LEFT_POSITION : OSCAddressConfig.HAND_RIGHT_POSITION;
                OSCManager.Instance?.SendVector3(address, wristPose.position);
            }

            if (sendRotation)
            {
                string address = isLeft ? OSCAddressConfig.HAND_LEFT_ROTATION : OSCAddressConfig.HAND_RIGHT_ROTATION;
                OSCManager.Instance?.SendQuaternion(address, wristPose.rotation);
            }
        }

        // Pinch detection (distance between thumb tip and index tip)
        if (sendPinch)
        {
            float pinchValue = CalculatePinch(hand);
            string pinchAddress = isLeft ? OSCAddressConfig.HAND_LEFT_PINCH : OSCAddressConfig.HAND_RIGHT_PINCH;
            OSCManager.Instance?.SendFloat(pinchAddress, pinchValue);
            
            // Track for debugging
            if (isLeft)
                _lastLeftPinch = pinchValue;
            else
                _lastRightPinch = pinchValue;
        }

        // Send individual finger positions if enabled
        if (sendFingerData)
        {
            SendFingerPositions(hand, isLeft);
        }
    }

    private float CalculatePinch(XRHand hand)
    {
        // Get thumb tip and index tip
        if (hand.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out Pose thumbPose) &&
            hand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out Pose indexPose))
        {
            // Calculate distance between thumb and index fingertips
            float distance = Vector3.Distance(thumbPose.position, indexPose.position);
            
            // Convert to 0-1 range (closer = higher value)
            // Typical pinch distance is 0 to about 0.1 meters
            float normalizedPinch = Mathf.Clamp01(1f - (distance / 0.1f));
            
            return normalizedPinch;
        }
        
        return 0f;
    }

    private void SendFingerPositions(XRHand hand, bool isLeft)
    {
        string handPrefix = isLeft ? "/unity/hand/left" : "/unity/hand/right";
        
        // Send each fingertip position
        SendJointPosition(hand, XRHandJointID.ThumbTip, $"{handPrefix}/thumb");
        SendJointPosition(hand, XRHandJointID.IndexTip, $"{handPrefix}/index");
        SendJointPosition(hand, XRHandJointID.MiddleTip, $"{handPrefix}/middle");
        SendJointPosition(hand, XRHandJointID.RingTip, $"{handPrefix}/ring");
        SendJointPosition(hand, XRHandJointID.LittleTip, $"{handPrefix}/pinky");
    }

    private void SendJointPosition(XRHand hand, XRHandJointID jointId, string address)
    {
        if (hand.GetJoint(jointId).TryGetPose(out Pose pose))
        {
            OSCManager.Instance?.SendVector3(address, pose.position);
        }
    }

    private void OnGUI()
    {
        if (!showDebug) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 150));
        GUILayout.BeginVertical("box");
        
        GUILayout.Label("<b>Hand Tracking OSC</b>", new GUIStyle(GUI.skin.label) { richText = true });
        
        if (_handSubsystem == null)
        {
            GUILayout.Label("⚠️ Hand subsystem not found");
        }
        else
        {
            GUILayout.Label($"Left Hand: {(_handSubsystem.leftHand.isTracked ? "✅ Tracked" : "❌ Not tracked")}");
            GUILayout.Label($"Right Hand: {(_handSubsystem.rightHand.isTracked ? "✅ Tracked" : "❌ Not tracked")}");
            GUILayout.Label($"Left Pinch: {_lastLeftPinch:F2}");
            GUILayout.Label($"Right Pinch: {_lastRightPinch:F2}");
        }
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }
}
