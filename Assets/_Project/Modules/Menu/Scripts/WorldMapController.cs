using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Game.Core;

namespace Game.Menu
{
    public class WorldMapController : MonoBehaviour
    {
        [SerializeField] private StageCatalog catalog;
        [SerializeField] private RectTransform mapRoot;
        [SerializeField] private Button nodeTemplate;
        [SerializeField] private Button backButton;

        void Awake()
        {
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
            Time.timeScale = 1f;
        }

        void OnDestroy()
        {
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
        }

        void Start()
        {
            if (catalog == null || catalog.Stages == null || mapRoot == null || nodeTemplate == null)
                return;

            foreach (StageDefinition stage in catalog.Stages)
            {
                if (stage == null)
                    continue;

                Button node = Instantiate(nodeTemplate, mapRoot);
                node.gameObject.SetActive(true);

                Text text = node.GetComponentInChildren<Text>();
                if (text != null)
                    text.text = stage.DisplayName;

                RectTransform rect = node.GetComponent<RectTransform>();
                if (rect != null)
                    rect.anchoredPosition = stage.MapPosition;

                StageDefinition stageRef = stage;
                node.onClick.AddListener(() =>
                {
                    GameSession.Select(stageRef);
                    SceneManager.LoadScene(SceneNames.EndlessRunner);
                });
            }

            if (nodeTemplate != null)
                nodeTemplate.gameObject.SetActive(false);
        }

        void OnBackClicked()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
        }
    }
}
