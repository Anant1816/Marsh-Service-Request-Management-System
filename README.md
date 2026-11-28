# Marsh IT Service Desk Management

A full-stack implementation of the **IT Service Desk Management** capstone shown in the uploaded assessment screenshots.

- **Presentation layer:** React 18 + Vite + React Router + Axios
- **Service layer:** ASP.NET Core 9 Web API
- **Data access layer:** Repository pattern + Entity Framework Core 9.0.9
- **Database:** SQLite (`Database/ServiceDeskDB.db`)
- **Authentication/authorization:** JWT bearer authentication, role-based authorization, user ownership checks, PBKDF2 password hashing
- **AI:** Azure AI Foundry Persistent Agent using the deployed `gpt-4o` model

The React application is the presentation layer. No MVC/Razor frontend is used.

## 1. Project structure

```text
MarshServiceRequest/
├── backend/
│   ├── MarshServiceRequest.DAL/                 # EF Core Class Library
│   │   ├── Models/ (Role, User, Status, ServiceRequest, SummaryResponse)
│   │   ├── Data/ (HelpDeskDbContext, DatabaseSeeder)
│   │   ├── Migrations/ (InitialCreate + ModelSnapshot)
│   │   ├── Repositories/ (IRepository, Repository)
│   │   └── MarshServiceRequest.DAL.csproj
│   ├── MarshServiceRequest.BLL/                 # Business/Service Layer Class Library
│   │   ├── Services/ (IHelpDeskService, HelpDeskService, IAiSummaryService, AzureFoundryAgentSummaryService)
│   │   └── MarshServiceRequest.BLL.csproj
│   └── MarshServiceRequest.Api/                 # Presentation/API Layer
│       ├── Controllers/ITSRPAPIController.cs
│       ├── DTOs/LoginRequest.cs
│       ├── Security/TokenService.cs
│       ├── Properties/launchSettings.json
│       ├── appsettings.json
│       ├── MarshServiceRequest.Api.csproj
│       └── Program.cs
├── frontend/                                    # React Presentation Layer
│   ├── src/components/ (AppShell, ProtectedRoute, RequestTable, StatusBadge)
│   ├── src/context/AuthContext.jsx
│   ├── src/pages/ (Login, UserDashboard, AdminDashboard, New, Edit, Delete, Re-open)
│   ├── src/api.js, App.jsx, main.jsx, styles.css
│   ├── package.json, vite.config.js, index.html
└── README.md
```

## 2. Framework and package requirements

The API targets **.NET 9** and pins the assessment's EF Core packages:

- `Microsoft.EntityFrameworkCore.Sqlite` **9.0.9**
- `Microsoft.EntityFrameworkCore.Tools` **9.0.9**
- `Azure.AI.Agents.Persistent` **1.1.0**
- `Azure.Identity` **1.17.1**
- `Microsoft.AspNetCore.Authentication.JwtBearer` **9.0.9**

The React frontend installs `axios`, `react-router-dom`, `react`, and `react-dom`. Vite is used as the React development/build tool.

## 3. Run locally (Windows / Visual Studio Code)

### Prerequisites

Install:

1. .NET 9 SDK
2. Node.js 20 or newer (npm included)
3. Visual Studio Code (or Visual Studio 2022 with the .NET workload)

### Start the API

Open a terminal in `backend/MarshServiceRequest.Api`:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 9.0.9
dotnet ef database update --project ../MarshServiceRequest.DAL --startup-project .
dotnet build
dotnet dev-certs https --trust
dotnet run
```

The API listens on:

- HTTPS: `https://localhost:5193`
- HTTP: `http://localhost:5192`

The first run applies the included `InitialCreate` EF migration and seeds the roles, statuses, and demo accounts. The SQLite database is created at `backend/MarshServiceRequest.Api/Database/ServiceDeskDB.db`. The EF Core context, migration, models, and repository are in the separate `MarshServiceRequest.DAL` class library; business logic and Azure AI integration are in `MarshServiceRequest.BLL`.

