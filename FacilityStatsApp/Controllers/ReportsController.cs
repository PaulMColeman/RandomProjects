using System;
using System.Linq;
using System.Web.Mvc;
using FacilityStatsApp.Database;
using FacilityStatsApp.Models;

namespace FacilityStatsApp.Controllers
{
    public class ReportsController : Controller
    {
        // GET: Reports
        public ActionResult Index()
        {
            try
            {
                var allStats = DatabaseHelper.GetAllStats();
                var dailySummaries = DatabaseHelper.GetDailySummaries();
                var facilitySummaries = DatabaseHelper.GetFacilitySummaries();

                var viewModel = new ReportViewModel
                {
                    AllStats = allStats,
                    DailySummaries = dailySummaries,
                    FacilitySummaries = facilitySummaries
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading reports: {ex.Message}";
                return View(new ReportViewModel());
            }
        }

        // GET: Reports/Daily
        public ActionResult Daily(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                if (!startDate.HasValue)
                    startDate = DateTime.Now.AddDays(-30);

                if (!endDate.HasValue)
                    endDate = DateTime.Now;

                var dailySummaries = DatabaseHelper.GetDailySummaries(startDate, endDate);
                var allStats = DatabaseHelper.GetAllStats(startDate, endDate);

                var viewModel = new ReportViewModel
                {
                    DailySummaries = dailySummaries,
                    AllStats = allStats,
                    StartDate = startDate,
                    EndDate = endDate
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading daily report: {ex.Message}";
                return View(new ReportViewModel());
            }
        }

        // GET: Reports/Facility
        public ActionResult Facility(string facilityAbv, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                if (!startDate.HasValue)
                    startDate = DateTime.Now.AddDays(-90);

                if (!endDate.HasValue)
                    endDate = DateTime.Now;

                var facilitySummaries = DatabaseHelper.GetFacilitySummaries(startDate, endDate);
                var allStats = string.IsNullOrEmpty(facilityAbv)
                    ? DatabaseHelper.GetAllStats(startDate, endDate)
                    : DatabaseHelper.GetAllStats(startDate, endDate, facilityAbv);

                var viewModel = new ReportViewModel
                {
                    FacilitySummaries = facilitySummaries,
                    AllStats = allStats,
                    StartDate = startDate,
                    EndDate = endDate,
                    SelectedFacility = facilityAbv
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading facility report: {ex.Message}";
                return View(new ReportViewModel());
            }
        }
    }
}
