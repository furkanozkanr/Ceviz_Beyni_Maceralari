namespace CevizBeyni.Core
{
    public static class GameStateExtensions
    {
        /// <summary>
        /// Koşu devam ediyor mu? Hem normal oyun hem araba formu (Dönüşüm) koşudur.
        /// Bu kural tek yerde durur; oyuncu ve spawner aynı tanımı kullanır.
        /// </summary>
        public static bool IsRunActive(this GameState state)
        {
            return state == GameState.Playing || state == GameState.Transformation;
        }
    }
}
