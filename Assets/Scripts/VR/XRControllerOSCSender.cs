using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Sends XR controller tracking data to Max/MSP via OSC
/// Attach to an XR Rig or controller manager object
/// </summary>
public class XRControllerOSCSender : MonoBehaviour
{
    [Header("=== Controller References ===")]
    [Tooltip("Left hand/controller transform")]
    public Transform leftController;
    
    [Tooltip("Right hand/controller transform")]
    public Transform rightController;
    
    [Tooltip("Head/Camera transform")]
    public Transform headTransform;

    [Header("=== Send Settings ===")]
    [Tooltip("How often to send position updates (per second)")]
    [Range(10, 90)]
    public int sendRate = 30;
    
    [Tooltip("Send position data")]
    public bool sendPosition = true;
    
    [Tooltip("Send rotation data")]
    public bool sendRotation = true;
    
    [Tooltip("Send trigger/grip values")]
    public bool sendInputs = true;
    
    [Tooltip("Send head tracking data")]
    public bool sendHeadTracking = true;

    [Header("=== Smoothing ===")]
    [Tooltip("Apply smoothing to reduce jitter")]
    public bool useSmoothing = true;
    
    [Range(0.1f, 1f)]
    public float smoothingFactor = 0.5f;

    [Header("=== Debug ===")]
    public bool showDebugGizmos = true;

    // Private variables
    private float _sendInterval;
    private float _lastSendTime;
    
    private Vector3 _smoothedLeftPos;
    private Vector3 _smoothedRightPos;
    private Quaternion _smoothedLeftRot;
    private Quaternion _smoothedRightRot;

    // Input device references
    private InputDevice _leftDevice;
    private InputDevice _rightDevice;

    private void Start()
    {
        _sendInterval = 1f / sendRate;
        
        // Try to find controllers if not assigned
        if (leftController == null || rightController == null || headTransform == null)
        {
            AutoFindXRComponents();
        }

        // Initialize smoothed values
        if (leftController != null)
        {
            _smoothedLeftPos = leftController.position;
            _smoothedLeftRot = leftController.rotation;
        }
        if (rightController != null)
        {
            _smoothedRightPos = rightController.position;
            _smoothedRightRot = rightController.rotation;
        }
    }

    private void Update()
    {
        if (Time.time - _lastSendTime < _sendInterval) return;
        _lastSendTime = Time.time;

        // Refresh input devices
        RefreshInputDevices();

        // Update smoothed values
        UpdateSmoothedValues();

        // Send data
        if (sendPosition)
        {
            SendPositionData();
        }

        if (sendRotation)
        {
            SendRotationData();
        }

        if (sendInputs)
        {
            SendInputData();
        }

        if (sendHeadTracking && headTransform != null)
        {
            SendHeadData();
        }
    }

    private void AutoFindXRComponents()
    {
        // Try to find XR Origin and controllers
        var xrOrigin = FindObjectOfType<Unity.XR.CoreUtils.XROrigin>();
        if (xrOrigin != null)
        {
            headTransform = xrOrigin.Camera?.transform;
        }

        // Find controllers by looking for XR Controller components
        var controllers = FindObjectsOfType<ActionBasedController>();
        foreach (var controller in controllers)
        {
            var inputSource = controller.GetComponent<XRBaseController>();
            if (inputSource != null)
            {
                // Check the name to determine left/right
                string name = controller.gameObject.name.ToLower();
                if (name.Contains("left"))
                {
                    leftController = controller.transform;
                }
                else if (name.Contains("right"))
                {
                    rightController = controller.transform;
                }
            }
        }

        Debug.Log($"[XRControllerOSCSender] Auto-found - Left: {leftController?.name}, Right: {rightController?.name}, Head: {headTransform?.name}");
    }

    private void RefreshInputDevices()
    {
        if (!_leftDevice.isValid)
        {
            InputDevices.GetDeviceAtXRNode(XRNode.LeftHand, out _leftDevice);
        }
        if (!_rightDevice.isValid)
        {
            InputDevices.GetDeviceAtXRNode(XRNode.RightHand, out _rightDevice);
        }
    }

