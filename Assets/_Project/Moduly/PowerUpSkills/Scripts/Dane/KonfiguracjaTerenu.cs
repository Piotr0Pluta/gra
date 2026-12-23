using UnityEngine;
using Game.Sceneria;

// Konfiguracja terenu dla systemu dynamicznego
namespace Game.Sceneria
{
    [System.Serializable]
    public struct WariantSegmentu
    {
        public GameObject prefab;
        public float waga;
        public int rozmiarPuli;
    }

    [CreateAssetMenu(menuName = "Game/Konfiguracja Terenu")]
    public class KonfiguracjaTerenu : ScriptableObject
    {
        [SerializeField]
        private float dlugoscSegmentu = 22f;

        [SerializeField]
        private float offsetOdDrogi = 2.5f;

        [SerializeField]
        private int zapasPrzod = 3;

        [SerializeField]
        private WariantSegmentu[] warianty;

        [SerializeField]
        private float szansaObsadzeniaPunktu = 0.6f;

        [SerializeField]
        private int maxDrzewNaSegment = 8;

        public float DlugoscSegmentu => dlugoscSegmentu;

        public float OffsetOdDrogi => offsetOdDrogi;

        public int ZapasPrzod => zapasPrzod;

        public WariantSegmentu[] Warianty => warianty;

        public float SzansaObsadzeniaPunktu => szansaObsadzeniaPunktu;

        public int MaxDrzewNaSegment => maxDrzewNaSegment;

#if UNITY_EDITOR
        void OnValidate()
        {
            if (dlugoscSegmentu < 20f)
            {
                dlugoscSegmentu = 20f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (dlugoscSegmentu > 25f)
            {
                dlugoscSegmentu = 25f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (offsetOdDrogi < 0f)
            {
                offsetOdDrogi = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (zapasPrzod < 1)
            {
                zapasPrzod = 1;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (szansaObsadzeniaPunktu < 0f)
            {
                szansaObsadzeniaPunktu = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (szansaObsadzeniaPunktu > 1f)
            {
                szansaObsadzeniaPunktu = 1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (maxDrzewNaSegment < 0)
            {
                maxDrzewNaSegment = 0;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (warianty != null && warianty.Length > 0)
            {
                float sumaWag = 0f;
                for (int i = 0; i < warianty.Length; i++)
                {
                    sumaWag += warianty[i].waga;

                    if (warianty[i].waga <= 0f)
                    {
                        warianty[i].waga = 1f;
                        UnityEditor.EditorUtility.SetDirty(this);
                    }

                    if (warianty[i].rozmiarPuli < 1)
                    {
                        warianty[i].rozmiarPuli = 4;
                        UnityEditor.EditorUtility.SetDirty(this);
                    }

                    if (warianty[i].prefab == null)
                    {
                        Debug.LogWarning("KonfiguracjaTerenu: Wariant " + i + " ma null jako prefab.", this);
                    }
                }

                if (sumaWag <= 0f)
                {
                    Debug.LogError("KonfiguracjaTerenu: Suma wag musi być większa od zera.", this);
                }
            }
        }
#endif
    }
}
