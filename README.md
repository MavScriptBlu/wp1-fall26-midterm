# Shop Tools: API + Consumer App

Web Programming 1, Week 8 midterm.

A tiny tool crib. The **Shop Tools API** keeps track of shop tools (name, category, how many, where they live, notes). The **Shop Tools app** is a local web page that talks to that API so you can list, add, edit and delete tools, and see every request it makes.

Both halves are C# on .NET 10:

| Folder | What it is | Runs on |
|---|---|---|
| `src/ShopTools.Api` | ASP.NET Core minimal API | http://localhost:5080 |
| `src/ShopTools.Web` | Blazor (Server) app that calls the API | http://localhost:5090 |
| `tests/ShopTools.Tests` | xUnit tests for the API routes and the app's API client | |

## Running it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). No database, no keys, no accounts.

Open two terminals in the repo folder.

**Terminal 1, the API:**

```
dotnet run --project src/ShopTools.Api
```

Check it's alive: open http://localhost:5080/api/tools and you should see the starter tools as JSON.

**Terminal 2, the app:**

```
dotnet run --project src/ShopTools.Web
```

Then open http://localhost:5090.

The app finds the API through `ShopToolsApi:BaseUrl` in `src/ShopTools.Web/appsettings.json`. If you move the API to another port, change it there.

**Run the tests:**

```
dotnet test
```

**Heads up:** the API keeps tools in memory. Restart it and everything goes back to the 4 starter tools. That's on purpose, it makes the demo easy to redo.

## Routes

Every route works on the **shop tool** resource.

| Method | Route | What it does | Good answer | Bad answers |
|---|---|---|---|---|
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

You can poke every route without the app using `src/ShopTools.Api/ShopTools.Api.http` (VS Code REST Client or Visual Studio).

## Where the app uses each route

- **GET** loads the table when the page opens and when you hit **Refresh (GET)**. Hitting **Edit** also does a GET for that one tool so the form never edits old data.
- **POST** is the **Add tool (POST)** button on the form.
- **PUT** is **Save changes (PUT)** after you hit Edit on a row.
- **DELETE** is the **Delete** button on each row.

After every POST, PUT and DELETE the app does a fresh GET, so the table always shows what the API really has, not a copy the app made up. The **API requests** panel lists each call with its method, route and status code (like `POST /api/tools 201 Created`).

## How the app handles loading, data, empty and failures

- **Loading:** while the GET is out, the table spot shows a spinner and "Loading tools from the API...". Buttons say "Saving..." or "Deleting..." and lock while their request is running, so you can't double click.
- **Data:** tools show in a table. The row you just added or changed gets a soft green glow, and a green banner says what happened and the status code that came back.
- **Empty:** if the API sends back an empty list, you get a separate yellow "The tool crib is empty" box instead of an empty table. (Delete all 4 tools to see it.)
- **Failures:** two kinds, both shown in plain words, never a crash.
  - The API answered with an error (400, 404, 500): the app reads the API's error message and shows it in a pink banner, like "Tool not found. There's no tool with id 9. (404)".
  - The API never answered (not running, wrong port, timed out after 10 seconds): the table spot shows "Couldn't reach the Shop Tools API at http://localhost:5080/. Is it running?" with a **Try again** button.
- **API text stays text:** everything from the API is printed with Blazor's normal `@value` output, which escapes HTML. The starter tool "Lathe Chuck Key" has `<b>Never.</b>` in its notes on purpose. It shows up as those literal characters, not bold, which proves the app isn't trusting the API's text as HTML.

Form checks run in the app first (required fields, quantity range), and the API checks again on its own, so bad data can't get in either way.

## How it's built

- **Repository pattern:** the routes only talk to `IShopToolRepository`. Right now that's `InMemoryShopToolRepository`. Swapping in SQL Server or Postgres later means writing one new class and changing one line in `Program.cs`.
- **One API client:** `ShopToolApiClient` is the only spot in the app that calls the API. It wraps every answer (or no answer) in an `ApiResult`, so pages just check `IsSuccess` and show data or a message.
- **One form for two jobs:** `ToolForm` handles both Add (POST) and Edit (PUT).

More notes are in [`docs/`](docs/): the [changelog](docs/CHANGELOG.md) and the [demo video script](docs/demo-video-script.md).

## Secrets

There aren't any. No passwords, tokens, connection strings or personal data anywhere in this repo. The starter tools are made up.
