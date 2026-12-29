using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Game.Core;

namespace Game.Menu
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button signInButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button closeSettingsButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button moduleSelectButton;
        [SerializeField] private Button moduleWorldMapButton;
        [SerializeField] private Button modulePowerUpSkillsButton;
        [SerializeField] private Button closeModuleSelectButton;
        [SerializeField] private Button skateShopButton;
        [SerializeField] private GameObject moduleSelectPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Toggle highQualityToggle;

        void Awake()
        {
            if (playButton != null)
                playButton.onClick.AddListener(OnPlayClicked);
            if (signInButton != null)
                signInButton.onClick.AddListener(OnSignInClicked);
            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);
            if (closeSettingsButton != null)
                closeSettingsButton.onClick.AddListener(OnCloseSettingsClicked);
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
            if (moduleSelectButton != null)
                moduleSelectButton.onClick.AddListener(OnModuleSelectClicked);
            if (moduleWorldMapButton != null)
                moduleWorldMapButton.onClick.AddListener(OnModuleWorldMapClicked);
            if (modulePowerUpSkillsButton != null)
                modulePowerUpSkillsButton.onClick.AddListener(OnModulePowerUpSkillsClicked);
            if (closeModuleSelectButton != null)
                closeModuleSelectButton.onClick.AddListener(OnCloseModuleSelectClicked);
            if (skateShopButton != null)
                skateShopButton.onClick.AddListener(OnSkateShopClicked);

            Time.timeScale = 1f;

            if (volumeSlider != null)
            {
                volumeSlider.value = GameSettings.Volume;
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }

            if (highQualityToggle != null)
            {
                highQualityToggle.isOn = GameSettings.HighQuality;
                highQualityToggle.onValueChanged.AddListener(OnHighQualityChanged);
            }
        }

        void OnDestroy()
        {
            if (playButton != null)
                playButton.onClick.RemoveListener(OnPlayClicked);
            if (signInButton != null)
                signInButton.onClick.RemoveListener(OnSignInClicked);
            if (settingsButton != null)
                settingsButton.onClick.RemoveListener(OnSettingsClicked);
            if (closeSettingsButton != null)
                closeSettingsButton.onClick.RemoveListener(OnCloseSettingsClicked);
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
            if (moduleSelectButton != null)
                moduleSelectButton.onClick.RemoveListener(OnModuleSelectClicked);
            if (moduleWorldMapButton != null)
                moduleWorldMapButton.onClick.RemoveListener(OnModuleWorldMapClicked);
            if (modulePowerUpSkillsButton != null)
                modulePowerUpSkillsButton.onClick.RemoveListener(OnModulePowerUpSkillsClicked);
            if (closeModuleSelectButton != null)
                closeModuleSelectButton.onClick.RemoveListener(OnCloseModuleSelectClicked);
            if (skateShopButton != null)
                skateShopButton.onClick.RemoveListener(OnSkateShopClicked);

            if (volumeSlider != null)
                volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
            if (highQualityToggle != null)
                highQualityToggle.onValueChanged.RemoveListener(OnHighQualityChanged);
        }

        void OnPlayClicked()
        {
            SceneManager.LoadScene(SceneNames.WorldMap);
        }

        void OnSignInClicked()
        {
            PlayGamesManager.Instance?.SignIn();
        }

        void OnSettingsClicked()
        {
            settingsPanel?.SetActive(true);
        }

        void OnCloseSettingsClicked()
        {
            settingsPanel?.SetActive(false);
        }

        void OnModuleSelectClicked()
        {
            if (moduleSelectPanel != null)
                moduleSelectPanel.SetActive(true);
        }

        void OnCloseModuleSelectClicked()
        {
            if (moduleSelectPanel != null)
                moduleSelectPanel.SetActive(false);
        }

        void OnModuleWorldMapClicked()
        {
            SceneManager.LoadScene(SceneNames.WorldMap);
        }

        void OnModulePowerUpSkillsClicked()
        {
            SceneManager.LoadScene(SceneNames.PowerUpSkills);
        }

        void OnSkateShopClicked()
        {
            SceneManager.LoadScene(SceneNames.SkateShop);
        }

        void OnBackClicked()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        void OnVolumeChanged(float value)
        {
            GameSettings.Volume = value;
        }

        void OnHighQualityChanged(bool value)
        {
            GameSettings.HighQuality = value;
        }
    }
}
