using UnityEngine;
using UnityEngine.EventSystems;

namespace PleaOS
{
    public class SoundMenuBackdrop : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private SoundMenuController controller;

        public void SetController(SoundMenuController targetController)
        {
            controller = targetController;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Close sound popup immediately
            if (controller != null)
            {
                controller.CloseMenuSlow();
            }

            BackdropPassThrough.Forward(eventData, gameObject, controller != null ? controller.transform : null,
                go => controller != null && controller.IsSoundButton(go));
        }
    }
}
