using UnityEngine;

namespace Game.Player
{
    public class BackpackView : MonoBehaviour
    {
        [SerializeField]
        private GameObject[] hatSlots;

        [SerializeField]
        private Transform throwOrigin;

        private int lastHatCount = -1;

        public Transform ThrowOrigin => throwOrigin;

        public void SetHatCount(int count)
        {
            if (lastHatCount == count || hatSlots == null)
            {
                return;
            }

            lastHatCount = count;

            int visibleCount = Mathf.Min(count, hatSlots.Length);
            for (int i = 0; i < hatSlots.Length; i++)
            {
                if (hatSlots[i] != null)
                {
                    hatSlots[i].SetActive(i < visibleCount);
                }
            }
        }
    }
}