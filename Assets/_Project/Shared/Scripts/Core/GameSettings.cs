using UnityEngine;
using UnityEngine.Rendering;

namespace Game.Core
{
    public static class GameSettings
    {
        private const string KeyVolume = "Audio_Volume";
        private const string KeyHighQuality = "Quality_HighQuality";

        public static float Volume
        {
            get => PlayerPrefs.GetFloat(KeyVolume, 1.0f);
            set
            {
                PlayerPrefs.SetFloat(KeyVolume, value);
                Apply();
            }
        }

        public static bool HighQuality
        {
            get => PlayerPrefs.GetInt(KeyHighQuality, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(KeyHighQuality, value ? 1 : 0);
                Apply();
            }
        }

        public static void Apply()
        {
            AudioListener.volume = Volume;
            QualitySettings.SetQualityLevel(HighQuality ? 1 : 0, true);
        }

        public static void Save()
        {
            PlayerPrefs.Save();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ApplyOnLoad()
        {
            Apply();
        }
    }
}
