using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Ekrandaki sağ/sol butonlardan (UI Button OnClick) ve yeni Input System
    /// aksiyonlarından (klavye, gamepad; editörde test için) gelen girdiyi
    /// ILaneInput olayına çevirir.
    /// </summary>
    public sealed class MobileLaneInput : MonoBehaviour, ILaneInput
    {
        public event Action<int> LaneChangeRequested;

        [Header("Input System (editör/gamepad testi için)")]
        [SerializeField] private InputAction _moveLeft =
            new InputAction("MoveLeft", InputActionType.Button, "<Keyboard>/leftArrow");

        [SerializeField] private InputAction _moveRight =
            new InputAction("MoveRight", InputActionType.Button, "<Keyboard>/rightArrow");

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

        // UI Button -> OnClick() olaylarına bağla.
        public void RequestLeft()  => LaneChangeRequested?.Invoke(-1);
        public void RequestRight() => LaneChangeRequested?.Invoke(1);

        private void OnMoveLeftPerformed(InputAction.CallbackContext _)  => RequestLeft();
        private void OnMoveRightPerformed(InputAction.CallbackContext _) => RequestRight();
    }
}
