using UnityEngine;

namespace InteractionSystem
{
    public interface IInteractable
    {
        public bool CanInteract();
        public bool Interact(IInteractor interactor);
    }
}

