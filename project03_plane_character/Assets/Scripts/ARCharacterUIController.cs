using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project03
{
    /// <summary>
    /// 일반 Button.onClick.AddListener로 Player 이동 및 삭제 버튼, 상태 텍스트를 제어한다.
    /// 메시지가 변했을 때만 UI 텍스트를 갱신한다.
    /// </summary>
    public class ARCharacterUIController : MonoBehaviour
    {
        [SerializeField] private ARCharacterSpawner spawner;

        [Header("Direction Buttons")]
        [SerializeField] private Button upButton;
        [SerializeField] private Button downButton;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        [Header("Action UI")]
        [SerializeField] private Button deleteButton;
        [SerializeField] private Text statusText;

        private string lastDisplayedMessage = "";

        private void Start()
        {
            upButton.onClick.AddListener(OnClickUp);
            downButton.onClick.AddListener(OnClickDown);
            leftButton.onClick.AddListener(OnClickLeft);
            rightButton.onClick.AddListener(OnClickRight);
            deleteButton.onClick.AddListener(OnClickDelete);
        }

        private void OnDestroy()
        {
            upButton.onClick.RemoveListener(OnClickUp);
            downButton.onClick.RemoveListener(OnClickDown);
            leftButton.onClick.RemoveListener(OnClickLeft);
            rightButton.onClick.RemoveListener(OnClickRight);
            deleteButton.onClick.RemoveListener(OnClickDelete);
        }

        private void Update()
        {
            string message;
            if (spawner.CurrentPlayer != null && spawner.CurrentPlayer.IsBlockedByWall)
            {
                message = "Blocked by Wall!";
            }
            else
            {
                message = spawner.LastMessage;
            }

            if (message != lastDisplayedMessage)
            {
                lastDisplayedMessage = message;
                statusText.text = message;
            }
        }

        public void OnClickUp()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(0f, 1f);
        }

        public void OnClickDown()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(0f, -1f);
        }

        public void OnClickLeft()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(-1f, 0f);
        }

        public void OnClickRight()
        {
            if (spawner.CurrentPlayer != null) spawner.CurrentPlayer.MoveStep(1f, 0f);
        }

        public void OnClickDelete()
        {
            spawner.DeletePlayer();
        }
    }
}
