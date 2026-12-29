using UnityEngine;
using UnityEngine.UI;

namespace ARTextbook.Project03
{
    public class MoveButton : MonoBehaviour
    {
        [SerializeField] private Vector2 direction;
        [SerializeField] private ARCharacterApp characterApp;

        private Button button;

        private void Start()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClickMove);
        }

        private void OnDestroy()
        {
            if (button != null) button.onClick.RemoveListener(OnClickMove);
        }

        public void OnClickMove()
        {
            characterApp.MovePlayer(direction);
        }
    }
}
