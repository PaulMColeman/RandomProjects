using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Web;
using FacilityStatsApp.Models;

namespace FacilityStatsApp.Database
{
    public class DatabaseHelper
    {
        private static string GetDatabasePath()
        {
            string dbPath = ConfigurationManager.AppSettings["DatabasePath"];
            if (dbPath.StartsWith("~"))
            {
                dbPath = HttpContext.Current.Server.MapPath(dbPath);
            }
            return dbPath;
        }

        private static string GetConnectionString()
        {
            string dbPath = GetDatabasePath();
            return $"Data Source={dbPath};Version=3;";
        }

        public static void InitializeDatabase()
        {
            string dbPath = GetDatabasePath();
            string directory = Path.GetDirectoryName(dbPath);

            // Ensure the directory exists
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            bool dbExists = File.Exists(dbPath);

            if (!dbExists)
            {
                SQLiteConnection.CreateFile(dbPath);
            }

            using (var connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS FacilityStats (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FacilityName TEXT NOT NULL,
                        FacilityAbv TEXT NOT NULL,
                        ReportDate TEXT NOT NULL,
                        BedsideCount INTEGER NOT NULL,
                        SelfCount INTEGER NOT NULL,
                        TotalCount INTEGER NOT NULL,
                        CreatedAt TEXT NOT NULL,
                        CreatedBy TEXT
                    );

                    CREATE INDEX IF NOT EXISTS idx_facility_date
                    ON FacilityStats(FacilityAbv, ReportDate);

                    CREATE INDEX IF NOT EXISTS idx_report_date
                    ON FacilityStats(ReportDate);
                ";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static int InsertFacilityStats(FacilityStats stats)
        {
            using (var connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                string insertQuery = @"
                    INSERT INTO FacilityStats
                    (FacilityName, FacilityAbv, ReportDate, BedsideCount, SelfCount, TotalCount, CreatedAt, CreatedBy)
                    VALUES
                    (@FacilityName, @FacilityAbv, @ReportDate, @BedsideCount, @SelfCount, @TotalCount, @CreatedAt, @CreatedBy);

                    SELECT last_insert_rowid();
                ";

                using (var command = new SQLiteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@FacilityName", stats.FacilityName);
                    command.Parameters.AddWithValue("@FacilityAbv", stats.FacilityAbv);
                    command.Parameters.AddWithValue("@ReportDate", stats.ReportDate.ToString("yyyy-MM-dd"));
                    command.Parameters.AddWithValue("@BedsideCount", stats.BedsideCount);
                    command.Parameters.AddWithValue("@SelfCount", stats.SelfCount);
                    command.Parameters.AddWithValue("@TotalCount", stats.TotalCount);
                    command.Parameters.AddWithValue("@CreatedAt", stats.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                    command.Parameters.AddWithValue("@CreatedBy", stats.CreatedBy ?? "API");

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public static List<FacilityStats> GetAllStats(DateTime? startDate = null, DateTime? endDate = null, string facilityAbv = null)
        {
            var stats = new List<FacilityStats>();

            using (var connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                string query = "SELECT * FROM FacilityStats WHERE 1=1";

                if (startDate.HasValue)
                    query += " AND DATE(ReportDate) >= DATE(@StartDate)";

                if (endDate.HasValue)
                    query += " AND DATE(ReportDate) <= DATE(@EndDate)";

                if (!string.IsNullOrEmpty(facilityAbv))
                    query += " AND FacilityAbv = @FacilityAbv";

                query += " ORDER BY ReportDate DESC, FacilityName";

                using (var command = new SQLiteCommand(query, connection))
                {
                    if (startDate.HasValue)
                        command.Parameters.AddWithValue("@StartDate", startDate.Value.ToString("yyyy-MM-dd"));

                    if (endDate.HasValue)
                        command.Parameters.AddWithValue("@EndDate", endDate.Value.ToString("yyyy-MM-dd"));

                    if (!string.IsNullOrEmpty(facilityAbv))
                        command.Parameters.AddWithValue("@FacilityAbv", facilityAbv);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            stats.Add(new FacilityStats
                            {
                                Id = reader.GetInt32(0),
                                FacilityName = reader.GetString(1),
                                FacilityAbv = reader.GetString(2),
                                ReportDate = DateTime.Parse(reader.GetString(3)),
                                BedsideCount = reader.GetInt32(4),
                                SelfCount = reader.GetInt32(5),
                                TotalCount = reader.GetInt32(6),
                                CreatedAt = DateTime.Parse(reader.GetString(7)),
                                CreatedBy = reader.IsDBNull(8) ? null : reader.GetString(8)
                            });
                        }
                    }
                }
            }

            return stats;
        }

        public static List<DailySummary> GetDailySummaries(DateTime? startDate = null, DateTime? endDate = null)
        {
            var summaries = new List<DailySummary>();

            using (var connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                string query = @"
                    SELECT
                        ReportDate,
                        COUNT(DISTINCT FacilityAbv) as TotalFacilities,
                        SUM(BedsideCount) as TotalBedsideCount,
                        SUM(SelfCount) as TotalSelfCount,
                        SUM(TotalCount) as TotalOverallCount
                    FROM FacilityStats
                    WHERE 1=1";

                if (startDate.HasValue)
                    query += " AND DATE(ReportDate) >= DATE(@StartDate)";

                if (endDate.HasValue)
                    query += " AND DATE(ReportDate) <= DATE(@EndDate)";

                query += " GROUP BY ReportDate ORDER BY ReportDate DESC";

                using (var command = new SQLiteCommand(query, connection))
                {
                    if (startDate.HasValue)
                        command.Parameters.AddWithValue("@StartDate", startDate.Value.ToString("yyyy-MM-dd"));

                    if (endDate.HasValue)
                        command.Parameters.AddWithValue("@EndDate", endDate.Value.ToString("yyyy-MM-dd"));

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            summaries.Add(new DailySummary
                            {
                                ReportDate = DateTime.Parse(reader.GetString(0)),
                                TotalFacilities = reader.GetInt32(1),
                                TotalBedsideCount = reader.GetInt32(2),
                                TotalSelfCount = reader.GetInt32(3),
                                TotalOverallCount = reader.GetInt32(4)
                            });
                        }
                    }
                }
            }

            return summaries;
        }

        public static List<FacilitySummary> GetFacilitySummaries(DateTime? startDate = null, DateTime? endDate = null)
        {
            var summaries = new List<FacilitySummary>();

            using (var connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                string query = @"
                    SELECT
                        FacilityName,
                        FacilityAbv,
                        COUNT(*) as TotalRecords,
                        SUM(BedsideCount) as TotalBedsideCount,
                        SUM(SelfCount) as TotalSelfCount,
                        SUM(TotalCount) as TotalOverallCount,
                        MAX(ReportDate) as LatestReportDate
                    FROM FacilityStats
                    WHERE 1=1";

                if (startDate.HasValue)
                    query += " AND DATE(ReportDate) >= DATE(@StartDate)";

                if (endDate.HasValue)
                    query += " AND DATE(ReportDate) <= DATE(@EndDate)";

                query += " GROUP BY FacilityAbv, FacilityName ORDER BY FacilityName";

                using (var command = new SQLiteCommand(query, connection))
                {
                    if (startDate.HasValue)
                        command.Parameters.AddWithValue("@StartDate", startDate.Value.ToString("yyyy-MM-dd"));

                    if (endDate.HasValue)
                        command.Parameters.AddWithValue("@EndDate", endDate.Value.ToString("yyyy-MM-dd"));

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            summaries.Add(new FacilitySummary
                            {
                                FacilityName = reader.GetString(0),
                                FacilityAbv = reader.GetString(1),
                                TotalRecords = reader.GetInt32(2),
                                TotalBedsideCount = reader.GetInt32(3),
                                TotalSelfCount = reader.GetInt32(4),
                                TotalOverallCount = reader.GetInt32(5),
                                LatestReportDate = DateTime.Parse(reader.GetString(6))
                            });
                        }
                    }
                }
            }

            return summaries;
        }

        public static bool CheckIfRecordExists(string facilityAbv, DateTime reportDate)
        {
            using (var connection = new SQLiteConnection(GetConnectionString()))
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM FacilityStats WHERE FacilityAbv = @FacilityAbv AND DATE(ReportDate) = DATE(@ReportDate)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FacilityAbv", facilityAbv);
                    command.Parameters.AddWithValue("@ReportDate", reportDate.ToString("yyyy-MM-dd"));

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}
