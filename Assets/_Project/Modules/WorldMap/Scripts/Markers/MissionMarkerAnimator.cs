using UnityEngine;
using Game.Core;

namespace Game.WorldMap
{
    public class MissionMarkerAnimator : MonoBehaviour
    {
        [SerializeField] private MissionMarker[] markers;

        // Cached base values (no GC in Update)
        private Transform[] ringTransforms;
        private Transform[] arrowTransforms;
        private Vector3[] ringBaseScales;
        private Vector3[] arrowBasePositions;
        private float timeElapsed;

        private void Awake()
        {
            if (markers == null || markers.Length == 0)
            {
                enabled = false;
                return;
            }

            int count = markers.Length;
            ringTransforms = new Transform[count];
            arrowTransforms = new Transform[count];
            ringBaseScales = new Vector3[count];
            arrowBasePositions = new Vector3[count];

            for (int i = 0; i < count; i++)
            {
                if (markers[i] != null)
                {
                    ringTransforms[i] = markers[i].Ring;
                    arrowTransforms[i] = markers[i].Arrow;

                    if (ringTransforms[i] != null)
                        ringBaseScales[i] = ringTransforms[i].localScale;

                    if (arrowTransforms[i] != null)
                        arrowBasePositions[i] = arrowTransforms[i].localPosition;
                }
            }
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f)
                return;

            timeElapsed += Time.unscaledDeltaTime;

            int count = markers.Length;
            float sin = Mathf.Sin(timeElapsed * 2f); // Pulsation factor: -1..1
            float arrowRot = timeElapsed * 30f; // Rotation speed

            for (int i = 0; i < count; i++)
            {
                // Rotate arrow around Y
                if (arrowTransforms[i] != null)
                {
                    arrowTransforms[i].Rotate(0f, arrowRot * Time.unscaledDeltaTime, 0f, Space.Self);
                    // Bobbing: slight Y offset
                    if (arrowBasePositions[i] != Vector3.zero)
                    {
                        Vector3 pos = arrowBasePositions[i];
                        pos.y += sin * 0.1f;
                        arrowTransforms[i].localPosition = pos;
                    }
                }

                // Pulsate ring scale
                if (ringTransforms[i] != null && ringBaseScales[i] != Vector3.zero)
                {
                    float scaleFact = 1f + Mathf.Abs(sin) * 0.1f;
                    ringTransforms[i].localScale = ringBaseScales[i] * scaleFact;
                }
            }
        }
    }
}