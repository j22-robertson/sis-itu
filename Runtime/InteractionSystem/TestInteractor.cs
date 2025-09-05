using UnityEngine;
using UnityEngine.InputSystem;

namespace InteractionSystem
{
    public class TestInteractor : MonoBehaviour, IInteractor
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] public InputActionReference interactAction;

        private InputAction _interactionAction;

        private void Awake()
        {
            if (interactAction != null)
            {
                _interactionAction = interactAction.action;
                _interactionAction.Enable();
                _interactionAction.performed += CheckForInteractable;
            }
        }

        public void CheckForInteractable(InputAction.CallbackContext context)
        {
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hitInfo;

            if (Physics.Raycast(ray, out hitInfo, 5.0f))
            {
                IInteractable interactable = null;
                interactable = hitInfo.collider.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    interactable.Interact(this);
                }
            }
        }


        private void OnDisable()
        {
            if (interactAction != null)
            {
                _interactionAction.performed -= CheckForInteractable;
                _interactionAction.Disable();
            }
        }

        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}