using UnityEngine;
using System;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Konfiguracja Bonusow")]
    public class KonfiguracjaBonusow : ScriptableObject
    {
        [System.Serializable]
        public struct OpisBonusu
        {
            public TypBonusu typ;
            public BonusNaDrodze prefab;
            public Color kolorZnaku;
            public Sprite ikonaUI;
        }

        [SerializeField] private OpisBonusu[] bonusy = new OpisBonusu[3];

        [Header("Stany HUD")]
        [Tooltip("Zielony kolor koła aktywnego")] [SerializeField] private Color kolorAktywny = new Color(0.20f, 0.85f, 0.30f, 1f);
        [Tooltip("Szary kolor koła nieaktywnego")] [SerializeField] private Color kolorNieaktywny = new Color(0.55f, 0.55f, 0.55f, 0.55f);
        [Tooltip("Szary kolor znaku nieaktywnego")] [SerializeField] private Color kolorZnakuNieaktywnego = new Color(0.60f, 0.60f, 0.60f, 0.60f);

        [Header("Fizyka i renderowanie")]
        [Tooltip("Obrys kolizji (szerokosc, wysokosc, glebokosc)")] [SerializeField] private Vector3 obrysKolizji = new Vector3(0.7f, 0.8f, 0.7f);
        [Tooltip("Prędkość obrotu w stopniach na sekundę")] [SerializeField] private float predkoscObrotu = 90f;
        [Tooltip("Wysokość nad drogą [y]")] [SerializeField] private float wysokoscNadDroga = 0.90f;

        [Header("Ustawienia puli")]
        [Tooltip("Rozgrzanie puli (liczba obiektów)")] [SerializeField] private int rozgrzaniePuli = 2;
        [Tooltip("Maksymalna liczba obiektów w puli")] [SerializeField] private int maksPuli = 8;

        public OpisBonusu Opis(TypBonusu typ)
        {
            return bonusy[(int)typ];
        }

        public Color KolorAktywny => kolorAktywny;
        public Color KolorNieaktywny => kolorNieaktywny;
        public Color KolorZnakuNieaktywnego => kolorZnakuNieaktywnego;
        public Vector3 ObrysKolizji => obrysKolizji;
        public float PredkoscObrotu => predkoscObrotu;
        public float WysokoscNadDroga => wysokoscNadDroga;
        public int RozgrzaniePuli => rozgrzaniePuli;
        public int MaksPuli => maksPuli;

        void OnValidate()
        {
            if (bonusy.Length != 3)
            {
                Debug.LogWarning($@"KonfiguracjaBonusow: bonusy.Length = {bonusy.Length}, oczekiwano 3.", this);
            }

            for (int i = 0; i < bonusy.Length; i++)
            {
                if (bonusy[i].typ != (TypBonusu)i)
                {
                    Debug.LogWarning($@"KonfiguracjaBonusow: bonusy[{i}].typ = {bonusy[i].typ}, oczekiwano {(TypBonusu)i}.", this);
                }
            }
        }
    }
}
