using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    /// <summary>
    /// 캐릭터 프리팹에 직접 부착해 스스로 이동·부드러운 회전·애니메이션·AR 벽면 충돌 정지를 처리한다.
    /// </summary>
    public class Player : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 0.6f;
        [SerializeField] private float turnSpeed = 720f;
        [SerializeField] private float stepDistance = 0.25f;
        [SerializeField] private float wallCheckRadius = 0.05f;
        [SerializeField] private float wallCheckDistance = 0.18f;
        [SerializeField] private float rayOriginHeight = 0.12f;

        private Animator animator;
        private Transform mainCameraTransform;
        private bool isMoving;
        private Vector3 moveDirection;
        private Quaternion targetRotation;
        private float remainingDistance;

        public bool IsBlockedByWall { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (Camera.main != null)
            {
                mainCameraTransform = Camera.main.transform;
            }
            targetRotation = transform.rotation;
        }

        /// <summary>
        /// 카메라 시점 기준으로 (x, y) 방향 한 걸음 이동을 시작한다.
        /// </summary>
        public void MoveStep(float x, float y)
        {
            if (mainCameraTransform == null && Camera.main != null)
            {
                mainCameraTransform = Camera.main.transform;
            }

            if (mainCameraTransform == null)
            {
                return;
            }

            // 스마트폰을 바닥에 거의 수직으로 내려다볼 때 forward의 수평 성분이 0이 되는 문제를 방지한다.
            Vector3 forward = mainCameraTransform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f)
            {
                forward = mainCameraTransform.up;
                forward.y = 0f;
            }
            forward.Normalize();

            Vector3 right = mainCameraTransform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 dir = forward * y + right * x;
            if (dir.sqrMagnitude < 0.001f)
            {
                return;
            }

            moveDirection = dir.normalized;
            targetRotation = Quaternion.LookRotation(moveDirection);

            remainingDistance = stepDistance;
            isMoving = true;
            IsBlockedByWall = false;
        }

        private void Update()
        {
            // 목표 방향으로 부드럽게 회전한다.
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

            if (!isMoving)
            {
                if (animator != null) animator.SetBool("IsWalking", false);
                return;
            }

            // 캐릭터 폭(wallCheckRadius)을 반영한 SphereCast로 오직 수직 AR 벽면(Vertical)만 감지한다.
            if (IsWallAhead())
            {
                isMoving = false;
                IsBlockedByWall = true;
                if (animator != null) animator.SetBool("IsWalking", false);
                return;
            }

            float delta = moveSpeed * Time.deltaTime;
            if (delta >= remainingDistance)
            {
                transform.position += moveDirection * remainingDistance;
                isMoving = false;
            }
            else
            {
                transform.position += moveDirection * delta;
                remainingDistance -= delta;
            }

            if (animator != null) animator.SetBool("IsWalking", isMoving);
        }

        private bool IsWallAhead()
        {
            Vector3 rayOrigin = transform.position + Vector3.up * rayOriginHeight;
            RaycastHit hit;

            if (Physics.SphereCast(rayOrigin, wallCheckRadius, moveDirection, out hit, wallCheckDistance))
            {
                ARPlane hitPlane = hit.collider.GetComponent<ARPlane>();
                if (hitPlane != null && hitPlane.alignment == PlaneAlignment.Vertical)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
