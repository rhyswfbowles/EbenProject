using UnityEditor;
using UnityEngine;

namespace RedLadyGames.Interactions {
    public class DialogBoxManager : MonoBehaviour {
        private readonly Vector2 _boxSize = new Vector2(100, 50);
        private GUIStyle _interactionBoxStyle;
        [SerializeField] private bool _shouldShowDialogBox = false;
        [SerializeField] private GUIContent _dialogContent;

        private Rect StyleInteractionBox(GUIContent content)
        {
            _interactionBoxStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            _interactionBoxStyle.normal.textColor = Color.white;
            _interactionBoxStyle.padding = new RectOffset(0, 0, 0, 0);
            _interactionBoxStyle.wordWrap = true;
            GUI.skin.box.alignment = TextAnchor.MiddleCenter;

            Vector2 position = new Vector2(Screen.width / 2, Screen.height / 2);

            return new Rect(position, _boxSize);
        }

        public void ShowDialogBox(bool shouldShow)
        {
            _shouldShowDialogBox = shouldShow;
        }

        
        public void SetDialogMessage(GUIContent content) {
            _dialogContent = content;
        }

        private void OnGUI() {
            if(!_shouldShowDialogBox) return;
            
            Rect styledRect;
			styledRect = StyleInteractionBox(_dialogContent);
			GUI.Box(styledRect, _dialogContent, _interactionBoxStyle);
        }
    }
}