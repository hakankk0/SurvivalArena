namespace SurvivalArena.Models
{
    /// <summary>
    /// Skor tablosu girdisi. SQLite'a kaydedilir.
    /// </summary>
    public class ScoreEntry
    {
        public int Id { get; set; }
        public string PlayerName { get; set; } = "Player";
        public int Score { get; set; }
        public int KillCount { get; set; }
        public int Level { get; set; }
        public double SurvivalTime { get; set; }
        public string Date { get; set; } = string.Empty;
    }
}
