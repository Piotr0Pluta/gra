using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Game.Core;

namespace Game.WorldMap
{
    public class WorldMapHud : MonoBehaviour
    {
        [SerializeField] private Button backButton;

        private void Awake()
        {
            Time.timeScale = 1f;

            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
        }

        private void OnDestroy()
        {
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
        }

        private void OnBackClicked()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
        }
    }
}