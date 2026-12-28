using UnityEngine;

namespace ARTextbook.Project03
{
    /// <summary>
    /// 캐릭터 프리팹에 직접 부착해 스스로 이동·회전·애니메이션·벽 충돌 정지를 처리한다.
    /// </summary>
    public class Player : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 0.6f;
        [SerializeField] private float stepDistance = 0.25f;
        [SerializeField] private float wallCheckDistance = 0.18f;
        [SerializeField] private float rayOriginHeight = 0.12f;

        private Animator animator;
        private bool isMoving;
        private Vector3 moveDirection;
        private float remainingDistance;

        public bool IsBlockedByWall { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        /// <summary>
        /// 카메라 시점 기준으로 (x, y) 방향 한 걸음 이동을 시작한다.
        /// </summary>
        public void MoveStep(float x, float y)
        {
            Transform cam = Camera.main.transform;

            Vector3 forward = cam.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = cam.right;
            right.y = 0f;
            right.Normalize();

            moveDirection = (forward * y + right * x).normalized;
            transform.rotation = Quaternion.LookRotation(moveDirection);

            remainingDistance = stepDistance;
            isMoving = true;
            IsBlockedByWall = false;
        }

        private void Update()
        {
            if (!isMoving)
            {
                if (animator != null) animator.SetBool("IsWalking", false);
                return;
            }

            // 캐릭터 허리 높이에서 진행 방향으로 짧은 Raycast를 쏴 벽(수직 MeshCollider) 충돌을 검사한다.
            Vector3 rayOrigin = transform.position + Vector3.up * rayOriginHeight;
            if (Physics.Raycast(rayOrigin, moveDirection, wallCheckDistance))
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
    }
}
