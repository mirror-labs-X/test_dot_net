var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    var sessionManager = new QuantumSessionManager();
    sessionManager.CreateSession("user1");

    // Simulate multiple threads trying to update the session at once
    var thread1 = new Thread(() => sessionManager.UpdateSession("user1"));
    var thread2 = new Thread(() => sessionManager.UpdateSession("user1"));

    thread1.Start();
    thread2.Start();

    thread1.Join();
    thread2.Join();
});

app.Run();

