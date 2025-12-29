using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// OSC Manager - Central hub for OSC communication between Unity and Max/MSP
/// This is a wrapper that works with or without extOSC installed.
/// Once extOSC is installed, it will use the full functionality.
/// </summary>
public class OSCManager : MonoBehaviour
{
    #region Singleton
    private static OSCManager _instance;
    public static OSCManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<OSCManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("OSCManager");
                    _instance = go.AddComponent<OSCManager>();
                }
            }
            return _instance;
        }
    }
    #endregion

    [Header("=== OSC Configuration ===")]
    [Tooltip("IP address of the computer running Max/MSP")]
    public string maxHost = "127.0.0.1";
    
    [Tooltip("Port to SEND messages TO Max/MSP")]
    public int sendToMaxPort = 8000;
    
    [Tooltip("Port to RECEIVE messages FROM Max/MSP")]
    public int receiveFromMaxPort = 9000;

    [Header("=== Connection Settings ===")]
    [Tooltip("Auto-connect on start")]
    public bool autoConnect = true;
    
    [Tooltip("Enable debug logging")]
    public bool debugMode = true;

    [Header("=== Status ===")]
    [SerializeField] private bool _isConnected = false;
    public bool IsConnected => _isConnected;

    [Header("=== Events ===")]
    public UnityEvent OnConnected;
    public UnityEvent OnDisconnected;
    public UnityEvent<string, float> OnFloatReceived;
    public UnityEvent<string, int> OnIntReceived;
    public UnityEvent<string, string> OnStringReceived;

    #region extOSC Components (populated when extOSC is installed)
#if EXTOSC_INSTALLED
    private extOSC.OSCTransmitter _transmitter;
    private extOSC.OSCReceiver _receiver;
#endif
    #endregion

    private void Awake()
    {
        // Singleton pattern
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (autoConnect)
        {
            Connect();
        }
    }

    private void OnDestroy()
    {
        Disconnect();
    }

    /// <summary>
    /// Initialize OSC connection to Max/MSP
    /// </summary>
    public void Connect()
    {
        if (_isConnected)
        {
            LogDebug("Already connected!");
            return;
        }

#if EXTOSC_INSTALLED
        InitializeExtOSC();
#else
        LogDebug("⚠️ extOSC not installed yet. Please install via Package Manager:");
        LogDebug("   Window > Package Manager > + > Add package by name");
        LogDebug("   Package: com.iam1337.extosc");
        LogDebug("   Or run: openupm add com.iam1337.extosc");
        
        // Simulate connection for testing without extOSC
        _isConnected = true;
        OnConnected?.Invoke();
        LogDebug($"✅ OSC Manager initialized (simulation mode)");
        LogDebug($"   Send to Max: {maxHost}:{sendToMaxPort}");
        LogDebug($"   Receive from Max: port {receiveFromMaxPort}");
#endif
    }

#if EXTOSC_INSTALLED
    private void InitializeExtOSC()
    {
        // Create Transmitter (Unity -> Max)
        _transmitter = gameObject.AddComponent<extOSC.OSCTransmitter>();
        _transmitter.RemoteHost = maxHost;
        _transmitter.RemotePort = sendToMaxPort;
        _transmitter.Connect();

        // Create Receiver (Max -> Unity)  
        _receiver = gameObject.AddComponent<extOSC.OSCReceiver>();
        _receiver.LocalPort = receiveFromMaxPort;
        _receiver.Connect();

        // Bind default message handlers
        _receiver.Bind("/*", OnOSCMessageReceived);

        _isConnected = true;
        OnConnected?.Invoke();
        
        LogDebug($"✅ OSC Connected!");
        LogDebug($"   Sending to Max: {maxHost}:{sendToMaxPort}");
        LogDebug($"   Receiving from Max: port {receiveFromMaxPort}");
    }

    private void OnOSCMessageReceived(extOSC.OSCMessage message)
    {
        string address = message.Address;
        
        if (message.Values.Count > 0)
        {
            var value = message.Values[0];
            
            if (value.Type == extOSC.OSCValueType.Float)
            {
                float floatVal = value.FloatValue;
                OnFloatReceived?.Invoke(address, floatVal);
                LogDebug($"📥 Received Float: {address} = {floatVal}");
            }
            else if (value.Type == extOSC.OSCValueType.Int)
            {
                int intVal = value.IntValue;
                OnIntReceived?.Invoke(address, intVal);
                LogDebug($"📥 Received Int: {address} = {intVal}");
            }
            else if (value.Type == extOSC.OSCValueType.String)
            {
                string stringVal = value.StringValue;
                OnStringReceived?.Invoke(address, stringVal);
                LogDebug($"📥 Received String: {address} = {stringVal}");
            }
        }
    }
