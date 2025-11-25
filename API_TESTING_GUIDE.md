# API Testing Guide

This guide provides examples for testing the Facility Statistics API using various tools and methods.

## Prerequisites

- Application running locally or on IIS
- Valid API key from Web.config
- Base URL (e.g., `http://localhost:5000`)

## 1. Testing with PowerShell

### Submit Statistics (Single Facility)

```powershell
# Set your API key
$apiKey = "your-api-key-here"
$baseUrl = "http://localhost:5000"

# Create headers
$headers = @{
    "Authorization" = "Bearer $apiKey"
    "Content-Type" = "application/json"
}

# Create request body
$body = @{
    facility_name = "Main Hospital"
    facility_abv = "MH"
    report_date = "2025-11-24"
    bedside_count = 150
    self_count = 75
    total_count = 225
} | ConvertTo-Json

# Send request
$response = Invoke-RestMethod -Uri "$baseUrl/api/submit-stats" -Method POST -Headers $headers -Body $body
$response
```

### Submit Statistics for Multiple Facilities

```powershell
$apiKey = "your-api-key-here"
$baseUrl = "http://localhost:5000"

$headers = @{
    "Authorization" = "Bearer $apiKey"
    "Content-Type" = "application/json"
}

# Array of facilities
$facilities = @(
    @{
        facility_name = "Main Hospital"
        facility_abv = "MH"
        report_date = "2025-11-24"
        bedside_count = 150
        self_count = 75
        total_count = 225
    },
    @{
        facility_name = "East Side Clinic"
        facility_abv = "ESC"
        report_date = "2025-11-24"
        bedside_count = 85
        self_count = 42
        total_count = 127
    },
    @{
        facility_name = "West Regional Medical"
        facility_abv = "WRM"
        report_date = "2025-11-24"
        bedside_count = 200
        self_count = 95
        total_count = 295
    },
    @{
        facility_name = "North County Hospital"
        facility_abv = "NCH"
        report_date = "2025-11-24"
        bedside_count = 120
        self_count = 60
        total_count = 180
    },
    @{
        facility_name = "South District Care"
        facility_abv = "SDC"
        report_date = "2025-11-24"
        bedside_count = 95
        self_count = 48
        total_count = 143
    }
)

# Submit each facility
foreach ($facility in $facilities) {
    $body = $facility | ConvertTo-Json
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/api/submit-stats" -Method POST -Headers $headers -Body $body
        Write-Host "✓ Success: $($facility.facility_name) - $($response.Message)" -ForegroundColor Green
    }
    catch {
        Write-Host "✗ Error: $($facility.facility_name) - $($_.Exception.Message)" -ForegroundColor Red
    }
    Start-Sleep -Milliseconds 500
}
```

### Submit Data for Multiple Days

```powershell
$apiKey = "your-api-key-here"
$baseUrl = "http://localhost:5000"

$headers = @{
    "Authorization" = "Bearer $apiKey"
    "Content-Type" = "application/json"
}

# Generate data for last 30 days
$facilities = @("MH", "ESC", "WRM", "NCH", "SDC", "DTC", "CTR", "NMC", "SMH", "EMC")
$facilityNames = @{
    "MH" = "Main Hospital"
    "ESC" = "East Side Clinic"
    "WRM" = "West Regional Medical"
    "NCH" = "North County Hospital"
    "SDC" = "South District Care"
    "DTC" = "Downtown Treatment Center"
    "CTR" = "Central Regional"
    "NMC" = "North Medical Center"
    "SMH" = "South Memorial Hospital"
    "EMC" = "East Medical Complex"
}

for ($i = 30; $i -ge 0; $i--) {
    $date = (Get-Date).AddDays(-$i).ToString("yyyy-MM-dd")

    foreach ($fac in $facilities) {
        $bedsideCount = Get-Random -Minimum 50 -Maximum 250
        $selfCount = Get-Random -Minimum 25 -Maximum 150

        $body = @{
            facility_name = $facilityNames[$fac]
            facility_abv = $fac
            report_date = $date
            bedside_count = $bedsideCount
            self_count = $selfCount
            total_count = $bedsideCount + $selfCount
        } | ConvertTo-Json

        try {
            $response = Invoke-RestMethod -Uri "$baseUrl/api/submit-stats" -Method POST -Headers $headers -Body $body
            Write-Host "✓ $date - $fac" -ForegroundColor Green
        }
        catch {
            Write-Host "✗ $date - $fac - $($_.Exception.Message)" -ForegroundColor Red
        }
        Start-Sleep -Milliseconds 100
    }
}
```

