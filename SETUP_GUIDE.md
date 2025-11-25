# Facility Statistics App - Setup Guide

## Visual Studio 2022 Setup Instructions

This guide walks you through setting up the Facility Statistics App in Visual Studio 2022 on your Windows workstation.

## Project Overview

This is a self-contained ASP.NET Web Application using .NET Framework 4.8 that:
- Accepts statistics from multiple facilities via a REST API endpoint
- Stores data in a SQLite database (no external database server required)
- Provides a web-based reporting interface with Bootstrap styling
- Runs entirely within IIS with no additional software requirements on the server

## Prerequisites

- Windows workstation with Visual Studio 2022 installed
- Visual Studio 2022 with ASP.NET and web development workload
- IIS (Internet Information Services) enabled on Windows
- .NET Framework 4.8 (should be included with VS 2022)

## Step 1: Open the Project in Visual Studio 2022

1. **Copy the project folder** to your Windows machine
2. **Open Visual Studio 2022**
3. **Open the solution:**
   - File → Open → Project/Solution
   - Navigate to `FacilityStatsApp.sln`
   - Click Open

## Step 2: Restore NuGet Packages

Visual Studio should automatically restore NuGet packages. If not:

1. Right-click on the solution in Solution Explorer
2. Select **"Restore NuGet Packages"**
3. Wait for all packages to download and install

### Required NuGet Packages:
- Microsoft.AspNet.Mvc (5.2.9)
- Microsoft.AspNet.WebApi (5.2.9)
- Microsoft.AspNet.WebPages (3.2.9)
- System.Data.SQLite.Core (1.0.118.0)
- Newtonsoft.Json (13.0.3)
- Bootstrap (via CDN in views)

## Step 3: Configure the Application

### Update API Key

1. Open `Web.config`
2. Find the `appSettings` section
3. Change the API key:

```xml
<add key="ApiKey" value="your-secure-api-key-here" />
```

**Important:** Use a strong, unique API key in production!

### Database Configuration

The SQLite database is automatically created in the `App_Data` folder on first run. No configuration needed!

Default location: `~/App_Data/FacilityStats.db`

## Step 4: Build the Project

1. In Visual Studio, select **Build → Build Solution** (or press Ctrl+Shift+B)
2. Check the Output window for any errors
3. Ensure build succeeds with no errors

## Step 5: Test Locally with IIS Express

1. Press **F5** or click the green "Play" button in Visual Studio
2. The application should open in your default browser at `http://localhost:5000`
3. You should see the home page with the dashboard

### Test the API Endpoint

Open PowerShell and run:

```powershell
$headers = @{
    "Authorization" = "Bearer your-api-key-here"
    "Content-Type" = "application/json"
}

$body = @{
    facility_name = "Test Facility"
    facility_abv = "TST"
    report_date = "2025-11-24"
    bedside_count = 150
    self_count = 75
    total_count = 225
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/submit-stats" -Method POST -Headers $headers -Body $body
```

## Step 6: Publish to IIS

### Method 1: Publish via Visual Studio

1. Right-click on the **FacilityStatsApp** project in Solution Explorer
2. Select **Publish**
3. Choose **Folder** as publish target
4. Select a destination folder (e.g., `C:\inetpub\FacilityStatsApp`)
5. Click **Publish**

### Method 2: Manual Copy

1. Build the project in **Release** mode
2. Copy the entire `bin` folder contents
3. Copy all folders: `Content`, `Scripts`, `Views`, `App_Data`
4. Copy files: `Web.config`, `Global.asax`, `favicon.ico`

## Step 7: Configure IIS

### Create Application Pool

1. Open **IIS Manager** (inetmgr)
2. Right-click **Application Pools** → **Add Application Pool**
3. Settings:
   - Name: `FacilityStatsAppPool`
   - .NET CLR Version: `.NET CLR Version v4.0.30319`
   - Managed Pipeline Mode: `Integrated`
4. Click **OK**

### Create Website or Application

#### Option A: Create as a New Website

1. Right-click **Sites** → **Add Website**
2. Settings:
   - Site name: `FacilityStatsApp`
   - Application pool: `FacilityStatsAppPool`
   - Physical path: Point to published folder
   - Binding: HTTP, Port 5000 (or your preferred port)
3. Click **OK**

#### Option B: Create as an Application under Default Web Site

1. Right-click **Default Web Site** → **Add Application**
2. Settings:
   - Alias: `FacilityStats`
   - Application pool: `FacilityStatsAppPool`
   - Physical path: Point to published folder
3. Click **OK**
4. Access at: `http://localhost/FacilityStats`

### Set Permissions

1. Navigate to the published folder in Windows Explorer
2. Right-click the folder → **Properties** → **Security**
3. Add **IIS_IUSRS** with **Read & Execute** permissions
4. Add **IIS_IUSRS** with **Modify** permissions to the `App_Data` folder (for database writes)

### Configure Application Settings

1. In IIS Manager, select your site/application
2. Double-click **Application Settings**
3. Verify the API key and database path are correct

## Step 8: Test the Deployed Application

1. Open a browser and navigate to your site (e.g., `http://localhost:5000`)
2. You should see the home page
3. Test the API endpoint using the PowerShell command (update the URL)

## Troubleshooting

### Common Issues

#### 1. HTTP Error 500.19 - Configuration Error
**Solution:** Ensure .NET Framework 4.8 is installed and the Application Pool is set to .NET CLR v4.0

