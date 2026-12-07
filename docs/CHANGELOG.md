# Changelog

## 1.0.1 (2026-12-07)

### Changed
- New shop floor look: steel gray panels, safety yellow main buttons, hazard stripe under the header, plain readable font (no more web fonts to download)

### Fixed
- "Shop Tools" title was getting its tops chopped off, fixed by the new header
- Took the (GET) / (POST) / (PUT) labels off the buttons and form, and the method talk out of the banners. The API requests panel still shows every call.
- Cleaned up the page wording and the README

## 1.0.0 (2026-12-07)

First version.

### Added
- **Shop Tools API** (ASP.NET Core minimal API, port 5080)
  - `GET /api/tools`, `GET /api/tools/{id}`, `POST /api/tools`, `PUT /api/tools/{id}`, `DELETE /api/tools/{id}`
  - Input checks with field-by-field 400 errors, and the same 404 shape on every route
  - `IShopToolRepository` with an in-memory version that starts with 4 shop tools
  - `ShopTools.Api.http` file to try every route by hand
- **Shop Tools app** (Blazor Server, port 5090)
  - Tool table loaded live from the API, with Refresh
  - One form for adding and editing; Edit pulls the tool fresh with a GET first
  - Delete button on every row
  - Loading spinner, empty state, error banners, and a "can't reach the API" box with Try again
  - API requests panel showing method, route and status for each call
- **Tests** (xUnit): 8 route tests that run the real API in memory, plus 6 tests for the app's API client (good data, empty list, 404, 400, 204, API down)
- README with run steps, the route list and how each state is handled
