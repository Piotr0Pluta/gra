using UnityEngine;
using Game.Sceneria;

// Konfiguracja drzew dla systemu scenerii dynamicznej
namespace Game.Sceneria
{
    [System.Serializable]
    public struct WariantDrzewa
    {
        public GameObject prefab;
        public float waga;
        public int rozmiarPuli;
    }

    [CreateAssetMenu(menuName = "Game/Konfiguracja Drzew")]
    public class KonfiguracjaDrzew : ScriptableObject
    {
        [SerializeField]
        private WariantDrzewa[] warianty;

        [SerializeField]
        private float marginesOdDrogi = 1.5f;

        [SerializeField]
        private float szerokoscPasa = 12f;

        [SerializeField]
        private int minSkupisko = 2;

        [SerializeField]
        private int maxSkupisko = 5;

        [SerializeField]
        private float szansaSkupiska = 0.6f;

        [SerializeField]
        private float promienSkupiska = 2.5f;

        [SerializeField]
        private float skalaMin = 0.8f;

        [SerializeField]
        private float skalaMax = 1.35f;

        [SerializeField]
        private float odstepZMin = 15f;

        [SerializeField]
        private float odstepZMax = 25f;

        public WariantDrzewa[] Warianty => warianty;

        public float MarginesOdDrogi => marginesOdDrogi;

        public float SzerokoscPasa => szerokoscPasa;

        public int MinSkupisko => minSkupisko;

        public int MaxSkupisko => maxSkupisko;

        public float SzansaSkupiska => szansaSkupiska;

        public float PromienSkupiska => promienSkupiska;

        public float SkalaMin => skalaMin;

        public float SkalaMax => skalaMax;

        public float OdstepZMin => odstepZMin;

        public float OdstepZMax => odstepZMax;

#if UNITY_EDITOR
        void OnValidate()
        {
            if (minSkupisko < 1)
            {
                minSkupisko = 1;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (maxSkupisko < minSkupisko)
            {
                maxSkupisko = minSkupisko;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (szansaSkupiska < 0f)
            {
                szansaSkupiska = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (szansaSkupiska > 1f)
            {
                szansaSkupiska = 1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (promienSkupiska < 0f)
            {
                promienSkupiska = 0f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (skalaMin <= 0f)
            {
                skalaMin = 0.1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (skalaMax <= skalaMin)
            {
                skalaMax = skalaMin + 0.1f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (odstepZMin <= 0f)
            {
                odstepZMin = 5f;
                UnityEditor.EditorUtility.SetDirty(this);
            }

            if (odstepZMax < odstepZMin)
            {
                odstepZMax = odstepZMin;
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
                        warianty[i].rozmiarPuli = 5;
                        UnityEditor.EditorUtility.SetDirty(this);
                    }

                    if (warianty[i].prefab == null)
                    {
                        Debug.LogWarning("KonfiguracjaDrzew: Wariant " + i + " ma null jako prefab.", this);
                    }
                }

                if (sumaWag <= 0f)
                {
                    Debug.LogError("KonfiguracjaDrzew: Suma wag musi być większa od zera.", this);
                }
            }
        }
#endif
    }
}
