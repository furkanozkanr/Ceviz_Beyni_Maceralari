using System;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Şerit değiştirme girdisi soyutlaması. PlayerController girdinin
    /// nereden geldiğini (UI butonu, klavye, gamepad, AI, test) bilmez.
    /// </summary>
    public interface ILaneInput
    {
        /// <summary>-1 = sola, +1 = sağa.</summary>
        event Action<int> LaneChangeRequested;
    }
}
