# Facility Statistics Tracking Application

A self-contained ASP.NET Web Application (.NET Framework 4.8) for tracking and reporting facility statistics via a REST API and web-based dashboard.

## Overview

This application provides a complete solution for collecting daily statistics from multiple facilities and displaying them in various report formats. It's designed to run entirely within IIS with no external dependencies or additional software requirements on the server.

## Key Features

### API Endpoint
- RESTful API for submitting facility statistics
- Bearer token authentication for security
- JSON request/response format
- Duplicate detection (prevents resubmission of same facility/date)
- Comprehensive error handling and validation

### SQLite Database
- Self-contained database (no separate database server needed)
- Automatic database creation and initialization
- Efficient indexing for fast queries
- Single-file database for easy backup

### Web-Based Reporting Interface
- **Home Dashboard**: Quick overview of recent statistics
- **All Reports**: Complete overview with facility summaries
- **Daily Reports**: Aggregated statistics by date with filtering
- **Facility Reports**: Detailed facility-specific statistics
- Bootstrap 5 styling for modern, responsive design
- Mobile-friendly interface

### Self-Contained Deployment
- Single IIS application
- No additional frameworks or software required on server
- All dependencies bundled (via NuGet packages)
- Runs on .NET Framework 4.8 (legacy support)

## Technology Stack

- **Framework**: ASP.NET MVC 5 with Web API 2
- **Platform**: .NET Framework 4.8
- **Database**: SQLite 3
- **Frontend**: Bootstrap 5, jQuery
- **Authentication**: Custom Bearer Token
- **Hosting**: IIS (Internet Information Services)

## Quick Start

### Prerequisites
- Visual Studio 2022
- .NET Framework 4.8
- IIS with ASP.NET enabled

### Setup Steps

1. **Open the solution** in Visual Studio 2022
   ```
   FacilityStatsApp.sln
   ```

2. **Restore NuGet packages** (automatic in VS 2022)

3. **Update API key** in `Web.config`:
   ```xml
   <add key="ApiKey" value="your-secure-api-key-here" />
   ```

4. **Build the solution** (Ctrl+Shift+B)

5. **Run locally** (F5) to test with IIS Express

6. **Publish to IIS** (Right-click project → Publish)

For detailed setup instructions, see [SETUP_GUIDE.md](SETUP_GUIDE.md)

## API Usage

### Submit Statistics

**Endpoint:** `POST /api/submit-stats`

**Authentication:** Bearer Token

**Request:**
```bash
curl -X POST "http://localhost:5000/api/submit-stats" \
  -H "Authorization: Bearer your-api-key-here" \
  -H "Content-Type: application/json" \
  -d '{
    "facility_name": "Your Facility Name",
    "facility_abv": "FAC",
    "report_date": "2025-11-24",
    "bedside_count": 150,
    "self_count": 75,
    "total_count": 225
  }'
```

**Response (201 Created):**
```json
{
    "Success": true,
    "Message": "Stats submitted successfully",
    "Data": {
        "id": 1,
        "facility_name": "Your Facility Name",
        "facility_abv": "FAC",
        "report_date": "2025-11-24",
        "created_at": "2025-11-24 10:30:45"
    }
}
```

### Health Check

**Endpoint:** `GET /api/health`

**Authentication:** None

```bash
curl -X GET "http://localhost:5000/api/health"
```

For more API examples and testing scenarios, see [API_TESTING_GUIDE.md](API_TESTING_GUIDE.md)

## Project Structure

```
FacilityStatsApp/
├── App_Data/                   # SQLite database (auto-created)
├── App_Start/                  # Startup configuration
├── Controllers/                # MVC and API controllers
├── Database/                   # Data access layer
├── Models/                     # Data models and DTOs
├── Views/                      # Razor views (HTML)
├── Content/                    # CSS files
├── Scripts/                    # JavaScript files
├── Web.config                  # Configuration
└── Global.asax                 # Application entry point
```

## Web Interface

### Home Page (`/`)
- Dashboard with key metrics
- Recent 7 days statistics
- Quick links to all reports

### All Reports (`/Reports/Index`)
- Facility summary cards
- Complete statistics table
- Totals and aggregations

