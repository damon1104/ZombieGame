using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    [Header("UI Reference")]
    public TMP_Text fpsText;

    [Header("Settings")]
    [Tooltip("How often to update FPS display (in seconds)")]
    public float updateInterval = 0.5f;

    [Header("Color Coding")]
    public Color goodFPS = Color.green;    // 60+ FPS
    public Color okayFPS = Color.yellow;   // 30-59 FPS
    public Color badFPS = Color.red;       // Below 30 FPS

    private float deltaTime = 0f;
    private float timeSinceUpdate = 0f;
    private int frameCount = 0;

    private void Update()
    {
        // Calculate delta time
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        frameCount++;
        timeSinceUpdate += Time.unscaledDeltaTime;

        // Update display at intervals
        if (timeSinceUpdate >= updateInterval)
        {
            float fps = frameCount / timeSinceUpdate;
            UpdateFPSDisplay(fps);
            
            frameCount = 0;
            timeSinceUpdate = 0f;
        }
    }

    private void UpdateFPSDisplay(float fps)
    {
        if (fpsText == null) return;

        // Update text
        fpsText.text = string.Format("FPS: {0:0}", fps);

        // Color code based on performance
        if (fps >= 60f)
            fpsText.color = goodFPS;
        else if (fps >= 30f)
            fpsText.color = okayFPS;
        else
            fpsText.color = badFPS;
    }
}