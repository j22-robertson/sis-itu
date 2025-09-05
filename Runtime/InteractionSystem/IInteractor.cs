using UnityEngine;
using UnityEngine.InputSystem;

namespace InteractionSystem
{ public interface IInteractor
    {
        // Override to handle interaction specific checking
        public void CheckForInteractable(InputAction.CallbackContext context);
    }
}