### Daily Reports (`/Reports/Daily`)
- Date range filtering
- Daily aggregated statistics
- Facility count per day
- Detailed breakdown by facility

### Facility Reports (`/Reports/Facility`)
- Facility selection dropdown
- Date range filtering
- Facility-specific statistics
- Historical trends

## Data Model

### FacilityStats Table
```sql
CREATE TABLE FacilityStats (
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
```

### Indexes
- `idx_facility_date`: (FacilityAbv, ReportDate)
- `idx_report_date`: (ReportDate)

## Configuration

### Web.config Settings

```xml
<appSettings>
    <!-- API Key for authentication -->
    <add key="ApiKey" value="your-api-key-here" />

    <!-- Database path (relative to App_Data) -->
    <add key="DatabasePath" value="~/App_Data/FacilityStats.db" />
</appSettings>
```

## Security Features

- **API Key Authentication**: All API endpoints protected with Bearer token
- **Input Validation**: Server-side validation of all inputs
- **SQL Injection Protection**: Parameterized queries
- **Duplicate Prevention**: Checks for existing records
- **Error Handling**: Comprehensive error handling and logging

## Deployment

### IIS Configuration

1. Create Application Pool (.NET CLR v4.0, Integrated)
2. Create Website or Application
3. Set folder permissions (IIS_IUSRS with Read & Modify on App_Data)
4. Configure application settings
5. Test the deployment

For detailed deployment instructions, see [SETUP_GUIDE.md](SETUP_GUIDE.md)

## Automated Data Submission

For facilities submitting data automatically, use the PowerShell script in [API_TESTING_GUIDE.md](API_TESTING_GUIDE.md):

- Schedule via Windows Task Scheduler
- Daily execution
- Supports multiple facilities
- Logging and error handling included

## Backup and Maintenance

### Database Backup
Simply copy the database file:
```
[Application Root]\App_Data\FacilityStats.db
```

### Viewing Database
Use any SQLite browser:
- DB Browser for SQLite
- SQLite Studio
- Or programmatic access via ADO.NET

## Troubleshooting

### Common Issues

1. **HTTP 500.19**: Ensure .NET Framework 4.8 is installed
2. **HTTP 403**: Check IIS_IUSRS permissions
3. **HTTP 404**: Register ASP.NET with IIS
4. **Database not created**: Check App_Data folder permissions
5. **API 401**: Verify API key in headers and Web.config

See [SETUP_GUIDE.md](SETUP_GUIDE.md) for detailed troubleshooting steps.

## API Response Codes

- **200 OK**: Health check successful
- **201 Created**: Statistics submitted successfully
- **400 Bad Request**: Invalid or missing data
- **401 Unauthorized**: Invalid or missing API key
- **409 Conflict**: Duplicate record (facility/date already exists)
- **500 Internal Server Error**: Server error

## Browser Compatibility

- Chrome/Edge (latest)
- Firefox (latest)
- Safari (latest)
- Internet Explorer 11+

## Mobile Support

Fully responsive design works on:
- iOS devices
- Android devices
- Tablets
- All screen sizes

## Performance

- Optimized database queries with indexes
- Efficient data retrieval
- Minimal external dependencies
- Fast page load times
- Bootstrap CDN for caching

## Future Enhancements

Potential improvements:
- Export to Excel/CSV
- Email notifications
- User authentication for web interface
- Data visualization charts/graphs
- API rate limiting
- Audit logging
- Role-based access control

## License

This project is provided as-is for internal use.

## Support

For issues and questions:
1. Check [SETUP_GUIDE.md](SETUP_GUIDE.md)
2. Review [API_TESTING_GUIDE.md](API_TESTING_GUIDE.md)
3. Contact your system administrator

## Version History

- **v1.0.0** (2025-11-24): Initial release
  - API endpoint for submitting statistics
  - Web-based reporting interface
  - SQLite database backend
  - Bootstrap 5 UI
  - IIS deployment ready

## Credits

Built with:
- ASP.NET MVC 5
- ASP.NET Web API 2
- SQLite
- Bootstrap 5
- jQuery
- Bootstrap Icons

---

**Ready to deploy!** Follow the [SETUP_GUIDE.md](SETUP_GUIDE.md) to get started.
