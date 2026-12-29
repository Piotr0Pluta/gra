using System;
using System.IO;
using UnityEngine;

namespace Game.Progression
{
    public static class ProfileStorage
    {
        private const string FileName = "profile.json";
        private const string TempFileName = "profile.tmp";
        private const int CurrentVersion = 1;

        public static PlayerProfileData Load()
        {
            string path = Path.Combine(Application.persistentDataPath, FileName);
            if (File.Exists(path))
            {
                try
                {
                    string json = File.ReadAllText(path);
                    PlayerProfileData data = JsonUtility.FromJson<PlayerProfileData>(json);
                    if (data.version == CurrentVersion)
                    {
                        return data;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError("ProfileStorage: failed to load profile: " + ex.Message);
                }
            }

            // Fallback: nowy profil
            PlayerProfileData newData = new PlayerProfileData
            {
                version = CurrentVersion,
                level = 1,
                exp = 0,
                funds = 200,
                skillLevels = new int[3],
                ownedItemIds = new string[0],
                equippedHat = "hat_beanie",
                equippedOutfit = "outfit_basic",
                equippedBoard = "board_garage"
            };
            Save(newData);
            return newData;
        }

        public static void Save(PlayerProfileData data)
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                string tempPath = Path.Combine(Application.persistentDataPath, TempFileName);
                string finalPath = Path.Combine(Application.persistentDataPath, FileName);

                File.WriteAllText(tempPath, json);
                if (File.Exists(finalPath))
                {
                    File.Replace(tempPath, finalPath, null);
                }
                else
                {
                    File.Move(tempPath, finalPath);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("ProfileStorage: failed to save profile: " + ex.Message);
            }
        }
    }
}
