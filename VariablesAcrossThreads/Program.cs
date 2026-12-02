static class Program
{
    // One copy shared by everyone
    static string? _static;

    // One copy per THREAD
    [ThreadStatic]
    static string? _threadStatic;

    // One copy per FLOW OF WORK (travels with the ExecutionContext)
    static readonly AsyncLocal<string?> _asyncLocal = new();

    static async Task Main()
    {
        Console.WriteLine("Two 'requests' (Alice and Bob) run at the same time.");
        Console.WriteLine("Each one stores its name in 4 places, awaits, then reads them back.\n");

        var alice = HandleRequest("Alice", startAfterMs: 50, workMs: 300);
        var bob = HandleRequest("Bob", startAfterMs: 100, workMs: 100);

        await Task.WhenAll(alice, bob);
    }

    static async Task HandleRequest(string user, int startAfterMs, int workMs)
    {
        await Task.Delay(startAfterMs);

        // A normal local variable: belongs to THIS method call only
        string local = user;

        //Console.WriteLine($"_static: {_static}"); // set alice startAfterMs to 150ms

        _static = user;
        _threadStatic = user;
        _asyncLocal.Value = user;

        Print(user, "before await", local);

        await Task.Delay(workMs); // may continue on a different thread

        Print(user, "after await ", local);
    }

    static void Print(string user, string when, string local)
    {
        Console.WriteLine(
            $"{user,-5} {when} | thread {Environment.CurrentManagedThreadId,2} | " +
            $"local: {local,-5} | static: {_static,-5} | " +
            $"[ThreadStatic]: {_threadStatic ?? "(null)",-6} | AsyncLocal: {_asyncLocal.Value}");
    }
}