using System;
using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project02
{
    public class DeleteButton : MonoBehaviour
    {
        // 버튼이 눌렸을 때 구독자들에게 알리는 이벤트
        public event Action OnClicked;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            button.onClick.AddListener(HandleClick);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(HandleClick);
        }

        private void HandleClick()
        {
            OnClicked?.Invoke(); // 구독자가 있을 때만 이벤트 실행
        }
    }
}
