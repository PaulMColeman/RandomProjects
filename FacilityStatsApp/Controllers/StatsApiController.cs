using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using FacilityStatsApp.Database;
using FacilityStatsApp.Helpers;
using FacilityStatsApp.Models;

namespace FacilityStatsApp.Controllers
{
    [RoutePrefix("api")]
    public class StatsApiController : ApiController
    {
        /// <summary>
        /// Submit facility statistics
        /// POST /api/submit-stats
        /// </summary>
        [HttpPost]
        [Route("submit-stats")]
        [ApiKeyAuth]
        public HttpResponseMessage SubmitStats([FromBody] SubmitStatsRequest request)
        {
            try
            {
                // Validate request
                if (request == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest,
                        new ApiResponse
                        {
                            Success = false,
                            Message = "Request body is required"
                        });
                }

                if (string.IsNullOrWhiteSpace(request.facility_name))
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest,
                        new ApiResponse
                        {
                            Success = false,
                            Message = "facility_name is required"
                        });
                }

                if (string.IsNullOrWhiteSpace(request.facility_abv))
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest,
                        new ApiResponse
                        {
                            Success = false,
                            Message = "facility_abv is required"
                        });
                }

                if (string.IsNullOrWhiteSpace(request.report_date))
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest,
                        new ApiResponse
                        {
                            Success = false,
                            Message = "report_date is required"
                        });
                }

                // Parse the report date
                DateTime reportDate;
                if (!DateTime.TryParse(request.report_date, out reportDate))
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest,
                        new ApiResponse
                        {
                            Success = false,
                            Message = "Invalid report_date format. Use YYYY-MM-DD"
                        });
                }

                // Validate counts
                if (request.bedside_count < 0 || request.self_count < 0 || request.total_count < 0)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest,
                        new ApiResponse
                        {
                            Success = false,
                            Message = "Counts cannot be negative"
                        });
                }

                // Check if record already exists
                if (DatabaseHelper.CheckIfRecordExists(request.facility_abv, reportDate))
                {
                    return Request.CreateResponse(HttpStatusCode.Conflict,
                        new ApiResponse
                        {
                            Success = false,
                            Message = $"A record for {request.facility_abv} on {reportDate:yyyy-MM-dd} already exists"
                        });
                }

                // Create the stats object
                var stats = new FacilityStats
                {
                    FacilityName = request.facility_name,
                    FacilityAbv = request.facility_abv,
                    ReportDate = reportDate,
                    BedsideCount = request.bedside_count,
                    SelfCount = request.self_count,
                    TotalCount = request.total_count,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "API"
                };

                // Insert into database
                int id = DatabaseHelper.InsertFacilityStats(stats);

                return Request.CreateResponse(HttpStatusCode.Created,
                    new ApiResponse
                    {
                        Success = true,
                        Message = "Stats submitted successfully",
                        Data = new
                        {
                            id = id,
                            facility_name = stats.FacilityName,
                            facility_abv = stats.FacilityAbv,
                            report_date = stats.ReportDate.ToString("yyyy-MM-dd"),
                            created_at = stats.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
                        }
                    });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError,
                    new ApiResponse
                    {
                        Success = false,
                        Message = $"An error occurred: {ex.Message}"
                    });
            }
        }

        /// <summary>
        /// Health check endpoint
        /// GET /api/health
        /// </summary>
        [HttpGet]
        [Route("health")]
        public HttpResponseMessage HealthCheck()
        {
            return Request.CreateResponse(HttpStatusCode.OK,
                new ApiResponse
                {
                    Success = true,
                    Message = "API is running",
                    Data = new
                    {
                        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        version = "1.0.0"
                    }
                });
        }
    }
}
