using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Game.Core;

namespace Game.WorldMap
{
    public class MissionPanel : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text stageName;
        [SerializeField] private Text district;
        [SerializeField] private Text difficulty;
        [SerializeField] private Button startButton;
        [SerializeField] private Button closeButton;

        // Preallocated difficulty strings (no concat in Update)
        private static readonly string[] DifficultyNames = { "Łatwy", "Średni", "Trudny" };

        private StageDefinition currentStage;
        private bool loading;

        private void Awake()
        {
            if (startButton != null)
                startButton.onClick.AddListener(OnStartClicked);

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);
        }

        private void OnDestroy()
        {
            if (startButton != null)
                startButton.onClick.RemoveListener(OnStartClicked);
        }

        public void Show(StageDefinition stage)
        {
            if (stage == null)
                return;

            currentStage = stage;

            // Use preallocated strings
            stageName.text = stage.DisplayName;
            district.text = stage.DistrictName;
            difficulty.text = DifficultyNames[(int)stage.Difficulty];

            gameObject.SetActive(true);
            loading = false;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            currentStage = null;
        }

        private void OnStartClicked()
        {
            if (loading || currentStage == null)
                return;

            loading = true;

            GameSessionData.Select(currentStage);
            SceneManager.LoadScene(SceneNames.PowerUpSkills);
        }
    }
}