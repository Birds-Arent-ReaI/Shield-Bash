using System.Collections.Generic;
using UnityEngine;

namespace ShieldBash
{
    public sealed class PartyCameraRig : MonoBehaviour
    {
        [SerializeField] private float smoothTime = 0.18f;
        [SerializeField] private float minSize = 5.4f;
        [SerializeField] private float maxSize = 7.4f;
        [SerializeField] private float padding = 1.7f;

        private Camera targetCamera;
        private IReadOnlyList<ShieldBashPlayer> players;
        private Vector3 velocity;
        private float zoomVelocity;

        public void Initialize(Camera camera, IReadOnlyList<ShieldBashPlayer> trackedPlayers)
        {
            targetCamera = camera;
            players = trackedPlayers;
        }

        private void LateUpdate()
        {
            if (targetCamera == null || players == null || players.Count == 0)
            {
                return;
            }

            Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
            int aliveCount = 0;
            foreach (ShieldBashPlayer player in players)
            {
                if (!player.IsAlive)
                {
                    continue;
                }

                if (aliveCount == 0)
                {
                    bounds = new Bounds(player.transform.position, Vector3.zero);
                }
                else
                {
                    bounds.Encapsulate(player.transform.position);
                }

                aliveCount++;
            }

            if (aliveCount == 0)
            {
                return;
            }

            Vector3 center = bounds.center;
            center.z = -10f;
            transform.position = Vector3.SmoothDamp(transform.position, center, ref velocity, smoothTime);

            float widthSize = bounds.size.x * 0.5f / Mathf.Max(targetCamera.aspect, 0.1f);
            float heightSize = bounds.size.y * 0.5f;
            float desiredSize = Mathf.Clamp(Mathf.Max(widthSize, heightSize) + padding, minSize, maxSize);
            targetCamera.orthographicSize = Mathf.SmoothDamp(targetCamera.orthographicSize, desiredSize, ref zoomVelocity, smoothTime);
        }
    }
}
