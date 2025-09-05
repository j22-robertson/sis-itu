using UnityEngine;

namespace InteractionSystem
{
    public class TestInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] public bool isInteractable = false;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public bool CanInteract()
        {
            if (isInteractable)
            {
                Debug.Log("CanInteract!");
                return true;
            }

            return false;
        }

        // Update is called once per frame
        public bool Interact(IInteractor interactor)
        {
            if (CanInteract())
            {
                Debug.Log("CanInteract!");
                return true;
            }

            Debug.Log("Cannot Interact");
            return false;
        }
    }
}