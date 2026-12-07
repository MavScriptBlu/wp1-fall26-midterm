namespace ShopTools.Web.Services;

/* ==========================================================
   REQUEST LOG
   Keeps the last few API calls (method, route, status) so
   they show up on screen. That's what makes every GET, POST,
   PUT and DELETE visible in the demo video.
   ========================================================== */

/// <summary>
/// One line in the request log.
/// </summary>
public record RequestLogEntry(DateTime TimeLocal, string Method, string Route, string Outcome, bool IsSuccess);

/// <summary>
/// A short, newest-first list of API calls for the current browser session.
/// </summary>
public class RequestLog
{
    private const int MaxEntries = 8;

    private readonly List<RequestLogEntry> entries = new List<RequestLogEntry>();

    // the page listens to this so the panel redraws the moment a call finishes
    public event Action? Changed;

    public IReadOnlyList<RequestLogEntry> Entries => entries;

    public void Add(string method, string route, string outcome, bool isSuccess)
    {
        entries.Insert(0, new RequestLogEntry(DateTime.Now, method, route, outcome, isSuccess));

        // trim the old stuff so the panel doesn't grow forever
        if (entries.Count > MaxEntries)
        {
            entries.RemoveAt(entries.Count - 1);
        }

        Changed?.Invoke();
    }
}
