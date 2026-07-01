using Managers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CircularSlider : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private RectTransform handleTransform;
    [SerializeField] private bool isMusicSlider;

    [Header("Slider Settings")]
    [SerializeField, Range(0f, 1f)] public float sliderValue = 0.5f;
    [SerializeField] private float radius = 200f;
    [SerializeField] private float startAngle = 180f;
    [SerializeField] private float endAngle = 360f;  

    public UnityEvent<float> OnValueChanged;

    private RectTransform rectTransform;
    
    private bool canChange;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        sliderValue = isMusicSlider ? SoundManager.Instance.musicVolume : SoundManager.Instance.sfxVolume;
        
        UpdateSliderVisuals(sliderValue);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canChange)
        {
            UpdateSliderFromInput(eventData);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (canChange)
        {
            UpdateSliderFromInput(eventData);
        }
    }

    private void UpdateSliderFromInput(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPos);

        float angle = Mathf.Atan2(localPos.y, localPos.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360; 

        float clampedAngle = Mathf.Clamp(angle, startAngle, endAngle);

        sliderValue = (clampedAngle - startAngle) / (endAngle - startAngle);
        
        if(sliderValue < 0.01f)
            sliderValue = 0;
        
        UpdateSliderVisuals(sliderValue);
        OnValueChanged?.Invoke(sliderValue);
    }

    private void UpdateSliderVisuals(float value)
    {
        if (fillImage != null)
        {
            fillImage.fillAmount = value;
        }

        if (handleTransform != null)
        {
            float currentAngleRad = Mathf.Lerp(startAngle, endAngle, value) * Mathf.Deg2Rad;
            handleTransform.localPosition = new Vector2(Mathf.Cos(currentAngleRad) * radius, Mathf.Sin(currentAngleRad) * radius);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        canChange = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        canChange = false;
    }
}