using System;
using System.ComponentModel.DataAnnotations;

namespace FacilityStatsApp.Models
{
    public class FacilityStats
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string FacilityName { get; set; }

        [Required]
        [StringLength(10)]
        public string FacilityAbv { get; set; }

        [Required]
        public DateTime ReportDate { get; set; }

        [Required]
        public int BedsideCount { get; set; }

        [Required]
        public int SelfCount { get; set; }

        [Required]
        public int TotalCount { get; set; }

        public DateTime CreatedAt { get; set; }

        public string CreatedBy { get; set; }
    }

    // DTO for API requests
    public class SubmitStatsRequest
    {
        public string facility_name { get; set; }
        public string facility_abv { get; set; }
        public string report_date { get; set; }
        public int bedside_count { get; set; }
        public int self_count { get; set; }
        public int total_count { get; set; }
    }

    // DTO for API responses
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
