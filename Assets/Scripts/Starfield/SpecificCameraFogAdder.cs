using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Class to apply fog settings for a specific camera using the URP. Assign your `_cameraToModify` and change the
/// settings as required.
/// </summary>
public class SpecificCameraFogAdder : MonoBehaviour
{
    /// <summary>
    /// Camera and fog settings.
    /// </summary>
    [SerializeField] private Camera _cameraToModify;
    [SerializeField] private bool   _applyFog         = true;
    [SerializeField] private Color  _fogColor         = Color.black;
    [SerializeField] private float  _fogDensity       = 0.02f;
    [SerializeField] private FogMode _fogMode         = FogMode.ExponentialSquared;
    [SerializeField] private float  _fogStartDistance = 90f;
    [SerializeField] private float  _fogSEndDistance  = 100f;
    
    /// <summary>
    /// Holders for previous values - we grab these, set our new values for THIS camera, and then re-set the previous values.
    /// </summary>
    private bool previousApplyFog;
    private Color previousFogColour;
    private float previousFogDensity;
    private FogMode previousFogMode;
    private float previousFogStartDistance;
    private float previousFogEndDistance;

    /// <summary>
    /// Unity Start hook.
    /// </summary>
    void Start()
    {
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering   += OnEndCameraRendering;
    }

    /// <summary>
    /// Event driven method to adjust the camera fog settings.
    /// </summary>
    /// <param name="src">The render context.</param>
    /// <param name="camera">The camera under consideration.</param>
    void OnBeginCameraRendering(ScriptableRenderContext src, Camera camera)
    {
        // ONLY apply these settings to the specified camera
        if (_cameraToModify != camera) return;

        // Store the original camera fog settings
        previousApplyFog         = RenderSettings.fog;
        previousFogColour        = RenderSettings.fogColor;
        previousFogDensity       = RenderSettings.fogDensity;
        previousFogMode          = RenderSettings.fogMode;
        previousFogStartDistance = RenderSettings.fogStartDistance;
        previousFogEndDistance   = RenderSettings.fogEndDistance;
        
        // Apply desired settings
        RenderSettings.fog              = _applyFog;
        RenderSettings.fogColor         = _fogColor;
        RenderSettings.fogDensity       = _fogDensity;
        RenderSettings.fogMode          = _fogMode;
        RenderSettings.fogStartDistance = _fogStartDistance;
        RenderSettings.fogEndDistance   = _fogSEndDistance;
    }
    
    /// <summary>
    /// Event driven method to reset the camera fog settings to their previous values.
    /// </summary>
    /// <param name="src">The render context.</param>
    /// <param name="camera">The camera under consideration.</param>
    void OnEndCameraRendering(ScriptableRenderContext src, Camera camera)
    {
        // ONLY apply these settings to the specified camera
        if (_cameraToModify != camera) return;

        // Restore the original settings
        RenderSettings.fog              = previousApplyFog;
        RenderSettings.fogColor         = previousFogColour;
        RenderSettings.fogDensity       = previousFogDensity;
        RenderSettings.fogMode          = previousFogMode;
        RenderSettings.fogStartDistance = previousFogStartDistance;
        RenderSettings.fogEndDistance   = previousFogEndDistance;
    }

    /// <summary>
    /// Unity OnDestroy hook to unregister the begin & end camera rendering methods.
    /// </summary>
    private void OnDestroy()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering   -= OnEndCameraRendering;
    }
}
