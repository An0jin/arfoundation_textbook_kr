using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    /// <summary>
    /// 버튼 입력과 화면 UI(상태 텍스트, 미리보기, 캡처 중 캔버스 숨김 및 연타 방지)만 담당한다.
    /// </summary>
    public class ARCameraUIController : MonoBehaviour
    {
        [Header("Controllers")]
        [SerializeField] private ARCameraSwitcher cameraSwitcher;
        [SerializeField] private ARPhotoCapturer photoCapturer;

        [Header("UI References")]
        [SerializeField] private Canvas uiCanvas;
        [SerializeField] private Button captureButton;
        [SerializeField] private Button switchCameraButton;
        [SerializeField] private RawImage previewThumbnail;
        [SerializeField] private Text statusText;

        private bool isCapturing;

        private void Start()
        {
            captureButton.onClick.AddListener(OnClickCapture);
            switchCameraButton.onClick.AddListener(OnClickSwitchCamera);
            previewThumbnail.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            captureButton.onClick.RemoveListener(OnClickCapture);
            switchCameraButton.onClick.RemoveListener(OnClickSwitchCamera);
        }

        public void OnClickSwitchCamera()
        {
            // requestedFacingDirection은 전환 '요청' 값이므로 상태 문구에도 요청임을 명확히 표시한다.
            CameraFacingDirection requested = cameraSwitcher.ToggleFacingDirection();

            if (requested == CameraFacingDirection.User)
            {
                statusText.text = "Camera Requested: Front (User)";
            }
            else
            {
                statusText.text = "Camera Requested: Rear (World)";
            }
        }

        public void OnClickCapture()
        {
            // 캡처 진행 중에는 연타를 막아 코루틴 중복 실행을 방지한다.
            if (isCapturing)
            {
                return;
            }

            StartCoroutine(CaptureSequence());
        }

        private IEnumerator CaptureSequence()
        {
            isCapturing = true;
            captureButton.interactable = false;

            uiCanvas.enabled = false;
            yield return StartCoroutine(photoCapturer.CaptureAndSave());
            uiCanvas.enabled = true;

            previewThumbnail.texture = photoCapturer.LastPhoto;
            previewThumbnail.gameObject.SetActive(true);
            statusText.text = "Saved: " + photoCapturer.LastFileName;

            captureButton.interactable = true;
            isCapturing = false;
        }
    }
}