### Health Check

```powershell
$baseUrl = "http://localhost:5000"
$response = Invoke-RestMethod -Uri "$baseUrl/api/health" -Method GET
$response
```

## 2. Testing with cURL

### Submit Statistics

```bash
curl -X POST "http://localhost:5000/api/submit-stats" \
  -H "Authorization: Bearer your-api-key-here" \
  -H "Content-Type: application/json" \
  -d '{
    "facility_name": "Main Hospital",
    "facility_abv": "MH",
    "report_date": "2025-11-24",
    "bedside_count": 150,
    "self_count": 75,
    "total_count": 225
  }'
```

### Health Check

```bash
curl -X GET "http://localhost:5000/api/health"
```

## 3. Testing with Postman

### Setup

1. Open Postman
2. Create a new Collection named "Facility Stats API"
3. Add environment variables:
   - `baseUrl`: `http://localhost:5000`
   - `apiKey`: `your-api-key-here`

### Request 1: Submit Stats

- Method: `POST`
- URL: `{{baseUrl}}/api/submit-stats`
- Headers:
  - `Authorization`: `Bearer {{apiKey}}`
  - `Content-Type`: `application/json`
- Body (raw JSON):
```json
{
    "facility_name": "Main Hospital",
    "facility_abv": "MH",
    "report_date": "2025-11-24",
    "bedside_count": 150,
    "self_count": 75,
    "total_count": 225
}
```

### Request 2: Health Check

- Method: `GET`
- URL: `{{baseUrl}}/api/health`
- No authentication required

## 4. Testing with C# Console App

```csharp
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

class Program
{
    static async Task Main(string[] args)
    {
        string apiKey = "your-api-key-here";
        string baseUrl = "http://localhost:5000";

        using (var client = new HttpClient())
        {
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            var data = new
            {
                facility_name = "Main Hospital",
                facility_abv = "MH",
                report_date = "2025-11-24",
                bedside_count = 150,
                self_count = 75,
                total_count = 225
            };

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/submit-stats", content);
            var responseString = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Status: {response.StatusCode}");
            Console.WriteLine($"Response: {responseString}");
        }
    }
}
```

## 5. Testing Error Scenarios

### Missing API Key

```powershell
$body = @{
    facility_name = "Test Facility"
    facility_abv = "TST"
    report_date = "2025-11-24"
    bedside_count = 100
    self_count = 50
    total_count = 150
} | ConvertTo-Json

# No Authorization header
Invoke-RestMethod -Uri "http://localhost:5000/api/submit-stats" -Method POST -Body $body -ContentType "application/json"
# Expected: 401 Unauthorized
```

### Invalid API Key

```powershell
$headers = @{
    "Authorization" = "Bearer wrong-key"
    "Content-Type" = "application/json"
}

Invoke-RestMethod -Uri "http://localhost:5000/api/submit-stats" -Method POST -Headers $headers -Body $body
# Expected: 401 Unauthorized
```

### Missing Required Fields

```powershell
$headers = @{
    "Authorization" = "Bearer your-api-key-here"
    "Content-Type" = "application/json"
}

$body = @{
    facility_name = "Test Facility"
    # Missing facility_abv
    report_date = "2025-11-24"
    bedside_count = 100
    self_count = 50
    total_count = 150
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/submit-stats" -Method POST -Headers $headers -Body $body
# Expected: 400 Bad Request
```

### Invalid Date Format

```powershell
$body = @{
    facility_name = "Test Facility"
    facility_abv = "TST"
    report_date = "11/24/2025"  # Wrong format
    bedside_count = 100
    self_count = 50
    total_count = 150
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/submit-stats" -Method POST -Headers $headers -Body $body
# Expected: 400 Bad Request
```

### Duplicate Entry

