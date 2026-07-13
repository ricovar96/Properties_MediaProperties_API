# Properties MediaProperties API

Properties MediaProperties API is a .NET 8 Azure Functions project that exposes real estate property and property media data from SQL Server through secured HTTP endpoints.

The project demonstrates API design, SQL Server integration, Entity Framework Core, pagination, filtering, API key validation, and backend services for real estate listing workflows.

## Features

- Exposes property listing data through HTTP-triggered Azure Functions.
- Supports filters such as status, city, property type, price range, bedrooms, and bathrooms.
- Returns paginated property results.
- Retrieves property details by listing key.
- Exposes media/photo records for each property.
- Uses Entity Framework Core with SQL Server.
- Uses API key validation for protected endpoints.
- Includes a public shared-property endpoint with Open Graph metadata for social sharing.
- Supports website visibility flags to control which properties appear in API responses.

## Tech Stack

- .NET 8
- C#
- Azure Functions v4
- Entity Framework Core
- SQL Server
- HTTP APIs
- API Key Authentication
- Open Graph Metadata

## Project Structure

```text
Properties_MediaProperties_API/
│
├── Data/
│   └── RealStateDbContext.cs
│
├── Entities/
│   ├── Property.cs
│   └── PropertyMedia.cs
│
├── Extensions/
│   └── QueryableExtensions.cs
│
├── Functions/
│   ├── PropertiesFunctions.cs
│   └── PropertyMediaFunctions.cs
│
├── Models/
│   ├── PagedResult.cs
│   ├── PropertyDto.cs
│   └── PropertyMediaDto.cs
│
├── Services/
│   ├── ApiKeyAuthService.cs
│   └── PropertyService.cs
│
├── Program.cs
├── host.json
└── local.settings.example.json
```

## API Endpoints

Protected endpoints require an `APIKEY` header.

```http
GET /api/properties
GET /api/properties/{listingKey}
GET /api/propertymedia?listingKey={listingKey}
GET /api/properties/{listingKey}/media
```

Public social sharing endpoint:

```http
GET /api/shared/property/{listingKey}
```

## Example Request

```http
GET /api/properties?city=KISSIMMEE&minPrice=300000&beds=3&page=1&pageSize=10
APIKEY: YOUR_API_KEY
```

## Configuration

Create a local `local.settings.json` file based on `local.settings.example.json`.

Example:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "SqlConnectionString": "Server=YOUR_SERVER;Database=YOUR_DATABASE;Trusted_Connection=True;TrustServerCertificate=True;",
    "APIKEY": "YOUR_API_KEY"
  }
}
```

## Security Note

Do not commit your real `local.settings.json` file.

Your real SQL Server connection string, API key, Azure settings, and publish profiles should remain private. This repository should only include `local.settings.example.json` as a safe template.

Your `.gitignore` should include:

```gitignore
local.settings.json
*.user
bin/
obj/
.vs/
Properties/PublishProfiles/
serviceDependencies.local.json
serviceDependencies.local.json.user
```

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/ricovar96/Properties_MediaProperties_API.git
cd Properties_MediaProperties_API
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Create local settings

For Windows PowerShell:

```powershell
Copy-Item .\Properties_MediaProperties_API\local.settings.example.json .\Properties_MediaProperties_API\local.settings.json
```

For macOS/Linux:

```bash
cp ./Properties_MediaProperties_API/local.settings.example.json ./Properties_MediaProperties_API/local.settings.json
```

Then update:

- `SqlConnectionString`
- `APIKEY`

### 4. Build the project

```bash
dotnet build
```

### 5. Run locally

```bash
func start
```

## Purpose

This project was created to demonstrate backend API development for real estate listing data using Azure Functions, .NET, SQL Server, Entity Framework Core, API security, pagination, filtering, and media retrieval.

It highlights experience with:

- API design
- Azure Functions
- SQL Server integration
- Entity Framework Core
- API key validation
- Pagination and filtering
- Real estate property data
- Property media retrieval
- Backend service architecture

## Future Improvements

- Add Swagger/OpenAPI documentation.
- Add unit tests for services and functions.
- Add environment-based configuration.
- Add application insights logging.
- Add rate limiting.
- Add caching for frequently requested property data.
- Add deployment pipeline with GitHub Actions.

## Author

Fabian Rico  
Full Stack Software Developer  

GitHub: https://github.com/ricovar96  
LinkedIn: https://www.linkedin.com/in/fabianrico