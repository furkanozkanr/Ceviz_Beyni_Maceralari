// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using System;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Dönüş (altın şapka) girdisi soyutlaması. TransformationController
    /// girdinin kaynağını (klavye, gamepad, UI butonu, test) bilmez.
    /// </summary>
    public interface ITransformInput
    {
        event Action TransformRequested;
    }
}
