using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project05
{
    /// <summary>
    /// ARFaceManager의 얼굴 마스크 색상을 일괄 변경하고, 새로 인식된 얼굴에도 유지한다.
    /// </summary>
    public class ARFaceFilterApp : MonoBehaviour
    {
        [SerializeField] private ARFaceManager faceManager;
        [SerializeField] private Text statusText;

        private Color currentColor = new Color(0.95f, 0.2f, 0.25f, 0.65f);

        private void Start()
        {
            faceManager.trackablesChanged.AddListener(OnFacesChanged);
            statusText.text = "Mask: Red (Looking for face...)";
        }

        private void OnDestroy()
        {
            faceManager.trackablesChanged.RemoveListener(OnFacesChanged);
        }

        // 새로 인식된 얼굴에도 현재 선택된 색상을 자동 적용
        private void OnFacesChanged(ARTrackablesChangedEventArgs<ARFace> args)
        {
            for (int i = 0; i < args.added.Count; i++)
            {
                ApplyColorToFace(args.added[i], currentColor);
            }
        }

        public void SetMaskColor(Color newColor, string colorName)
        {
            currentColor = newColor;

            foreach (ARFace face in faceManager.trackables)
            {
                ApplyColorToFace(face, currentColor);
            }

            statusText.text = "Mask: " + colorName + " | Faces: " + faceManager.trackables.count;
        }

        private void ApplyColorToFace(ARFace face, Color color)
        {
            MeshRenderer mr = face.GetComponent<MeshRenderer>();
            if (mr != null) mr.material.color = color;
        }
    }
}
