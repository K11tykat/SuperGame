using UnityEngine;
using UnityEngine.UI;

namespace MyGame
{
    public class GameSettingsMenu : MonoBehaviour
    {
        [Header("Элементы UI настроек")]
        [Tooltip("Чекбокс полноэкранного режима.")]
        public Toggle fullscreenToggle;

        [Tooltip("Слайдер чувствительности мыши.")]
        public Slider mouseSensitivitySlider;

        [Header("Значения по умолчанию (при первом запуске)")]
        [Tooltip("Включён ли полноэкранный режим по умолчанию.")]
        public bool defaultFullscreen = true;

        [Tooltip("Чувствительность мыши по умолчанию.")]
        public float defaultSensitivity = 1.0f;

        [Tooltip("Минимальное значение чувствительности мыши.")]
        public float minSensitivity = 0.1f;

        [Tooltip("Максимальное значение чувствительности мыши.")]
        public float maxSensitivity = 5.0f;

        public static float MouseSensitivity { get; private set; } = 1.0f;

        private const string FullscreenKey = "Settings_Fullscreen";
        private const string SensitivityKey = "Settings_MouseSensitivity";

        private bool currentFullscreen;
        private bool isSyncingUI;

        private void Awake()
        {
            ApplySavedSettings();
        }

        private void OnEnable()
        {
            SyncUI();
        }

        public void ApplySavedSettings()
        {
            currentFullscreen = PlayerPrefs.GetInt(FullscreenKey, defaultFullscreen ? 1 : 0) == 1;

            float clampedDefaultSens = Mathf.Clamp(defaultSensitivity, minSensitivity, maxSensitivity);
            float savedSensitivity = PlayerPrefs.GetFloat(SensitivityKey, clampedDefaultSens);
            savedSensitivity = Mathf.Clamp(savedSensitivity, minSensitivity, maxSensitivity);

            Screen.fullScreenMode = currentFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            MouseSensitivity = savedSensitivity;
        }

        public void SyncUI()
        {
            isSyncingUI = true;

            if (fullscreenToggle != null)
            {
                fullscreenToggle.SetIsOnWithoutNotify(currentFullscreen);
            }

            if (mouseSensitivitySlider != null)
            {
                mouseSensitivitySlider.minValue = minSensitivity;
                mouseSensitivitySlider.maxValue = maxSensitivity;
                mouseSensitivitySlider.SetValueWithoutNotify(MouseSensitivity);
            }

            isSyncingUI = false;
        }

        public void SetFullscreen(bool isFullscreen)
        {
            if (isSyncingUI)
            {
                return;
            }

            currentFullscreen = isFullscreen;
            Screen.fullScreenMode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void SetMouseSensitivity(float sensitivity)
        {
            if (isSyncingUI)
            {
                return;
            }

            float clamped = Mathf.Clamp(sensitivity, minSensitivity, maxSensitivity);
            MouseSensitivity = clamped;
            PlayerPrefs.SetFloat(SensitivityKey, clamped);
            PlayerPrefs.Save();
        }
    }
}