#### 2. HTTP Error 403 - Forbidden
**Solution:** Check folder permissions. IIS_IUSRS needs Read access.

#### 3. HTTP Error 404.0 - Not Found
**Solution:**
- Ensure ASP.NET is registered with IIS
- Run: `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\aspnet_regiis.exe -i`

#### 4. SQLite Database Not Created
**Solution:**
- Ensure App_Data folder exists
- Give IIS_IUSRS Modify permissions to App_Data folder
- Check Web.config for correct database path

#### 5. API Returns 401 Unauthorized
**Solution:**
- Verify the Authorization header is correct
- Check that the API key in Web.config matches the one in your request
- Format: `Authorization: Bearer your-api-key-here`

#### 6. NuGet Package Errors
**Solution:**
- Close Visual Studio
- Delete the `packages` folder in the solution directory
- Delete `bin` and `obj` folders
- Reopen Visual Studio and restore packages

## Project Structure

```
FacilityStatsApp/
├── App_Data/                   # SQLite database location
├── App_Start/                  # Application startup configuration
│   ├── RouteConfig.cs
│   └── WebApiConfig.cs
├── Content/                    # CSS files
│   └── site.css
├── Controllers/                # MVC and API Controllers
│   ├── HomeController.cs       # Home page controller
│   ├── ReportsController.cs    # Reports pages controller
│   └── StatsApiController.cs   # API endpoint controller
├── Database/                   # Database access layer
│   └── DatabaseHelper.cs       # SQLite operations
├── Helpers/                    # Helper classes
│   └── ApiKeyAuthAttribute.cs  # API authentication
├── Models/                     # Data models
│   ├── FacilityStats.cs        # Main data model
│   └── ReportViewModel.cs      # View models for reports
├── Properties/
│   └── AssemblyInfo.cs
├── Scripts/                    # JavaScript files
│   └── site.js
├── Views/                      # Razor views
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Reports/
│   │   ├── Index.cshtml
│   │   ├── Daily.cshtml
│   │   └── Facility.cshtml
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── _ViewStart.cshtml
│   └── Web.config
├── Global.asax                 # Application entry point
├── Web.config                  # Application configuration
└── packages.config             # NuGet packages
```

## API Documentation

### Submit Statistics Endpoint

**URL:** `/api/submit-stats`
**Method:** `POST`
**Authentication:** Bearer Token (API Key)

**Headers:**
```
Authorization: Bearer your-api-key-here
Content-Type: application/json
```

**Request Body:**
```json
{
    "facility_name": "Your Facility Name",
    "facility_abv": "FAC",
    "report_date": "2025-11-24",
    "bedside_count": 150,
    "self_count": 75,
    "total_count": 225
}
```

**Success Response (201 Created):**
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

**Error Responses:**

- **400 Bad Request:** Invalid or missing data
- **401 Unauthorized:** Invalid or missing API key
- **409 Conflict:** Record already exists for this facility and date
- **500 Internal Server Error:** Server error

### Health Check Endpoint

**URL:** `/api/health`
**Method:** `GET`
**Authentication:** None

**Success Response (200 OK):**
```json
{
    "Success": true,
    "Message": "API is running",
    "Data": {
        "timestamp": "2025-11-24 10:30:45",
        "version": "1.0.0"
    }
}
```

## Frontend Pages

### Home Page
- URL: `/` or `/Home/Index`
- Shows last 7 days of statistics
- Quick overview cards with totals

### All Reports
- URL: `/Reports/Index`
- Complete overview of all statistics
- Facility summaries
- Recent 50 records

### Daily Reports
- URL: `/Reports/Daily`
- Daily aggregated statistics
- Date range filtering
- Shows which facilities reported each day

### Facility Reports
- URL: `/Reports/Facility`
- Statistics grouped by facility
- Facility selection dropdown
- Date range filtering
- Detailed facility metrics

## Security Considerations

1. **Change the default API key** in Web.config before deploying to production
2. **Use HTTPS** in production environments
3. **Implement IP whitelisting** if possible for API endpoints
4. **Regular backups** of the SQLite database
5. **Monitor** the App_Data folder size

## Backup and Maintenance

### Backup the Database

The SQLite database file is located at:
```
[Application Root]\App_Data\FacilityStats.db
```

Simply copy this file to back it up. The database is a single file.

### View Database Contents

You can use any SQLite browser tool:
- DB Browser for SQLite (free)
- SQLite Studio (free)
- Or connect via connection string

## Support and Maintenance

### Viewing Logs

Check IIS logs for errors:
- Default location: `C:\inetpub\logs\LogFiles`

### Database Location

The SQLite database will be created at:
- Development: `[Project]\App_Data\FacilityStats.db`
- Production: `[IIS Site]\App_Data\FacilityStats.db`

## Next Steps

1. ✅ Open solution in Visual Studio 2022
2. ✅ Restore NuGet packages
3. ✅ Update API key in Web.config
4. ✅ Build the solution
5. ✅ Test locally with IIS Express
6. ✅ Publish to IIS
7. ✅ Configure IIS application pool and site
8. ✅ Set folder permissions
9. ✅ Test the deployed application
10. ✅ Configure 10+ facilities to submit data

## Questions or Issues?

If you encounter any issues during setup, check the Troubleshooting section above or review the Visual Studio Output and Error List windows for specific error messages.
