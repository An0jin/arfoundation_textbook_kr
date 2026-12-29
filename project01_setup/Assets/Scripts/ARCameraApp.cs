using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    public class ARCameraApp : MonoBehaviour
    {
        [SerializeField] private ARSession arSession;
        [SerializeField] private ARCameraManager arCameraManager;
        [SerializeField] private Canvas uiCanvas;
        [SerializeField] private RawImage previewThumbnail;
        [SerializeField] private Text statusText;

        private Texture2D lastPhoto;

        private void Start()
        {
            previewThumbnail.gameObject.SetActive(false);
            statusText.text = "AR Camera Ready";
        }

        private void OnDestroy()
        {
            if (lastPhoto != null) Destroy(lastPhoto);
        }

        // SwitchCameraButton의 OnClick()에 연결
        public void SwitchCamera()
        {
            if (arCameraManager.requestedFacingDirection == CameraFacingDirection.User)
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
                statusText.text = "Camera: Rear (World)";
            }
            else
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
                statusText.text = "Camera: Front (User)";
            }
            arSession.Reset();
        }

        // CaptureButton의 OnClick()에 연결
        public void CapturePhoto()
        {
            StartCoroutine(CaptureAndSave());
        }

        private IEnumerator CaptureAndSave()
        {
            uiCanvas.enabled = false;
            yield return new WaitForEndOfFrame();
            Texture2D photo = ScreenCapture.CaptureScreenshotAsTexture();
            uiCanvas.enabled = true;

            string dir = Path.Combine(Application.persistentDataPath, "Captures");
            Directory.CreateDirectory(dir);
            string fileName = "AR_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            File.WriteAllBytes(Path.Combine(dir, fileName), photo.EncodeToPNG());

            if (lastPhoto != null) Destroy(lastPhoto);
            lastPhoto = photo;
            previewThumbnail.texture = photo;
            previewThumbnail.gameObject.SetActive(true);
            statusText.text = "Saved: " + fileName;
        }
    }
}
