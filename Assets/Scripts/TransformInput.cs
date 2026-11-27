// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Dönüş tuşunu ITransformInput olayına çevirir.
    ///   Klavye: Boşluk   |   Gamepad: A (Güney) tuşu
    /// UI "Dönüş" butonunun OnClick'ine Request() bağlanabilir.
    /// </summary>
    public sealed class TransformInput : MonoBehaviour, ITransformInput
    {
        public event Action TransformRequested;

        private InputAction _transformAction;

        private void Awake()
        {
            _transformAction = new InputAction("Transform", InputActionType.Button);
            _transformAction.AddBinding("<Keyboard>/space");
            _transformAction.AddBinding("<Gamepad>/buttonSouth");
        }

        private void OnEnable()
        {
            _transformAction.performed += OnTransformPerformed;
            _transformAction.Enable();
        }

        private void OnDisable()
        {
            _transformAction.performed -= OnTransformPerformed;
            _transformAction.Disable();
        }

        private void OnDestroy()
        {
            _transformAction?.Dispose();
        }

        // UI Button -> OnClick() olayına bağla.
        public void Request() => TransformRequested?.Invoke();

        private void OnTransformPerformed(InputAction.CallbackContext _) => Request();
    }
}
