using UnityEngine;
using UnityEngine.UI;
using Game.Core;

namespace Game.UI
{
    // Odliczanie 3-2-1 przed startem biegu
    public class RunCountdown : MonoBehaviour
    {
        [SerializeField] private Text countdownText;
        [SerializeField] private GameMenu gameMenu;
        private float countdownTime;
        private int countdownValue;

        private static readonly string[] CountTexts = { "3", "2", "1" };

        void Start()
        {
            if (countdownText == null)
            {
                Debug.LogError("RunCountdown: Missing countdownText reference.");
                enabled = false;
                return;
            }

            if (gameMenu == null)
            {
                Debug.LogError("RunCountdown: Missing gameMenu reference.");
                enabled = false;
                return;
            }

            StartCountdown();
        }

        public void StartCountdown()
        {
            countdownValue = 3;
            countdownTime = 1f;
            Time.timeScale = 0f;
            UpdateText();
        }

        void Update()
        {
            if (countdownValue > 0)
            {
                countdownTime -= Time.unscaledDeltaTime;
                if (countdownTime <= 0f)
                {
                    countdownValue--;
                    if (countdownValue > 0)
                    {
                        countdownTime = 1f;
                        UpdateText();
                    }
                    else
                    {
                        Time.timeScale = 1f;
                        countdownText.gameObject.SetActive(false);
                        // Start the game after countdown
                        gameMenu.StartGame();
                    }
                }
            }
        }

        void UpdateText()
        {
            if (countdownValue >= 1 && countdownValue <= 3)
            {
                countdownText.text = CountTexts[countdownValue - 1];
                countdownText.gameObject.SetActive(true);
            }
        }
    }
}
