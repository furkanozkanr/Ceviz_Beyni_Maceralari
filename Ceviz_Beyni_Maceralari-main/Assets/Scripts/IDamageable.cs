namespace CevizBeyni.Player
{
    /// <summary>
    /// Tehlikelerin (ateş topu vb.) çarptığı nesneler için soyutlama.
    /// Tehlike, hedefin oyuncu mu başka bir şey mi olduğunu bilmez.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>Hasar uygulandıysa true, yok sayıldıysa (dokunulmazlık) false.</summary>
        bool TakeHit();
    }
}
