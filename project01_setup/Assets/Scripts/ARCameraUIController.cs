using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    /// <summary>
    /// 버튼 입력과 화면 UI(상태 텍스트, 미리보기, 캡처 중 캔버스 숨김)만 담당한다.
    /// </summary>
    public class ARCameraUIController : MonoBehaviour
    {
        [Header("Controllers")]
        // 카메라 전환 기능 담당 컴포넌트
        [SerializeField] private ARCameraSwitcher cameraSwitcher;

        // 화면 캡처 및 PNG 저장 기능 담당 컴포넌트
        [SerializeField] private ARPhotoCapturer photoCapturer;

        [Header("UI References")]
        // 촬영 순간 UI 버튼이 사진에 찍히지 않도록 일시 숨김 처리할 캔버스
        [SerializeField] private Canvas uiCanvas;
        [SerializeField] private Button captureButton;
        [SerializeField] private Button switchCameraButton;
        [SerializeField] private RawImage previewThumbnail;
        [SerializeField] private Text statusText;

        private void Start()
        {
            // 버튼 클릭 이벤트에 각각의 처리 메서드를 연결한다.
            captureButton.onClick.AddListener(OnClickCapture);
            switchCameraButton.onClick.AddListener(OnClickSwitchCamera);

            // 촬영 전에는 미리보기 썸네일을 숨겨둔다.
            previewThumbnail.gameObject.SetActive(false);
        }

        /// <summary>
        /// 전/후면 전환 버튼 클릭 시 호출된다.
        /// </summary>
        public void OnClickSwitchCamera()
        {
            CameraFacingDirection current = cameraSwitcher.ToggleFacingDirection();

            if (current == CameraFacingDirection.User)
            {
                statusText.text = "Camera: Front (User)";
            }
            else
            {
                statusText.text = "Camera: Rear (World)";
            }
        }

        /// <summary>
        /// 촬영 버튼 클릭 시 캡처 시퀀스 코루틴을 시작한다.
        /// </summary>
        public void OnClickCapture()
        {
            StartCoroutine(CaptureSequence());
        }

        /// <summary>
        /// UI 숨김 -> 캡처 및 저장 대기 -> UI 복구 -> 썸네일 및 상태 텍스트 갱신 순서로 실행한다.
        /// </summary>
        private IEnumerator CaptureSequence()
        {
            // 촬영 직전 UI를 숨겨 버튼이 사진에 포함되지 않게 한다.
            uiCanvas.enabled = false;

            // ARPhotoCapturer의 캡처·저장 코루틴이 끝날 때까지 대기한다.
            yield return StartCoroutine(photoCapturer.CaptureAndSave());

            // 캡처가 끝나면 UI를 즉시 다시 표시한다.
            uiCanvas.enabled = true;

            // 저장된 사진을 좌하단 썸네일에 표시하고 파일명을 상태바에 출력한다.
            previewThumbnail.texture = photoCapturer.LastPhoto;
            previewThumbnail.gameObject.SetActive(true);
            statusText.text = "Saved: " + photoCapturer.LastFileName;
        }
    }
}
