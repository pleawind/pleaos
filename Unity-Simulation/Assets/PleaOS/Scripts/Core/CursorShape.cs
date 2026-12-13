using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PleaOS
{
    /// <summary>
    /// The cursor's shape while it is over this, as in Windows: the I-beam on the places to
    /// type (the terminal, Notepad). Put on the text field
    /// itself. A field that cannot be used (not interactable) keeps the arrow.
    /// </summary>
    public class CursorShape : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private OsCursor.Shape shape = OsCursor.Shape.Text;

        private Selectable selectable;

        private void Awake() => selectable = GetComponent<Selectable>();

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (selectable != null && !selectable.IsInteractable()) return;
            OsCursor.Enter(this, shape, eventData);
        }

        public void OnPointerExit(PointerEventData eventData) => OsCursor.Exit(this);

        private void OnDisable() => OsCursor.Exit(this);
    }
}
