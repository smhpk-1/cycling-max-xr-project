using UnityEngine;

/// <summary>
/// OSC Connection Configuration
/// Supports both USB (via ADB port forwarding) and WiFi connections
/// </summary>
[CreateAssetMenu(fileName = "OSCConnectionConfig", menuName = "OSC/Connection Config")]
public class OSCConnectionConfig : ScriptableObject
{
    [Header("=== Connection Mode ===")]
    [Tooltip("USB: Uses localhost (127.0.0.1) with ADB port forwarding\nWiFi: Uses specified IP address")]
    public ConnectionMode connectionMode = ConnectionMode.USB_Cable;

    public enum ConnectionMode
    {
        [Tooltip("Use ADB port forwarding over USB cable - recommended for low latency")]
        USB_Cable,
        
        [Tooltip("Use WiFi network - requires same network as Max computer")]
        WiFi_Network
    }

    [Header("=== USB Cable Settings (Recommended) ===")]
    [Tooltip("When using USB, OSC goes through ADB port forwarding to localhost")]
    public string usbHost = "127.0.0.1";

    [Header("=== WiFi Settings ===")]
    [Tooltip("IP address of the computer running Max/MSP (only used in WiFi mode)")]
    public string wifiHost = "192.168.1.100";

    [Header("=== Port Configuration ===")]
    [Tooltip("Port to SEND messages TO Max/MSP")]
    public int sendToMaxPort = 8000;
    
    [Tooltip("Port to RECEIVE messages FROM Max/MSP")]
    public int receiveFromMaxPort = 9000;

    /// <summary>
    /// Gets the appropriate host based on connection mode
    /// </summary>
    public string GetHost()
    {
        return connectionMode == ConnectionMode.USB_Cable ? usbHost : wifiHost;
    }

    /// <summary>
    /// Returns true if using USB cable connection
    /// </summary>
    public bool IsUsingUSB => connectionMode == ConnectionMode.USB_Cable;
}
