# Shop Tools: API + Consumer App

My Week 8 midterm for Web Programming 1.

Shop Tools is a tool crib tracker. Coming from the shop floor, the tool crib was the first thing that came to mind for "a resource worth building an API around": every tool has a name, a category, a count, a spot it's supposed to live, and notes (usually a warning somebody learned the hard way).

It's two C# apps on .NET 10:

| Folder | What it is | Runs on |
| --- | --- | --- |
| `src/ShopTools.Api` | ASP.NET Core minimal API | <http://localhost:5080> |
| `src/ShopTools.Web` | Blazor (Server) app that calls the API | <http://localhost:5090> |
| `tests/ShopTools.Tests` | xUnit tests for the API routes and the app's API client | |

## Running it locally

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). No database, no keys, no accounts.

Open two terminals in the repo folder.

**Terminal 1, the API:**

```dotnet
dotnet run --project src/ShopTools.Api
```

To make sure it's up, open <http://localhost:5080/api/tools>. The starter tools show up as JSON.

**Terminal 2, the app:**

```dotnet
dotnet run --project src/ShopTools.Web
```

Then open <http://localhost:5090>.

The app finds the API through `ShopToolsApi:BaseUrl` in `src/ShopTools.Web/appsettings.json`. If the API moves ports, that's the one spot to change.

**Tests:**

```dotnet
dotnet test
```

The API keeps tools in memory, so restarting it puts everything back to the 4 starter tools. That's on purpose: a clean slate every run.

## Routes

Every route works on the **shop tool** resource.

| Method | Route | What it does | Good answer | Bad answers |
| --- | --- | --- | --- | --- |
| GET | `/api/tools` | Get every tool | 200 + list (can be `[]`) | |
| GET | `/api/tools/{id}` | Get one tool | 200 + tool | 404 if no tool has that id |
| POST | `/api/tools` | Make a new tool | 201 + new tool + `Location` header | 400 with what's wrong |
| PUT | `/api/tools/{id}` | Replace a tool | 200 + updated tool | 400 with what's wrong, 404 if no tool has that id |
| DELETE | `/api/tools/{id}` | Delete a tool | 204, no body | 404 if no tool has that id |

Body for POST and PUT:

```json
{
  "name": "Dial Indicator",
  "category": "Measuring",
  "quantity": 3,
  "location": "Inspection bench, drawer 3",
  "notes": "Magnetic base is in the same drawer."
}
```

Rules: name, category and location are required. Quantity is 0 to 9999. Notes are optional (300 characters max).

Every route can be tried without the app using `src/ShopTools.Api/ShopTools.Api.http` (VS Code REST Client or Visual Studio).

## Where the app uses each route

- **GET** loads the table when the page opens and when **Refresh** is clicked. **Edit** also does a GET for that one tool so the form never edits old data.
- **POST** is the **Add tool** button.
- **PUT** is **Save changes** after hitting Edit on a row.
- **DELETE** is the **Delete** button on each row.

After every POST, PUT and DELETE the app does a fresh GET, so the table always shows what the API really has, not a copy the app made up. The **API requests** panel lists each call with its method, route and status code (like `POST /api/tools 201 Created`).

## Loading, data, empty and failures

- **Loading:** while the GET is out, the table spot shows a spinner and "Loading tools...". Buttons switch to "Saving..." or "Deleting..." and lock while their request runs, so nothing gets double clicked.
- **Data:** tools show in a table. The row that was just added or changed gets a green highlight, and a banner up top says what happened.
- **Empty:** if the API sends back an empty list, a separate "The tool crib is empty" box shows instead of an empty table.
- **Failures:** two kinds, both shown in plain words, never a crash.
  - The API answered with an error (400, 404, 500): the app reads the API's error message and shows it in a red banner, like "Tool not found. There's no tool with id 9. (404)".
  - The API never answered (not running, wrong port, timed out after 10 seconds): the table spot shows "Couldn't reach the Shop Tools API at <http://localhost:5080/>. Is it running?" with a **Try again** button.
- **API text stays text:** everything from the API is printed with Blazor's normal `@value` output, which escapes HTML. The Lathe Chuck Key starter tool has `<b>Never.</b>` in its notes as a test. It shows up as those exact characters, not bold, because the app never trusts API text as HTML.

The form checks the basics first (required fields, quantity range) and the API checks again on its own, so bad data can't sneak in either way.

## How it's built

- **Repository pattern:** the routes only talk to `IShopToolRepository`. Right now that's `InMemoryShopToolRepository`. Moving to SQL Server or Postgres later is one new class and one line in `Program.cs`.
- **One API client:** `ShopToolApiClient` is the only spot in the app that calls the API. It wraps every answer (or no answer) in an `ApiResult`, so the page just checks `IsSuccess` and shows data or a message.
- **One form for two jobs:** `ToolForm` handles both adding and editing.

Changes are tracked in the [changelog](docs/CHANGELOG.md).

## Secrets

There aren't any. No passwords, tokens, connection strings or personal data anywhere in this repo. The starter tools are made up.