### Start React

Open a second terminal in `frontend`:

```powershell
npm install
Copy-Item .env.example .env
npm run dev
```

Open `http://localhost:5173`.

The `.env` file contains:

```env
VITE_API_BASE_URL=https://localhost:5193/api/ITSRPAPI
```

If the browser rejects the local HTTPS certificate, run `dotnet dev-certs https --trust`, restart the API, and reload the frontend.

## 4. Demo accounts

These accounts are seeded into the `Users` table only when they do not already exist. There is no public registration route.

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `Admin@12345` |
| User | `rahul` | `Rahul@12345` |

Change these demo credentials before using the application outside a local assessment environment. Passwords are hashed using PBKDF2 before they are stored. The assessment's `User.Password` field is represented as a non-persisted, validated input property; the database stores `PasswordHash` instead of plaintext.

## 5. Azure AI Foundry setup

The AI summary is a real Azure AI Foundry Persistent Agent integration, not a hard-coded mock response.

1. In Azure Portal, create resource group **`az-ITSRP-rg`** in **East US**.
2. Create the Microsoft Foundry resource **`az-ITSRPFoundry`** in that resource group and create/open its project.
3. Deploy **`gpt-4o`** in the project. Note the exact model deployment name.
4. Give the local developer identity the **Foundry User** role at the project scope.
5. Sign in from the development machine:

```powershell
az login
```

6. Set the project endpoint and model deployment name. The endpoint is available on the Foundry project's overview page:

```powershell
$env:AzureAI__ProjectEndpoint = "https://YOUR-RESOURCE.services.ai.azure.com/api/projects/YOUR-PROJECT"
$env:AzureAI__ModelDeploymentName = "gpt-4o"
```

7. Start the API again. The first administrator call to **Generate AI Agent Summary** creates the persistent agent using the configured model. The service creates a conversation thread, sends the user's request records, waits for the agent run, and returns the agent's text.

The agent is instructed to summarize the user's requests in this structure:

1. Total Requests
2. Open Requests
3. Closed Requests
4. Common Issues
5. Overall Summary
6. Recommended Next Actions

Without Azure configuration and an authenticated Azure identity, the feature returns **Unable to generate summary** with a configuration/authentication detail. Other portal features remain usable.

## 6. Assessment requirements mapped to the implementation

| Assessment requirement | Implemented in |
|---|---|
| Multi-layer architecture (Data Access, Service, Presentation) | `MarshServiceRequest.DAL`, `MarshServiceRequest.BLL`, `MarshServiceRequest.Api` and React `frontend/src/` |
| Data annotations | Model and DTO classes in `MarshServiceRequest.DAL/Models/` and API `DTOs/` |
| EF Core SQLite | `MarshServiceRequest.DAL/Data/HelpDeskDbContext.cs`, DAL project package references |
| Roles table | `Models/Role.cs` |
| Users table | `Models/User.cs` |
| Status table | `Models/Status.cs` |
| ServiceRequests table | `Models/ServiceRequest.cs` |
| SQLite database file in Database folder | `Program.cs` and `Database/` |
| Repository interface and requested method signatures | `MarshServiceRequest.DAL/Repositories/IRepository.cs` |
| Repository implementation | `MarshServiceRequest.DAL/Repositories/Repository.cs` |
| Web API controller and specified endpoints | `MarshServiceRequest.Api/Controllers/ITSRPAPIController.cs` |
| Authentication and authorization | JWT bearer, role policies, ownership checks |
| React UI using components and hooks | `frontend/src/pages`, `components`, `context` |
| User login and request dashboard | `LoginPage.jsx`, `UserDashboard.jsx` |
| Raise new request | `NewRequestPage.jsx` |
| Update open request | `EditRequestPage.jsx` |
| Delete request | `DeleteRequestPage.jsx` |
| Re-open request with mandatory justification | `ReopenRequestPage.jsx` |
| Admin request view/search/close | `AdminDashboard.jsx` and `RequestTable.jsx` |
| Azure AI Agent user-wise summary | `MarshServiceRequest.BLL/Services/AzureFoundryAgentSummaryService.cs` and admin summary panel |
| CORS for React frontend | `Program.cs` (`ReactApp` policy) |
| Structured exception handling | API error responses and structured logging in AI service |

