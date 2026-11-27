using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Ekrandaki sağ/sol butonlardan (UI Button OnClick) ve yeni Input System
    /// aksiyonlarından (klavye, gamepad) gelen girdiyi ILaneInput olayına çevirir.
    /// Bağlamalar kodda tanımlıdır; Inspector'daki eski serileştirmeye bağlı kalmaz.
    ///   Sola:  ← / A / D-Pad sol / Sol analog sola
    ///   Sağa:  → / D / D-Pad sağ / Sol analog sağa
    /// </summary>
    public sealed class MobileLaneInput : MonoBehaviour, ILaneInput
    {
        public event Action<int> LaneChangeRequested;

        private InputAction _moveLeft;
        private InputAction _moveRight;

        private void Awake()
        {
            _moveLeft = CreateAction("MoveLeft",
                "<Keyboard>/leftArrow", "<Keyboard>/a",
                "<Gamepad>/dpad/left", "<Gamepad>/leftStick/left");

            _moveRight = CreateAction("MoveRight",
                "<Keyboard>/rightArrow", "<Keyboard>/d",
                "<Gamepad>/dpad/right", "<Gamepad>/leftStick/right");
        }

        private void OnEnable()
        {
            _moveLeft.performed += OnMoveLeftPerformed;
            _moveRight.performed += OnMoveRightPerformed;
            _moveLeft.Enable();
            _moveRight.Enable();
        }

        private void OnDisable()
        {
            _moveLeft.performed -= OnMoveLeftPerformed;
            _moveRight.performed -= OnMoveRightPerformed;
            _moveLeft.Disable();
            _moveRight.Disable();
        }

        private void OnDestroy()
        {
            _moveLeft?.Dispose();
            _moveRight?.Dispose();
        }

        // UI Button -> OnClick() olaylarına bağla.
        public void RequestLeft()  => LaneChangeRequested?.Invoke(-1);
        public void RequestRight() => LaneChangeRequested?.Invoke(1);

        private void OnMoveLeftPerformed(InputAction.CallbackContext _)  => RequestLeft();
        private void OnMoveRightPerformed(InputAction.CallbackContext _) => RequestRight();

        private static InputAction CreateAction(string actionName, params string[] bindingPaths)
        {
            var action = new InputAction(actionName, InputActionType.Button);

            for (int i = 0; i < bindingPaths.Length; i++)
            {
                action.AddBinding(bindingPaths[i]);
            }

            return action;
        }
    }
}
