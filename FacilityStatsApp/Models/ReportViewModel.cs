using System;
using System.Collections.Generic;

namespace FacilityStatsApp.Models
{
    public class ReportViewModel
    {
        public List<FacilityStats> AllStats { get; set; }
        public List<DailySummary> DailySummaries { get; set; }
        public List<FacilitySummary> FacilitySummaries { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string SelectedFacility { get; set; }
    }

    public class DailySummary
    {
        public DateTime ReportDate { get; set; }
        public int TotalFacilities { get; set; }
        public int TotalBedsideCount { get; set; }
        public int TotalSelfCount { get; set; }
        public int TotalOverallCount { get; set; }
    }

    public class FacilitySummary
    {
        public string FacilityName { get; set; }
        public string FacilityAbv { get; set; }
        public int TotalRecords { get; set; }
        public int TotalBedsideCount { get; set; }
        public int TotalSelfCount { get; set; }
        public int TotalOverallCount { get; set; }
        public DateTime? LatestReportDate { get; set; }
    }
}
