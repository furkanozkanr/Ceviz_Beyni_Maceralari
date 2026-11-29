// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

namespace CevizBeyni.Core
{
    /// <summary>
    /// Zorluk seviyesi soyutlaması. Tüketiciler (oyuncu, spawner) zorluğun
    /// nasıl hesaplandığını bilmez; yalnızca 0..1 arası seviyeyi okur.
    /// </summary>
    public interface IDifficultyProvider
    {
        /// <summary>0 = en kolay, 1 = en zor.</summary>
        float Level { get; }
    }
}
