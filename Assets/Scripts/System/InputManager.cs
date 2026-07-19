using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace com.Goosebump.Prototype
{
    public class InputManager : MonoBehaviour
    {
        [SerializeField] private Camera cam;

        private Game controls;

        private bool pressedThisFrame;
        public static event Action<RaycastHit> OnHit;

        private void Awake() => controls = new();

        private void OnEnable()
        {
            controls.Enable();
            controls.User.Interact.performed += OnPress;
        }

        private void OnDisable()
        {
            controls.User.Interact.performed -= OnPress;
            controls.Disable();
        }

        private void OnPress(InputAction.CallbackContext context)
        {
            if (context.performed)
                pressedThisFrame = true;
        }

        private void Update()
        {
            if (!pressedThisFrame)
                return;

            pressedThisFrame = false;

            if (EventSystem.current.IsPointerOverGameObject())
                return;

            Vector2 pointerPosition = controls.User.Position.ReadValue<Vector2>();

            Ray ray = cam.ScreenPointToRay(pointerPosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
                OnHit?.Invoke(hit);
        }
    }
}