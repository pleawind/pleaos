using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    public class StartMenuBackdrop : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private StartMenuController controller;

        public void SetController(StartMenuController targetController)
        {
            controller = targetController;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Close the menu and the backdrop right away
            if (controller != null)
            {
                controller.CloseMenuSlow();
            }

            BackdropPassThrough.Forward(eventData, gameObject, controller != null ? controller.transform : null,
                go => controller != null && controller.IsStartButton(go));
        }
    }
}