#endif

    /// <summary>
    /// Disconnect OSC
    /// </summary>
    public void Disconnect()
    {
        if (!_isConnected) return;

#if EXTOSC_INSTALLED
        if (_transmitter != null)
        {
            _transmitter.Close();
            Destroy(_transmitter);
        }
        if (_receiver != null)
        {
            _receiver.Close();
            Destroy(_receiver);
        }
#endif

        _isConnected = false;
        OnDisconnected?.Invoke();
        LogDebug("❌ OSC Disconnected");
    }

    #region Send Methods

    /// <summary>
    /// Send a float value to Max/MSP
    /// </summary>
    public void SendFloat(string address, float value)
    {
        if (!_isConnected)
        {
            LogDebug($"Cannot send - not connected!");
            return;
        }

#if EXTOSC_INSTALLED
        var message = new extOSC.OSCMessage(address);
        message.AddValue(extOSC.OSCValue.Float(value));
        _transmitter.Send(message);
#endif
        LogDebug($"📤 Sent Float: {address} = {value}");
    }

    /// <summary>
    /// Send an integer value to Max/MSP
    /// </summary>
    public void SendInt(string address, int value)
    {
        if (!_isConnected)
        {
            LogDebug($"Cannot send - not connected!");
            return;
        }

#if EXTOSC_INSTALLED
        var message = new extOSC.OSCMessage(address);
        message.AddValue(extOSC.OSCValue.Int(value));
        _transmitter.Send(message);
#endif
        LogDebug($"📤 Sent Int: {address} = {value}");
    }

    /// <summary>
    /// Send a string to Max/MSP
    /// </summary>
    public void SendString(string address, string value)
    {
        if (!_isConnected)
        {
            LogDebug($"Cannot send - not connected!");
            return;
        }

#if EXTOSC_INSTALLED
        var message = new extOSC.OSCMessage(address);
        message.AddValue(extOSC.OSCValue.String(value));
        _transmitter.Send(message);
#endif
        LogDebug($"📤 Sent String: {address} = {value}");
    }

    /// <summary>
    /// Send a trigger/bang to Max/MSP (no value, just address)
    /// </summary>
    public void SendTrigger(string address)
    {
        if (!_isConnected)
        {
            LogDebug($"Cannot send - not connected!");
            return;
        }

#if EXTOSC_INSTALLED
        var message = new extOSC.OSCMessage(address);
        _transmitter.Send(message);
#endif
        LogDebug($"📤 Sent Trigger: {address}");
    }

    /// <summary>
    /// Send Vector3 as three floats (x, y, z)
    /// </summary>
    public void SendVector3(string address, Vector3 value)
    {
        if (!_isConnected)
        {
            LogDebug($"Cannot send - not connected!");
            return;
        }

#if EXTOSC_INSTALLED
        var message = new extOSC.OSCMessage(address);
        message.AddValue(extOSC.OSCValue.Float(value.x));
        message.AddValue(extOSC.OSCValue.Float(value.y));
        message.AddValue(extOSC.OSCValue.Float(value.z));
        _transmitter.Send(message);
#endif
        LogDebug($"📤 Sent Vector3: {address} = ({value.x}, {value.y}, {value.z})");
    }

    /// <summary>
    /// Send Quaternion as four floats (x, y, z, w)
    /// </summary>
    public void SendQuaternion(string address, Quaternion value)
    {
        if (!_isConnected)
        {
            LogDebug($"Cannot send - not connected!");
            return;
        }

#if EXTOSC_INSTALLED
        var message = new extOSC.OSCMessage(address);
        message.AddValue(extOSC.OSCValue.Float(value.x));
        message.AddValue(extOSC.OSCValue.Float(value.y));
        message.AddValue(extOSC.OSCValue.Float(value.z));
        message.AddValue(extOSC.OSCValue.Float(value.w));
        _transmitter.Send(message);
#endif
        LogDebug($"📤 Sent Quaternion: {address}");
    }

    #endregion

    private void LogDebug(string message)
    {
        if (debugMode)
        {
            Debug.Log($"[OSCManager] {message}");
        }
    }
}
