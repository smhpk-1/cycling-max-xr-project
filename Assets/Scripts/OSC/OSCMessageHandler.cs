using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections.Generic;

/// <summary>
/// Component to handle specific OSC messages and trigger Unity events
/// Attach to any GameObject that needs to respond to OSC from Max/MSP
/// </summary>
public class OSCMessageHandler : MonoBehaviour
{
    [Serializable]
    public class OSCFloatEvent : UnityEvent<float> { }
    
    [Serializable]
    public class OSCIntEvent : UnityEvent<int> { }
    
    [Serializable]
    public class OSCStringEvent : UnityEvent<string> { }
    
    [Serializable]
    public class OSCVector3Event : UnityEvent<Vector3> { }

    [Serializable]
    public class OSCBinding
    {
        [Tooltip("OSC address to listen for (e.g., /max/audio/amplitude)")]
        public string address;
        
        [Tooltip("Expected value type")]
        public OSCValueType valueType;
        
        [Header("Events (use one based on value type)")]
        public OSCFloatEvent onFloatReceived;
        public OSCIntEvent onIntReceived;
        public OSCStringEvent onStringReceived;
        public OSCVector3Event onVector3Received;
    }

    public enum OSCValueType
    {
        Float,
        Int,
        String,
        Vector3
    }

    [Header("OSC Bindings")]
    [Tooltip("Define which OSC addresses this object responds to")]
    public List<OSCBinding> bindings = new List<OSCBinding>();

    [Header("Debug")]
    public bool showDebugLogs = false;

    private void OnEnable()
    {
        // Subscribe to OSC Manager events
        if (OSCManager.Instance != null)
        {
            OSCManager.Instance.OnFloatReceived.AddListener(HandleFloatMessage);
            OSCManager.Instance.OnIntReceived.AddListener(HandleIntMessage);
            OSCManager.Instance.OnStringReceived.AddListener(HandleStringMessage);
        }
    }

    private void OnDisable()
    {
        // Unsubscribe from OSC Manager events
        if (OSCManager.Instance != null)
        {
            OSCManager.Instance.OnFloatReceived.RemoveListener(HandleFloatMessage);
            OSCManager.Instance.OnIntReceived.RemoveListener(HandleIntMessage);
            OSCManager.Instance.OnStringReceived.RemoveListener(HandleStringMessage);
        }
    }

    private void HandleFloatMessage(string address, float value)
    {
        foreach (var binding in bindings)
        {
            if (MatchesAddress(address, binding.address))
            {
                if (binding.valueType == OSCValueType.Float)
                {
                    binding.onFloatReceived?.Invoke(value);
                    LogDebug($"Float event triggered: {address} = {value}");
                }
            }
        }
    }

    private void HandleIntMessage(string address, int value)
    {
        foreach (var binding in bindings)
        {
            if (MatchesAddress(address, binding.address))
            {
                if (binding.valueType == OSCValueType.Int)
                {
                    binding.onIntReceived?.Invoke(value);
                    LogDebug($"Int event triggered: {address} = {value}");
                }
            }
        }
    }

    private void HandleStringMessage(string address, string value)
    {
        foreach (var binding in bindings)
        {
            if (MatchesAddress(address, binding.address))
            {
                if (binding.valueType == OSCValueType.String)
                {
                    binding.onStringReceived?.Invoke(value);
                    LogDebug($"String event triggered: {address} = {value}");
                }
            }
        }
    }

    /// <summary>
    /// Check if an address matches the binding pattern
    /// Supports simple wildcard matching with *
    /// </summary>
    private bool MatchesAddress(string receivedAddress, string pattern)
    {
        // Exact match
        if (receivedAddress == pattern) return true;
        
        // Wildcard matching (simple implementation)
        if (pattern.EndsWith("/*"))
        {
            string prefix = pattern.Substring(0, pattern.Length - 1);
            return receivedAddress.StartsWith(prefix);
        }
        
        return false;
    }

    private void LogDebug(string message)
    {
        if (showDebugLogs)
        {
            Debug.Log($"[OSCMessageHandler] {gameObject.name}: {message}");
        }
    }

    #region Quick Setup Methods
    
    /// <summary>
    /// Add a binding programmatically
    /// </summary>
    public void AddFloatBinding(string address, UnityAction<float> callback)
    {
        var binding = new OSCBinding
        {
            address = address,
            valueType = OSCValueType.Float
        };
        binding.onFloatReceived = new OSCFloatEvent();
        binding.onFloatReceived.AddListener(callback);
        bindings.Add(binding);
    }
    
    public void AddIntBinding(string address, UnityAction<int> callback)
    {
        var binding = new OSCBinding
        {
            address = address,
            valueType = OSCValueType.Int
        };
        binding.onIntReceived = new OSCIntEvent();
        binding.onIntReceived.AddListener(callback);
        bindings.Add(binding);
    }
    
    public void AddStringBinding(string address, UnityAction<string> callback)
    {
        var binding = new OSCBinding
        {
            address = address,
            valueType = OSCValueType.String
        };
        binding.onStringReceived = new OSCStringEvent();
        binding.onStringReceived.AddListener(callback);
        bindings.Add(binding);
    }
    
    #endregion
}
