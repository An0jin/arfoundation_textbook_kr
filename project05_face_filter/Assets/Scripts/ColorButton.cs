using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project05
{
    /// <summary>
    /// 각 색상 버튼 오브젝트에 부착해 버튼 색상을 자동 적용하고, 클릭 시 AR 마스크 색상을 변경한다.
    /// </summary>
    public class ColorButton : MonoBehaviour
    {
        [SerializeField] private Color maskColor = Color.red;
        [SerializeField] private string colorName = "Red";
        [SerializeField] private ARFaceFilterApp faceFilterApp;

        private Button button;

        private void Start()
        {
            // 인스펙터에서 지정한 maskColor를 버튼 배경색에도 그대로 적용한다.
            Image buttonImage = GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.color = new Color(maskColor.r, maskColor.g, maskColor.b, 1f);
            }

            button = GetComponent<Button>();
            button.onClick.AddListener(OnClickColor);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(OnClickColor);
        }

        public void OnClickColor()
        {
            faceFilterApp.SetMaskColor(maskColor, colorName);
        }
    }
}
