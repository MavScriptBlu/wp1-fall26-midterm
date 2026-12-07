# Changelog

## 1.0.0 (2026-12-07)

First version, built for the Week 8 midterm.

### Added
- **Shop Tools API** (ASP.NET Core minimal API, port 5080)
  - `GET /api/tools`, `GET /api/tools/{id}`, `POST /api/tools`, `PUT /api/tools/{id}`, `DELETE /api/tools/{id}`
  - Input checks with field-by-field 400 errors, and the same 404 shape on every route
  - `IShopToolRepository` with an in-memory version that starts with 4 shop tools
  - `ShopTools.Api.http` file to try every route by hand
- **Shop Tools app** (Blazor Server, port 5090)
  - Tool table loaded live from the API, with Refresh
  - One form for Add (POST) and Edit (PUT); Edit pulls the tool fresh with a GET first
  - Delete button on every row
  - Loading spinner, empty state, error banners, and a friendly "can't reach the API" box with Try again
  - API requests panel showing method, route and status for each call
  - BluOS dark pastel look
- **Tests** (xUnit): 8 route tests that run the real API in memory, plus 6 tests for the app's API client (good data, empty list, 404, 400, 204, API down)
- README with run steps, the route list and how each state is handled
- Demo video script in `docs/demo-video-script.md`
