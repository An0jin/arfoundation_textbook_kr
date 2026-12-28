using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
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
        [SerializeField] private Button captureButton;
        [SerializeField] private Button switchCameraButton;
        [SerializeField] private RawImage previewThumbnail;
        [SerializeField] private Text statusText;

        private bool isCapturing;
        private Texture2D lastPhoto;

        private void Start()
        {
            captureButton.onClick.AddListener(OnClickCapture);
            switchCameraButton.onClick.AddListener(OnClickSwitchCamera);
            previewThumbnail.gameObject.SetActive(false);
            statusText.text = "AR Camera Ready";
        }

        private void OnDestroy()
        {
            captureButton.onClick.RemoveListener(OnClickCapture);
            switchCameraButton.onClick.RemoveListener(OnClickSwitchCamera);
            if (lastPhoto != null) Destroy(lastPhoto); // Texture2D 메모리 직접 해제
        }

        public void OnClickSwitchCamera()
        {
            if (arCameraManager.requestedFacingDirection == CameraFacingDirection.User)
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
                statusText.text = "Camera Requested: Rear (World)";
            }
            else
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
                statusText.text = "Camera Requested: Front (User)";
            }

            arSession.Reset(); // 방향 변경 시 AR 트래킹 재초기화
        }

        public void OnClickCapture()
        {
            if (isCapturing) return; // 촬영 중 연타 방지
            StartCoroutine(CaptureAndSave());
        }

        private IEnumerator CaptureAndSave()
        {
            isCapturing = true;
            captureButton.interactable = false;

            uiCanvas.enabled = false; // UI 버튼이 사진에 찍히지 않게 숨김
            yield return new WaitForEndOfFrame();
            Texture2D photo = ScreenCapture.CaptureScreenshotAsTexture();
            uiCanvas.enabled = true;

            byte[] pngBytes = photo.EncodeToPNG();
            string dir = Path.Combine(Application.persistentDataPath, "Captures");
            Directory.CreateDirectory(dir);
            string fileName = "AR_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";

            // 디스크 쓰기는 비동기로 실행해 화면 끊김 방지
            Task writeTask = File.WriteAllBytesAsync(Path.Combine(dir, fileName), pngBytes);
            while (!writeTask.IsCompleted) yield return null;

            if (lastPhoto != null) Destroy(lastPhoto);
            lastPhoto = photo;

            previewThumbnail.texture = photo;
            previewThumbnail.gameObject.SetActive(true);
            statusText.text = "Saved: " + fileName;

            captureButton.interactable = true;
            isCapturing = false;
        }
    }
}
