using UnityEngine;

// Skladnik obiektu bonusu lezacego na drodze: pamieta, jaki bonus
// obiekt niesie. SpawnerBonusow tworzy te obiekty z tagiem "Bonus".
public class BonusNaDrodze : MonoBehaviour
{
    public TypBonusu Typ = TypBonusu.Pistolet;
    public Transform CachedTransform { get; private set; }

    void Awake()
    {
        CachedTransform = transform;
    }
}
