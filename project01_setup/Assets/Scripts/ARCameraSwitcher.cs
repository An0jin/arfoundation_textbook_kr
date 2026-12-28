using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace ARTextbook.Project01
{
    /// <summary>
    /// AR 카메라의 전/후면 전환만 담당한다.
    /// </summary>
    public class ARCameraSwitcher : MonoBehaviour
    {
        // AR 세션 전체의 트래킹 생명주기를 제어하는 컴포넌트
        [SerializeField] private ARSession arSession;

        // 기기의 물리 카메라(전/후면 방향, 자동 초점 등)를 제어하는 컴포넌트
        [SerializeField] private ARCameraManager arCameraManager;

        /// <summary>
        /// 현재 요청된 카메라 방향을 확인하여 전/후면을 반대로 전환하고, 전환된 방향을 반환한다.
        /// </summary>
        public CameraFacingDirection ToggleFacingDirection()
        {
            // 현재 전면(User) 카메라 상태라면 후면(World) 카메라로 전환 요청
            if (arCameraManager.requestedFacingDirection == CameraFacingDirection.User)
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
            }
            // 후면(World) 또는 미지정(None) 상태라면 전면(User) 카메라로 전환 요청
            else
            {
                arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
            }

            // 카메라 방향 변경 시 기존 공간 트래킹 데이터를 비우고 AR 세션을 재초기화한다.
            arSession.Reset();

            return arCameraManager.requestedFacingDirection;
        }
    }
}
