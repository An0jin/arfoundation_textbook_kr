using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project03
{
    public class Player : MonoBehaviour
    {
        public float stepDistance = 0.25f;

        private Animator anim;

        private void Awake()
        {
            anim = GetComponent<Animator>();
        }

        public void Move(float x, float y)
        {
            Vector3 dir = new Vector3(x, 0f, y).normalized; // ponytail: world XZ; project Camera.main.forward if camera-relative is needed
            transform.rotation = Quaternion.LookRotation(dir);

            if (IsWallAhead(dir))
            {
                anim.SetBool("IsWalking", false);
                return;
            }

            transform.position += dir * stepDistance;
            anim.SetBool("IsWalking", true);
        }

        private bool IsWallAhead(Vector3 dir)
        {
            Vector3 origin = transform.position + Vector3.up * 0.12f;
            if (Physics.SphereCast(origin, 0.05f, dir, out RaycastHit hit, stepDistance))
            {
                ARPlane plane = hit.collider.GetComponent<ARPlane>();
                if (plane != null && plane.alignment == PlaneAlignment.Vertical) return true;
            }
            return false;
        }
    }
}
