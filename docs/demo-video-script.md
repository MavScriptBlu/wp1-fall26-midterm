# Demo video script (about 3 minutes)

Goal: show the app and the API doing GET, POST, PUT and DELETE, with the results on screen each time.

## Before you hit record

1. Start the API: `dotnet run --project src/ShopTools.Api`
2. Start the app: `dotnet run --project src/ShopTools.Web`
3. Put the app (http://localhost:5090) and a second tab with http://localhost:5080/api/tools side by side, or be ready to switch tabs.
4. If you already clicked around, restart the API so you're back to the 4 starter tools.
5. Close anything with personal stuff on it (email, other tabs, notifications).

## 1. Intro (15 sec)

> "This is my Week 8 midterm. It's a Shop Tools API in ASP.NET Core and a Blazor app that uses it. Everything runs locally. The API is on port 5080 and the app is on 5090."

Show both terminals running for a second.

## 2. GET (30 sec)

1. Reload the app. Point out the **Loading tools from the API...** spinner, then the table.
2. Point at the **API requests** panel: `GET /api/tools 200 OK`.
3. Switch to the API tab (http://localhost:5080/api/tools) and show it's the same 4 tools as raw JSON.

> "The table isn't hard coded, it's the live answer from GET /api/tools."

4. Point at the Lathe Chuck Key notes: `<b>Never.</b>` shows as plain characters.

> "API text is shown as text, not HTML, so those tags don't turn bold."

## 3. POST (30 sec)

1. Fill in the form: Name `Dial Indicator`, Category `Measuring`, Quantity `3`, Location `Inspection bench, drawer 3`.
2. Click **Add tool (POST)**.
3. Point at the green banner ("Added ... POST came back 201"), the new glowing row with id 5, and the log: `POST /api/tools 201 Created` then `GET /api/tools 200 OK`.
4. Refresh the API tab to show the new tool in the JSON.

## 4. PUT (30 sec)

1. Click **Edit** on the Dial Indicator row. Point at the log: `GET /api/tools/5 200 OK`.
2. Change Quantity to `7` and add a note.
3. Click **Save changes (PUT)**.
4. Point at the banner ("Updated ... PUT came back 200"), the new quantity, the new Updated time, and `PUT /api/tools/5 200 OK` in the log.
5. Optional: open http://localhost:5080/api/tools/5 to show the change in the JSON.

## 5. DELETE (30 sec)

1. Click **Delete** on the Dial Indicator row.
2. Point at the banner ("Deleted ... DELETE came back 204"), the row being gone, and `DELETE /api/tools/5 204 No Content` in the log.
3. Optional: open http://localhost:5080/api/tools/5 to show the 404.

## 6. Empty state and errors (30 sec)

1. Delete the rest of the tools. Show the yellow **The tool crib is empty** box.
2. Stop the API (Ctrl+C in its terminal), then click **Refresh (GET)** in the app.
3. Show the pink "Couldn't reach the Shop Tools API" message and the `No response` line in the log.
4. Start the API again and click **Try again**. The 4 starter tools come back.

## 7. Wrap up (10 sec)

> "So that's GET, POST, PUT and DELETE all working through the app, with loading, empty and error states. The code and run steps are in my GitHub repo."
