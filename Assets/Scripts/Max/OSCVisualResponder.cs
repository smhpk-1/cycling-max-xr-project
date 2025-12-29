using UnityEngine;

/// <summary>
/// Responds to OSC messages from Max/MSP to modify visual properties
/// Controls colors, intensity, scale based on audio analysis from Max
/// </summary>
[RequireComponent(typeof(Renderer))]
public class OSCVisualResponder : MonoBehaviour
{
    [Header("=== Color Response ===")]
    [Tooltip("Enable color changes from OSC")]
    public bool respondToColor = true;
    
    [Tooltip("OSC address for color changes")]
    public string colorAddress = OSCAddressConfig.VISUAL_OBJECT_COLOR;
    
    [Tooltip("Lerp speed for color transitions")]
    [Range(0.1f, 20f)]
    public float colorLerpSpeed = 5f;

    [Header("=== Amplitude Response ===")]
    [Tooltip("Enable scale changes from audio amplitude")]
    public bool respondToAmplitude = true;
    
    [Tooltip("OSC address for amplitude")]
    public string amplitudeAddress = OSCAddressConfig.AUDIO_AMPLITUDE;
    
    [Tooltip("Minimum scale multiplier")]
    public float minScale = 0.8f;
    
    [Tooltip("Maximum scale multiplier")]
    public float maxScale = 1.5f;
    
    [Tooltip("How quickly scale responds")]
    [Range(0.1f, 20f)]
    public float scaleLerpSpeed = 10f;

    [Header("=== Beat Response ===")]
    [Tooltip("Enable pulse on beat")]
    public bool respondToBeat = true;
    
    [Tooltip("OSC address for beat detection")]
    public string beatAddress = OSCAddressConfig.AUDIO_BEAT;
    
    [Tooltip("Scale boost on beat")]
    public float beatScaleBoost = 0.3f;
    
    [Tooltip("How quickly the beat pulse fades")]
    [Range(1f, 20f)]
    public float beatDecaySpeed = 8f;

    [Header("=== Emission Response ===")]
    [Tooltip("Enable emission intensity changes")]
    public bool respondToEmission = true;
    
    [Tooltip("Base emission color")]
    public Color baseEmissionColor = Color.white;
    
    [Tooltip("Emission intensity multiplier")]
    [Range(0f, 5f)]
    public float emissionMultiplier = 2f;

    // Private variables
    private Renderer _renderer;
    private MaterialPropertyBlock _propBlock;
    private Vector3 _originalScale;
    private Color _targetColor = Color.white;
    private Color _currentColor = Color.white;
    private float _currentAmplitude = 0f;
    private float _beatPulse = 0f;
    private float _targetAmplitude = 0f;

    private static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");
    private static readonly int BaseColorID = Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _propBlock = new MaterialPropertyBlock();
        _originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        if (OSCManager.Instance != null)
        {
            OSCManager.Instance.OnFloatReceived.AddListener(OnOSCFloatReceived);
        }
    }

    private void OnDisable()
    {
        if (OSCManager.Instance != null)
        {
            OSCManager.Instance.OnFloatReceived.RemoveListener(OnOSCFloatReceived);
        }
    }

    private void Update()
    {
        // Smooth color transition
        if (respondToColor)
        {
            _currentColor = Color.Lerp(_currentColor, _targetColor, Time.deltaTime * colorLerpSpeed);
            UpdateMaterialColor();
        }

        // Smooth amplitude response
        if (respondToAmplitude)
        {
            _currentAmplitude = Mathf.Lerp(_currentAmplitude, _targetAmplitude, Time.deltaTime * scaleLerpSpeed);
        }

        // Beat pulse decay
        if (respondToBeat)
        {
            _beatPulse = Mathf.Lerp(_beatPulse, 0f, Time.deltaTime * beatDecaySpeed);
        }

        // Apply scale
        UpdateScale();

        // Update emission
        if (respondToEmission)
        {
            UpdateEmission();
        }
    }

    private void OnOSCFloatReceived(string address, float value)
    {
        // Color response (expects 0-1 value, maps to hue)
        if (respondToColor && address == colorAddress)
        {
            _targetColor = Color.HSVToRGB(value, 0.8f, 1f);
        }

        // Amplitude response
        if (respondToAmplitude && address == amplitudeAddress)
        {
            _targetAmplitude = Mathf.Clamp01(value);
        }

        // Beat response
        if (respondToBeat && address == beatAddress)
        {
            if (value > 0.5f) // Treat as trigger
            {
                _beatPulse = beatScaleBoost;
            }
        }
    }

    /// <summary>
    /// Call this directly to set the color (e.g., from OSCMessageHandler)
    /// </summary>
    public void SetTargetColor(Color color)
    {
        _targetColor = color;
    }

    /// <summary>
    /// Set color from RGB values (0-1 range)
    /// </summary>
    public void SetColorFromRGB(float r, float g, float b)
    {
        _targetColor = new Color(r, g, b);
    }

    /// <summary>
    /// Set color from hue value (0-1 range)
    /// </summary>
    public void SetColorFromHue(float hue)
    {
        _targetColor = Color.HSVToRGB(Mathf.Clamp01(hue), 0.8f, 1f);
    }

    /// <summary>
    /// Trigger a beat pulse
    /// </summary>
    public void TriggerBeat()
    {
        _beatPulse = beatScaleBoost;
    }

    /// <summary>
    /// Set amplitude value directly
    /// </summary>
    public void SetAmplitude(float amplitude)
    {
        _targetAmplitude = Mathf.Clamp01(amplitude);
    }

    private void UpdateMaterialColor()
    {
        _renderer.GetPropertyBlock(_propBlock);
        _propBlock.SetColor(BaseColorID, _currentColor);
        _renderer.SetPropertyBlock(_propBlock);
    }

    private void UpdateScale()
    {
        float scaleMultiplier = Mathf.Lerp(minScale, maxScale, _currentAmplitude);
        scaleMultiplier += _beatPulse;
        transform.localScale = _originalScale * scaleMultiplier;
    }

    private void UpdateEmission()
    {
        float intensity = (_currentAmplitude + _beatPulse) * emissionMultiplier;
        Color emissionColor = baseEmissionColor * intensity;
        
        _renderer.GetPropertyBlock(_propBlock);
        _propBlock.SetColor(EmissionColorID, emissionColor);
        _renderer.SetPropertyBlock(_propBlock);
    }

    private void OnValidate()
    {
        // Update addresses from config if using defaults
        if (string.IsNullOrEmpty(colorAddress))
            colorAddress = OSCAddressConfig.VISUAL_OBJECT_COLOR;
        if (string.IsNullOrEmpty(amplitudeAddress))
            amplitudeAddress = OSCAddressConfig.AUDIO_AMPLITUDE;
        if (string.IsNullOrEmpty(beatAddress))
            beatAddress = OSCAddressConfig.AUDIO_BEAT;
    }
}
