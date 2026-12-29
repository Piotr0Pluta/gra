using UnityEngine;
using Game.Progression;

namespace Game.SkateShop.UI
{
    public class ProfileAutoSaver : MonoBehaviour
    {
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
