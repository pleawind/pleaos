using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    /// <summary>
    /// Full screen, invisible, behind the network menu: a click outside closes the menu and still
    /// reaches what was under it (as <see cref="SoundMenuBackdrop"/> does for the sound menu).
    /// </summary>
    public class NetworkMenuBackdrop : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private NetworkMenuController controller;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (controller != null) controller.CloseMenuSlow();

            BackdropPassThrough.Forward(eventData, gameObject, controller != null ? controller.transform : null,
                go => controller != null && controller.IsNetworkButton(go));
        }
    }
}
