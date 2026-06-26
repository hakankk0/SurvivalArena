using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SurvivalArena.Constants;
using SurvivalArena.Models;

namespace SurvivalArena.Services
{
    /// <summary>
    /// SQLite veritabanı servisi. Skor tablosu CRUD işlemleri.
    /// </summary>
    public class DatabaseService
    {
        private const string DB_FILENAME = "survival_arena.db";
        private const string TABLE_NAME = "scores";
        private readonly string _connectionString;

        public DatabaseService()
        {
            string dbPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, DB_FILENAME);
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS {TABLE_NAME} (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PlayerName TEXT NOT NULL,
                    Score INTEGER NOT NULL,
                    KillCount INTEGER NOT NULL,
                    Level INTEGER NOT NULL,
                    SurvivalTime REAL NOT NULL,
                    Date TEXT NOT NULL
                )";
            cmd.ExecuteNonQuery();
        }

        public void SaveScore(ScoreEntry entry)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $@"
                INSERT INTO {TABLE_NAME} (PlayerName, Score, KillCount, Level, SurvivalTime, Date)
                VALUES (@name, @score, @kills, @level, @time, @date)";
            cmd.Parameters.AddWithValue("@name", entry.PlayerName);
            cmd.Parameters.AddWithValue("@score", entry.Score);
            cmd.Parameters.AddWithValue("@kills", entry.KillCount);
            cmd.Parameters.AddWithValue("@level", entry.Level);
            cmd.Parameters.AddWithValue("@time", entry.SurvivalTime);
            cmd.Parameters.AddWithValue("@date", entry.Date);
            cmd.ExecuteNonQuery();
        }

        public List<ScoreEntry> GetTopScores()
        {
            var scores = new List<ScoreEntry>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $@"
                SELECT Id, PlayerName, Score, KillCount, Level, SurvivalTime, Date
                FROM {TABLE_NAME}
                ORDER BY Score DESC
                LIMIT @limit";
            cmd.Parameters.AddWithValue("@limit", GameConstants.LEADERBOARD_MAX_ENTRIES);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                scores.Add(new ScoreEntry
                {
                    Id = reader.GetInt32(0),
                    PlayerName = reader.GetString(1),
                    Score = reader.GetInt32(2),
                    KillCount = reader.GetInt32(3),
                    Level = reader.GetInt32(4),
                    SurvivalTime = reader.GetDouble(5),
                    Date = reader.GetString(6)
                });
            }
            return scores;
        }
    }
}
