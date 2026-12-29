using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    public class CameraSwitcher : MonoBehaviour
    {
        [SerializeField] private ARSession arSession;
        [SerializeField] private ARCameraManager arCameraManager;

        // SwitchCameraButton의 Inspector OnClick()에 연결
        public void SwitchCamera()
        {
            if (arCameraManager.requestedFacingDirection == CameraFacingDirection.User)
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
            }
            else
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
            }

            arSession.Reset(); // 카메라 방향 변경 후 AR 트래킹 재초기화
        }
    }
}
