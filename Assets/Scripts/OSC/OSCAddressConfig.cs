/// <summary>
/// Centralized OSC Address configuration for Unity <-> Max/MSP communication
/// All OSC addresses used in the project should be defined here for consistency
/// </summary>
public static class OSCAddressConfig
{
    // ========================================
    // UNITY -> MAX (Sending from Unity)
    // ========================================
    
    #region Hand Tracking Addresses
    
    /// <summary>Left hand position (x, y, z)</summary>
    public const string HAND_LEFT_POSITION = "/unity/hand/left/position";
    
    /// <summary>Right hand position (x, y, z)</summary>
    public const string HAND_RIGHT_POSITION = "/unity/hand/right/position";
    
    /// <summary>Left hand rotation (quaternion x, y, z, w)</summary>
    public const string HAND_LEFT_ROTATION = "/unity/hand/left/rotation";
    
    /// <summary>Right hand rotation (quaternion x, y, z, w)</summary>
    public const string HAND_RIGHT_ROTATION = "/unity/hand/right/rotation";
    
    /// <summary>Left pinch gesture (0-1 float)</summary>
    public const string HAND_LEFT_PINCH = "/unity/hand/left/pinch";
    
    /// <summary>Right pinch gesture (0-1 float)</summary>
    public const string HAND_RIGHT_PINCH = "/unity/hand/right/pinch";
    
    /// <summary>Left grip gesture (0-1 float)</summary>
    public const string HAND_LEFT_GRIP = "/unity/hand/left/grip";
    
    /// <summary>Right grip gesture (0-1 float)</summary>
    public const string HAND_RIGHT_GRIP = "/unity/hand/right/grip";
    
    #endregion
    
    #region Controller Addresses
    
    /// <summary>Left controller position</summary>
    public const string CONTROLLER_LEFT_POSITION = "/unity/controller/left/position";
    
    /// <summary>Right controller position</summary>
    public const string CONTROLLER_RIGHT_POSITION = "/unity/controller/right/position";
    
    /// <summary>Left controller rotation</summary>
    public const string CONTROLLER_LEFT_ROTATION = "/unity/controller/left/rotation";
    
    /// <summary>Right controller rotation</summary>
    public const string CONTROLLER_RIGHT_ROTATION = "/unity/controller/right/rotation";
    
    /// <summary>Left trigger value (0-1)</summary>
    public const string CONTROLLER_LEFT_TRIGGER = "/unity/controller/left/trigger";
    
    /// <summary>Right trigger value (0-1)</summary>
    public const string CONTROLLER_RIGHT_TRIGGER = "/unity/controller/right/trigger";
    
    /// <summary>Left thumbstick (x, y)</summary>
    public const string CONTROLLER_LEFT_THUMBSTICK = "/unity/controller/left/thumbstick";
    
    /// <summary>Right thumbstick (x, y)</summary>
    public const string CONTROLLER_RIGHT_THUMBSTICK = "/unity/controller/right/thumbstick";
    
    #endregion
    
    #region Head Tracking Addresses
    
    /// <summary>Head/HMD position</summary>
    public const string HEAD_POSITION = "/unity/head/position";
    
    /// <summary>Head/HMD rotation</summary>
    public const string HEAD_ROTATION = "/unity/head/rotation";
    
    #endregion
    
    #region Interaction Addresses
    
    /// <summary>Object grabbed event</summary>
    public const string OBJECT_GRABBED = "/unity/interaction/grabbed";
    
    /// <summary>Object released event</summary>
    public const string OBJECT_RELEASED = "/unity/interaction/released";
    
    /// <summary>Collision detected</summary>
    public const string COLLISION_EVENT = "/unity/collision";
    
    /// <summary>Button press event</summary>
    public const string BUTTON_PRESSED = "/unity/button/pressed";
    
    #endregion
    
    // ========================================
    // MAX -> UNITY (Receiving in Unity)
    // ========================================
    
    #region Visual Effect Addresses
    
    /// <summary>Background color (r, g, b) 0-1 floats</summary>
    public const string VISUAL_BACKGROUND_COLOR = "/max/visual/background";
    
    /// <summary>Object color (r, g, b) 0-1 floats</summary>
    public const string VISUAL_OBJECT_COLOR = "/max/visual/color";
    
    /// <summary>Light intensity (0-1 float)</summary>
    public const string VISUAL_LIGHT_INTENSITY = "/max/visual/light";
    
    /// <summary>Particle emission rate</summary>
    public const string VISUAL_PARTICLES = "/max/visual/particles";
    
    /// <summary>Object scale multiplier</summary>
    public const string VISUAL_SCALE = "/max/visual/scale";
    
    #endregion
    
    #region Audio Analysis Addresses (from Max)
    
    /// <summary>Audio amplitude/volume (0-1)</summary>
    public const string AUDIO_AMPLITUDE = "/max/audio/amplitude";
    
    /// <summary>Audio frequency/pitch</summary>
    public const string AUDIO_FREQUENCY = "/max/audio/frequency";
    
    /// <summary>Beat detected (bang/trigger)</summary>
    public const string AUDIO_BEAT = "/max/audio/beat";
    
    /// <summary>FFT spectrum data</summary>
    public const string AUDIO_SPECTRUM = "/max/audio/spectrum";
    
    /// <summary>Audio onset detected</summary>
    public const string AUDIO_ONSET = "/max/audio/onset";
    
    #endregion
    
    #region Control Addresses (from Max)
    
    /// <summary>Play/pause command</summary>
    public const string CONTROL_PLAY = "/max/control/play";
    
    /// <summary>Reset/restart command</summary>
    public const string CONTROL_RESET = "/max/control/reset";
    
    /// <summary>Scene change command</summary>
    public const string CONTROL_SCENE = "/max/control/scene";
    
    /// <summary>Speed/tempo control</summary>
    public const string CONTROL_TEMPO = "/max/control/tempo";
    
    #endregion
    
    // ========================================
    // BIDIRECTIONAL / System
    // ========================================
    
    #region System Addresses
    
    /// <summary>Heartbeat/ping for connection check</summary>
    public const string SYSTEM_PING = "/system/ping";
    
    /// <summary>Pong response</summary>
    public const string SYSTEM_PONG = "/system/pong";
    
    /// <summary>Error message</summary>
    public const string SYSTEM_ERROR = "/system/error";
    
    /// <summary>Status message</summary>
    public const string SYSTEM_STATUS = "/system/status";
    
    #endregion
}
