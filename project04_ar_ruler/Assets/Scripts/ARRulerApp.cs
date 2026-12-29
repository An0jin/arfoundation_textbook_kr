using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARTextbook.Project04
{
    public class ARRulerApp : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private GameObject pinPrefab;
        [SerializeField] private LineRenderer measureLine;
        [SerializeField] private Button clearButton;
        [SerializeField] private Text distanceText;

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private GameObject startPin;
        private GameObject endPin;

        private void Start()
        {
            clearButton.onClick.AddListener(OnClickClear);
            measureLine.positionCount = 0; // 시작 시 선 숨김
            distanceText.text = "Tap Start Point";
        }

        private void OnDestroy()
        {
            clearButton.onClick.RemoveListener(OnClickClear);
        }

        private void Update()
        {
            HandleMeasureTap();
        }

        private void HandleMeasureTap()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || IsPointerOverUI()) return;

            // 인식된 평면 다각형 내부를 터치했을 때만 측정점 배치
            if (!raycastManager.Raycast(pointer.position.ReadValue(), hits, TrackableType.PlaneWithinPolygon)) return;

            Vector3 point = hits[0].pose.position;

            if (startPin == null)
            {
                SetStartPoint(point);
            }
            else if (endPin == null)
            {
                SetEndPointAndMeasure(point);
            }
        }

        private void SetStartPoint(Vector3 point)
        {
            startPin = Instantiate(pinPrefab, point, Quaternion.identity);
            distanceText.text = "Tap End Point";
        }

        private void SetEndPointAndMeasure(Vector3 point)
        {
            endPin = Instantiate(pinPrefab, point, Quaternion.identity);

            // 두 지점을 LineRenderer 직선으로 연결
            measureLine.positionCount = 2;
            measureLine.SetPosition(0, startPin.transform.position);
            measureLine.SetPosition(1, endPin.transform.position);

            // Unity AR 좌표 1.0 = 현실 1미터(m)
            float meters = Vector3.Distance(startPin.transform.position, endPin.transform.position);
            float cm = meters * 100f;
            distanceText.text = "Distance: " + cm.ToString("F1") + " cm (" + meters.ToString("F2") + " m)";
        }

        public void OnClickClear()
        {
            if (startPin != null) Destroy(startPin);
            if (endPin != null) Destroy(endPin);
            startPin = null;
            endPin = null;
            measureLine.positionCount = 0;
            distanceText.text = "Tap Start Point";
        }

        private bool IsPointerOverUI()
        {
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return EventSystem.current.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
