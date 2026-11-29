
using System;
using System.IO;
using System.Data;
using Microsoft.Data.Sqlite;

namespace toli_bichig_ahin_hiiv
{
    public static class Database
    {
        public static string FolderPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "ToliBichig");

        public static string DbPath =
            Path.Combine(FolderPath, "dict.db");

        public static string ConnectionString =
            new SqliteConnectionStringBuilder
            {
                DataSource = DbPath,
                ForeignKeys = true,
                DefaultTimeout = 5
            }.ToString();

        public static void Initialize()
        {
            Directory.CreateDirectory(FolderPath);

            using var con =
                new SqliteConnection(ConnectionString);
            con.Open();

            using var transaction = con.BeginTransaction();
            using var cmd = con.CreateCommand();
            cmd.Transaction = transaction;

            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Words (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    English TEXT NOT NULL,
                    Mongolian TEXT NOT NULL,
                    Russian TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS SavedWords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    WordId INTEGER NOT NULL UNIQUE,
                    FOREIGN KEY (WordId) REFERENCES Words(Id)
                );

                CREATE TABLE IF NOT EXISTS AppSettings (
                    Key TEXT PRIMARY KEY,
                    Value TEXT
                );

                INSERT INTO Words
                    (English, Mongolian, Russian)
                SELECT English, Mongolian, Russian
                FROM (
                    SELECT 'one' AS English,
                           'нэг' AS Mongolian,
                           'один' AS Russian
                    UNION ALL SELECT 'two','хоёр','два'
                    UNION ALL SELECT 'three','гурав','три'
                    UNION ALL SELECT 'four','дөрөв','четыре'
                    UNION ALL SELECT 'five','тав','пять'
                    UNION ALL SELECT 'six','зургаа','шесть'
                    UNION ALL SELECT 'seven','долоо','семь'
                    UNION ALL SELECT 'eight','найм','восемь'
                    UNION ALL SELECT 'nine','ес','девять'
                    UNION ALL SELECT 'ten','арав','десять'
                )
                WHERE NOT EXISTS (
                    SELECT 1 FROM AppSettings
                    WHERE Key = 'Initialized'
                )
                AND NOT EXISTS (SELECT 1 FROM Words);

                INSERT OR IGNORE INTO AppSettings
                    VALUES ('Initialized', '1');
            ";

            cmd.ExecuteNonQuery();
            transaction.Commit();
        }

        // Өгөгдлийн сангаас мэдээлэл унших
        public static DataTable Read(string sql)
        {
            using var con =
                new SqliteConnection(ConnectionString);

            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;

            using var reader = cmd.ExecuteReader();

            DataTable result = new DataTable();
            result.Load(reader);

            return result;
        }

        // SQL команд ажиллуулах
        public static void Execute(
            string sql,
            params SqliteParameter[] parameters)
        {
            using var con =
                new SqliteConnection(ConnectionString);

            con.Open();

            using var transaction = con.BeginTransaction();
            using var cmd = con.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = sql;
            cmd.Parameters.AddRange(parameters);

            cmd.ExecuteNonQuery();
            transaction.Commit();
        }
    }
}