    private void UpdateSmoothedValues()
    {
        if (!useSmoothing) return;

        if (leftController != null)
        {
            _smoothedLeftPos = Vector3.Lerp(_smoothedLeftPos, leftController.position, smoothingFactor);
            _smoothedLeftRot = Quaternion.Slerp(_smoothedLeftRot, leftController.rotation, smoothingFactor);
        }

        if (rightController != null)
        {
            _smoothedRightPos = Vector3.Lerp(_smoothedRightPos, rightController.position, smoothingFactor);
            _smoothedRightRot = Quaternion.Slerp(_smoothedRightRot, rightController.rotation, smoothingFactor);
        }
    }

    private void SendPositionData()
    {
        if (OSCManager.Instance == null) return;

        if (leftController != null)
        {
            Vector3 pos = useSmoothing ? _smoothedLeftPos : leftController.position;
            OSCManager.Instance.SendVector3(OSCAddressConfig.CONTROLLER_LEFT_POSITION, pos);
        }

        if (rightController != null)
        {
            Vector3 pos = useSmoothing ? _smoothedRightPos : rightController.position;
            OSCManager.Instance.SendVector3(OSCAddressConfig.CONTROLLER_RIGHT_POSITION, pos);
        }
    }

    private void SendRotationData()
    {
        if (OSCManager.Instance == null) return;

        if (leftController != null)
        {
            Quaternion rot = useSmoothing ? _smoothedLeftRot : leftController.rotation;
            OSCManager.Instance.SendQuaternion(OSCAddressConfig.CONTROLLER_LEFT_ROTATION, rot);
        }

        if (rightController != null)
        {
            Quaternion rot = useSmoothing ? _smoothedRightRot : rightController.rotation;
            OSCManager.Instance.SendQuaternion(OSCAddressConfig.CONTROLLER_RIGHT_ROTATION, rot);
        }
    }

    private void SendInputData()
    {
        if (OSCManager.Instance == null) return;

        // Left controller inputs
        if (_leftDevice.isValid)
        {
            if (_leftDevice.TryGetFeatureValue(CommonUsages.trigger, out float leftTrigger))
            {
                OSCManager.Instance.SendFloat(OSCAddressConfig.CONTROLLER_LEFT_TRIGGER, leftTrigger);
            }
            
            if (_leftDevice.TryGetFeatureValue(CommonUsages.grip, out float leftGrip))
            {
                OSCManager.Instance.SendFloat(OSCAddressConfig.HAND_LEFT_GRIP, leftGrip);
            }

            if (_leftDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 leftThumbstick))
            {
                OSCManager.Instance.SendVector3(OSCAddressConfig.CONTROLLER_LEFT_THUMBSTICK, 
                    new Vector3(leftThumbstick.x, leftThumbstick.y, 0));
            }
        }

        // Right controller inputs
        if (_rightDevice.isValid)
        {
            if (_rightDevice.TryGetFeatureValue(CommonUsages.trigger, out float rightTrigger))
            {
                OSCManager.Instance.SendFloat(OSCAddressConfig.CONTROLLER_RIGHT_TRIGGER, rightTrigger);
            }
            
            if (_rightDevice.TryGetFeatureValue(CommonUsages.grip, out float rightGrip))
            {
                OSCManager.Instance.SendFloat(OSCAddressConfig.HAND_RIGHT_GRIP, rightGrip);
            }

            if (_rightDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 rightThumbstick))
            {
                OSCManager.Instance.SendVector3(OSCAddressConfig.CONTROLLER_RIGHT_THUMBSTICK, 
                    new Vector3(rightThumbstick.x, rightThumbstick.y, 0));
            }
        }
    }

    private void SendHeadData()
    {
        if (OSCManager.Instance == null || headTransform == null) return;

        OSCManager.Instance.SendVector3(OSCAddressConfig.HEAD_POSITION, headTransform.position);
        OSCManager.Instance.SendQuaternion(OSCAddressConfig.HEAD_ROTATION, headTransform.rotation);
    }

    private void OnDrawGizmos()
    {
        if (!showDebugGizmos) return;

        // Draw controller positions
        Gizmos.color = Color.blue;
        if (leftController != null)
        {
            Gizmos.DrawWireSphere(leftController.position, 0.05f);
        }

        Gizmos.color = Color.red;
        if (rightController != null)
        {
            Gizmos.DrawWireSphere(rightController.position, 0.05f);
        }

        Gizmos.color = Color.green;
        if (headTransform != null)
        {
            Gizmos.DrawWireSphere(headTransform.position, 0.1f);
        }
    }
}
