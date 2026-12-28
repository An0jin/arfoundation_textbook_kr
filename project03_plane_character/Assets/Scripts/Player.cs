using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    public class Player : MonoBehaviour
    {
        private Transform camTransform;
        private Animator anim;
        private bool isMoving;
        private Vector3 moveDir;
        private Quaternion targetRot;
        private float remainDist;

        private void Awake()
        {
            camTransform = Camera.main.transform;
            anim = GetComponent<Animator>();
            targetRot = transform.rotation;
        }

        private void Update()
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, 720f * Time.deltaTime);
            if (!isMoving)
            {
                anim.SetBool("IsWalking", false);
                return;
            }

            if (IsWallAhead()) // 수직 AR 벽면 충돌 시 정지
            {
                isMoving = false;
                anim.SetBool("IsWalking", false);
                return;
            }

            MoveForward();
        }

        public void StartMove(float x, float y)
        {
            Vector3 forward = camTransform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) { forward = camTransform.up; forward.y = 0f; } // 바닥 수직 내려다봄 보정
            Vector3 right = camTransform.right;
            right.y = 0f;

            moveDir = (forward.normalized * y + right.normalized * x).normalized;
            targetRot = Quaternion.LookRotation(moveDir);
            remainDist = 0.25f;
            isMoving = true;
        }

        private void MoveForward()
        {
            float delta = 0.6f * Time.deltaTime;
            transform.position += moveDir * Mathf.Min(delta, remainDist);
            remainDist -= delta;
            if (remainDist <= 0f) isMoving = false;
            anim.SetBool("IsWalking", isMoving);
        }

        private bool IsWallAhead()
        {
            Vector3 origin = transform.position + Vector3.up * 0.12f;
            if (Physics.SphereCast(origin, 0.05f, moveDir, out RaycastHit hit, 0.18f))
            {
                ARPlane plane = hit.collider.GetComponent<ARPlane>();
                if (plane != null && plane.alignment == PlaneAlignment.Vertical) return true;
            }
            return false;
        }
    }
}
