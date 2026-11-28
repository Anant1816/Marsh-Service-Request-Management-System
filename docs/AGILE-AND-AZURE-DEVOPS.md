# Azure DevOps and Agile delivery notes

This project can be managed in an Azure DevOps **Agile** process using the following backlog. Use a two-week sprint and track the work as user stories with acceptance criteria.

## Product backlog

| ID | User story | Acceptance criteria |
|---|---|---|
| US-01 | As an employee or admin, I can log in with an existing account. | Invalid credentials are rejected; login returns the correct role; anonymous access is limited to login. |
| US-02 | As an employee, I can view my service requests. | Only the signed-in employee's rows are returned; table shows ID, description, requested by, creation date, status. |
| US-03 | As an employee, I can raise a service request. | Description (max 50) and details (max 100) are required; new request is stored with New status and generated ID. |
| US-04 | As an employee, I can update an open request. | Description and details can be edited only while the request is open; the owner or an admin is authorized. |
| US-05 | As an employee, I can delete my own request. | Request details are shown read-only; deletion removes the selected request; other users' requests are protected. |
| US-06 | As an employee, I can re-open a closed request. | Existing fields are read-only; justification is mandatory and max 50; status changes to New. |
| US-07 | As an admin, I can view and search all service requests. | Admin sees all requests; requester search filters rows; empty search results show a clear empty state. |
| US-08 | As an admin, I can close a request. | Status changes to Closed and the admin table refreshes. |
| US-09 | As an admin, I can generate an AI summary for one employee. | API sends that employee's request data to Azure AI Foundry Agent and displays the six required summary sections. |

## Suggested sprint sequence

- **Sprint 1 – Foundation:** solution structure (DAL/BLL/API), EF Core SQLite schema/migration, seed roles/users/statuses, JWT login, CORS.
- **Sprint 2 – Employee journey:** React login, employee dashboard, create/update/delete request, re-open request with validation.
- **Sprint 3 – Admin and AI:** admin dashboard, search, close request, Azure AI Foundry Agent summary, operational error handling.
- **Sprint 4 – Hardening:** ownership/role checks, validation review, responsive UI, end-to-end test pass, documentation and demo rehearsal.

## Definition of Done

- Acceptance criteria pass for each user story.
- Data annotations and API validation reject invalid input.
- Regular users cannot read or mutate another user's requests.
- Admin-only routes reject employee tokens; protected routes reject anonymous requests.
- SQLite migration can be applied from a clean database.
- React production build and .NET Release build complete successfully.
- AI summary uses stored request data and never fabricates request counts or events.
- Work item, code change, and test evidence are linked in the Azure DevOps board / pull request.

## CI pipeline

`azure-pipelines.yml` restores and builds the three-project .NET solution, installs React dependencies, builds the React frontend, and publishes `frontend/dist` as a pipeline artifact.
