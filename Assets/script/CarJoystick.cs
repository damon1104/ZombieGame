using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Attach this to your JoystickBackground Image.
/// Assign the Knob RectTransform and the 5 PrometeoTouchInput components.
/// </summary>
public class CarJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Joystick UI")]
    [Tooltip("The inner knob RectTransform that moves visually")]
    [SerializeField] private RectTransform knob;

    [Header("Prometeo Button Inputs")]
    [Tooltip("Same GameObject assigned in PrometeoCarController Throttle slot")]
    [SerializeField] private PrometeoTouchInput throttlePTI;
    [SerializeField] private PrometeoTouchInput reversePTI;
    [SerializeField] private PrometeoTouchInput turnLeftPTI;
    [SerializeField] private PrometeoTouchInput turnRightPTI;
    [SerializeField] private PrometeoTouchInput handbrakePTI;

    [Header("Settings")]
    [SerializeField] private float joystickRange = 80f;
    [SerializeField] private float deadzone = 0.15f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private RectTransform background;
    private Vector2 centerPoint;

    private void Awake()
    {
        background = GetComponent<RectTransform>();
        
        if (showDebugLogs)
        {
            Debug.Log("CarJoystick: Initialized");
            Debug.Log($"Knob assigned: {knob != null}");
            Debug.Log($"ThrottlePTI assigned: {throttlePTI != null}");
            Debug.Log($"ReversePTI assigned: {reversePTI != null}");
            Debug.Log($"TurnLeftPTI assigned: {turnLeftPTI != null}");
            Debug.Log($"TurnRightPTI assigned: {turnRightPTI != null}");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (showDebugLogs) Debug.Log("Joystick: Pointer Down");
        
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out centerPoint);
        Process(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Process(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (showDebugLogs) Debug.Log("Joystick: Pointer Up");
        
        if (knob != null)
            knob.anchoredPosition = Vector2.zero;
        SetButtons(false, false, false, false);
    }

    private void Process(PointerEventData eventData)
    {
        Vector2 touchPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out touchPos);

        Vector2 delta = touchPos - centerPoint;
        Vector2 input = Vector2.ClampMagnitude(delta / joystickRange, 1f);

        if (knob != null)
            knob.anchoredPosition = input * joystickRange;

        float v = Mathf.Abs(input.y) > deadzone ? input.y : 0f;
        float h = Mathf.Abs(input.x) > deadzone ? input.x : 0f;

        if (showDebugLogs)
            Debug.Log($"Joystick Input - V: {v:F2}, H: {h:F2}");

        SetButtons(v > 0f, v < 0f, h < 0f, h > 0f);
    }

    private void SetButtons(bool throttle, bool reverse, bool left, bool right)
    {
        if (throttlePTI  != null) 
        {
            throttlePTI.buttonPressed = throttle;
            if (showDebugLogs && throttle) Debug.Log("Throttle: TRUE");
        }
        
        if (reversePTI   != null) 
        {
            reversePTI.buttonPressed = reverse;
            if (showDebugLogs && reverse) Debug.Log("Reverse: TRUE");
        }
        
        if (turnLeftPTI  != null) 
        {
            turnLeftPTI.buttonPressed = left;
            if (showDebugLogs && left) Debug.Log("Turn Left: TRUE");
        }
        
        if (turnRightPTI != null) 
        {
            turnRightPTI.buttonPressed = right;
            if (showDebugLogs && right) Debug.Log("Turn Right: TRUE");
        }
        
        if (handbrakePTI != null) 
            handbrakePTI.buttonPressed = false;
    }
}