```powershell
# Submit the same data twice
$body = @{
    facility_name = "Test Facility"
    facility_abv = "TST"
    report_date = "2025-11-24"
    bedside_count = 100
    self_count = 50
    total_count = 150
} | ConvertTo-Json

# First submission - should succeed
Invoke-RestMethod -Uri "http://localhost:5000/api/submit-stats" -Method POST -Headers $headers -Body $body

# Second submission - should fail
Invoke-RestMethod -Uri "http://localhost:5000/api/submit-stats" -Method POST -Headers $headers -Body $body
# Expected: 409 Conflict
```

## 6. Automated Daily Submission Script

Save this as a PowerShell script to run daily via Task Scheduler:

```powershell
# DailySubmission.ps1
# Run this script daily to submit stats for all facilities

param(
    [Parameter(Mandatory=$true)]
    [string]$ApiKey,

    [Parameter(Mandatory=$true)]
    [string]$BaseUrl
)

$headers = @{
    "Authorization" = "Bearer $ApiKey"
    "Content-Type" = "application/json"
}

$today = Get-Date -Format "yyyy-MM-dd"

# Define your facilities here
$facilities = @(
    @{ name = "Main Hospital"; abv = "MH"; bedside = 150; self = 75 },
    @{ name = "East Clinic"; abv = "EC"; bedside = 85; self = 42 },
    @{ name = "West Medical"; abv = "WM"; bedside = 200; self = 95 },
    @{ name = "North Hospital"; abv = "NH"; bedside = 120; self = 60 },
    @{ name = "South Care"; abv = "SC"; bedside = 95; self = 48 },
    @{ name = "Downtown Center"; abv = "DC"; bedside = 110; self = 55 },
    @{ name = "Central Regional"; abv = "CR"; bedside = 175; self = 88 },
    @{ name = "North Medical"; abv = "NM"; bedside = 130; self = 65 },
    @{ name = "South Memorial"; abv = "SM"; bedside = 145; self = 72 },
    @{ name = "East Complex"; abv = "EC2"; bedside = 160; self = 80 }
)

$logFile = "C:\Logs\FacilityStats_$(Get-Date -Format 'yyyyMMdd').log"

foreach ($facility in $facilities) {
    $body = @{
        facility_name = $facility.name
        facility_abv = $facility.abv
        report_date = $today
        bedside_count = $facility.bedside
        self_count = $facility.self
        total_count = $facility.bedside + $facility.self
    } | ConvertTo-Json

    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl/api/submit-stats" -Method POST -Headers $headers -Body $body
        $message = "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') - SUCCESS - $($facility.abv) - $($facility.name)"
        Write-Host $message -ForegroundColor Green
        Add-Content -Path $logFile -Value $message
    }
    catch {
        $message = "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') - ERROR - $($facility.abv) - $($_.Exception.Message)"
        Write-Host $message -ForegroundColor Red
        Add-Content -Path $logFile -Value $message
    }

    Start-Sleep -Milliseconds 500
}
```

### Run the script:

```powershell
.\DailySubmission.ps1 -ApiKey "your-api-key-here" -BaseUrl "http://your-server:5000"
```

## 7. Expected Response Formats

### Success Response (201 Created)

```json
{
    "Success": true,
    "Message": "Stats submitted successfully",
    "Data": {
        "id": 123,
        "facility_name": "Main Hospital",
        "facility_abv": "MH",
        "report_date": "2025-11-24",
        "created_at": "2025-11-24 10:30:45"
    }
}
```

### Error Response (400 Bad Request)

```json
{
    "Success": false,
    "Message": "facility_name is required",
    "Data": null
}
```

### Error Response (401 Unauthorized)

```json
{
    "Success": false,
    "Message": "Invalid API Key"
}
```

### Error Response (409 Conflict)

```json
{
    "Success": false,
    "Message": "A record for MH on 2025-11-24 already exists",
    "Data": null
}
```

## 8. Monitoring and Validation

After submitting data, verify it in the web interface:

1. Open browser to: `http://localhost:5000`
2. Navigate to **Reports → All Reports**
3. Verify your submitted data appears in the tables
4. Check **Daily Reports** for aggregated statistics
5. Use **Facility Reports** to view facility-specific data

## Tips

- Always use HTTPS in production
- Store API keys securely (not in scripts)
- Implement retry logic for network failures
- Log all API calls for auditing
- Monitor response times
- Set up alerts for failed submissions