## 7. API endpoints

Base URL: `https://localhost:5193/api/ITSRPAPI`

| Method | Route | Access | Purpose |
|---|---|---|---|
| POST | `/Authenticate` | Anonymous | React login; returns JWT + user profile |
| GET | `/Authenticate?userName=&password=` | Anonymous | GET endpoint listed in the assessment (POST is used by React for safer credential handling) |
| GET | `/GetAllRequest` | Admin | Get all service requests; 404 if empty |
| GET | `/GetRequestByuserName?userName=` | Authenticated | Get requests by username; regular users can only view their own |
| POST | `/reopen` | Authenticated | Re-open a request with required justification |
| PUT | `/UpdateRequest` | Authenticated | Update description/details of an open request (owner or admin) |
| POST | `/CreateNewServiceRequest` | Authenticated | Create request for signed-in user |
| GET | `/GetRequestById?reqId=` | Authenticated | Get one request (owner or admin) |
| GET | `/GetUser?userName=` | Admin | Get user details |
| GET | `/CloseRequest?id=` | Admin | Mark request closed |
| GET | `/Delete?id=` | Authenticated | Delete own request or admin delete |
| GET | `/GetSummary?userName=` | Admin | Generate Azure AI Agent summary |

The assessment specifies `GET` for the close/delete operations. Those routes are retained for compatibility with that specification. For a production system, state-changing operations should be changed to `PATCH`/`DELETE` HTTP verbs and include CSRF considerations if cookie authentication is adopted.

## 8. Repository contract from the assessment

`IRepository` retains these requested signatures:

```csharp
bool Authenticate(User user);
List<ServiceRequest> ViewRequests();
List<ServiceRequest> ViewRequests(string userName);
int RaiseRequest(ServiceRequest newRequest);
ServiceRequest? GetRequestById(int requestId);
bool ReOpenRequest(ServiceRequest request);
List<ServiceRequest> GetRequestBySP(string userName);
bool CloseRequest(int requestId);
bool DeleteRequest(int requestId);
User? GetUser(string userName);
Task<SummaryResponse> GetSummaryRequestByUserAsync(string userName);
```

## 9. Azure DevOps and Agile

An Azure Pipelines build is provided in `azure-pipelines.yml`. It restores and builds the DAL/BLL/API solution, installs Node.js dependencies, builds the React UI, and publishes the frontend build. The project backlog, sprint breakdown, acceptance criteria, and Definition of Done are in `docs/AGILE-AND-AZURE-DEVOPS.md`.

## 10. Notes

- Only the login screen is available anonymously. No sign-up endpoint or public registration screen is exposed.
- User and Admin are separate roles. Admin endpoints require the Admin role, and regular users are restricted to their own records.
- The model lengths and required fields follow the assessment: `RoleName` 35, username 20, password input 8–20, status description 50, request description 50, details 100, raised-by 20, and justification 50.
- The code includes a design-time context factory to support EF tooling.
- No Marsh/Accenture branding assets are copied from the assessment image; the page header is recreated in CSS.


## 11. Verification status

- All project JSON and `.csproj` XML files were parsed successfully.
- All React JavaScript/JSX source files were syntax-transpiled, and local relative imports were checked.
- A full .NET build could not be run in the authoring environment because the .NET SDK is not installed there.
- A full Vite production build could not be run because npm package installation timed out in the authoring environment. Run the restore/install/build commands above on a machine with the .NET SDK and npm registry access before submission.
