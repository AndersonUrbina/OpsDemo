using System.Globalization;

const string AppVersion = "1.0.0";
const string LogDirectory = "logs";
const string LogFile = "app.log";

var builder = WebApplication.CreateBuilder(args);

//file logging is handled by the request-logging middleware below.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

Directory.CreateDirectory(LogDirectory);
var logPath = Path.Combine(LogDirectory, LogFile);
var logLock = new object();

// Middleware: log request path and status code to logs/app.log
app.Use(async (context, next) =>
{
    var started = DateTime.UtcNow;
    try
    {
        await next();
    }
    finally
    {
        var line = string.Format(
            CultureInfo.InvariantCulture,
            "{0:yyyy-MM-dd'T'HH:mm:ss'Z'} {1} {2} {3} {4:0}ms",
            started,
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            (DateTime.UtcNow - started).TotalMilliseconds);

        app.Logger.LogInformation("{Line}", line);

        lock (logLock)
        {
            File.AppendAllText(logPath, line + Environment.NewLine);
        }
    }
});

app.MapGet("/", () => "OpsDemo is running. Try /health");

app.MapGet("/health", () =>
{
    var root = Path.GetPathRoot(AppContext.BaseDirectory) ?? "/";
    var drive = new DriveInfo(root);

    return Results.Json(new
    {
        status = "Healthy",
        appVersion = AppVersion,
        timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
        diskFreeBytes = drive.AvailableFreeSpace,
        diskFreeGb = Math.Round(drive.AvailableFreeSpace / 1024.0 / 1024.0 / 1024.0, 2)
    });
});

app.Run();
