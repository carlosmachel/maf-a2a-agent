using A2A;
using A2A.AspNetCore;
using A2AServer;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

// Add health endpoint
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTimeOffset.UtcNow }));

// Create and register the specified agent
var taskManager = new TaskManager();

var echoAgent = new EchoAgent();
echoAgent.Attach(taskManager);
app.MapA2A(taskManager, "/echo");
app.MapWellKnownAgentCard(taskManager, "/echo");
app.MapHttpA2A(taskManager, "/echo");

app.Run();