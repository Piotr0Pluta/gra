using UnityEngine;
using Game.Core;
using Game.Progression;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.SkateShop.UI
{
    public class SkateShopController : MonoBehaviour
    {
        [SerializeField] private Button backButton;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackClicked);
            }
        }

        private void OnDestroy()
        {
            if (backButton != null)
            {
                backButton.onClick.RemoveListener(OnBackClicked);
            }
        }

        private void OnBackClicked()
        {
            PlayerProfile.Save();
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                PlayerProfile.Save();
            }
        }

        private void OnApplicationQuit()
        {
            PlayerProfile.Save();
        }
    }
}
