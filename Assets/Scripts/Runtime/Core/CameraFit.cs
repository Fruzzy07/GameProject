using UnityEngine;

namespace SteppeBastion.Core
{
    // Keeps the whole play area visible on any aspect ratio; the background is wider than it.
    [RequireComponent(typeof(Camera))]
    public class CameraFit : MonoBehaviour
    {
        [SerializeField] private Vector2 playArea = new(19.2f, 10.8f);

        private Camera cam;
        private float aspect;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            Fit();
        }

        private void Update()
        {
            if (!Mathf.Approximately(cam.aspect, aspect)) Fit();
        }

        private void Fit()
        {
            aspect = cam.aspect;
            cam.orthographicSize = Mathf.Max(playArea.y, playArea.x / aspect) / 2f;
        }
    }
}
