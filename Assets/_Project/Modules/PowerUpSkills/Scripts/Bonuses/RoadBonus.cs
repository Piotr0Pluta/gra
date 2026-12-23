using UnityEngine.Serialization;
using UnityEngine;

// Component of bonus object lying on the road: remembers what bonus
// the object carries. BonusSpawner creates these objects with "Bonus" tag.
public class RoadBonus : MonoBehaviour
{
    [FormerlySerializedAs("Typ")] public BonusType Type = BonusType.Pistol;
    public Transform CachedTransform { get; private set; }

    void Awake()
    {
        CachedTransform = transform;
    }
}
