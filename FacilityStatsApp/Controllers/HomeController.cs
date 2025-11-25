using System;
using System.Web.Mvc;
using FacilityStatsApp.Database;
using FacilityStatsApp.Models;

namespace FacilityStatsApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            try
            {
                // Get recent stats for the home page
                var recentStats = DatabaseHelper.GetAllStats(
                    startDate: DateTime.Now.AddDays(-7),
                    endDate: DateTime.Now
                );

                var viewModel = new ReportViewModel
                {
                    AllStats = recentStats,
                    StartDate = DateTime.Now.AddDays(-7),
                    EndDate = DateTime.Now
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading data: {ex.Message}";
                return View(new ReportViewModel());
            }
        }
    }
}
