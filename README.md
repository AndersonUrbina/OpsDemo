# OpsDemo

A small ASP.NET Core (.NET 8) minimal API that demonstrates basic operational features: request logging to a file and a `/health` endpoint.

## Features

- **Console logging** through the built-in provider
- **Request logging middleware** that appends the UTC time, method, path, status code, and duration to `logs/app.log` (no extra packages needed)
- **`GET /health`** returns the status, app version (a hard-coded constant), the current UTC time, and free disk space from `DriveInfo`

## Run it
 
Clone the repository and open the project folder:
 
```bash
git clone https://github.com/YOUR-USERNAME/OpsDemo.git
cd OpsDemo
```
Start the app:

```bash
dotnet run --urls http://localhost:5000
```

Then trigger a few requests:

```bash
curl http://localhost:5000/health
curl http://localhost:5000/
curl http://localhost:5000/does-not-exist
cat logs/app.log
```

## Sample `/health` response

```json
{
  "status": "Healthy",
  "appVersion": "1.0.0",
  "timestamp": "2026-12-19T04:08:14Z",
  "diskFreeBytes": 10155032576,
  "diskFreeGb": 9.46
}
```

## Sample `logs/app.log`

Format: `timestamp method path statusCode duration`

```
2026-12-19T04:08:14Z GET /health 200 23ms
2026-12-19T04:08:14Z GET /health 200 1ms
2026-12-19T04:08:14Z GET / 200 1ms
2026-12-19T04:08:14Z GET /does-not-exist 404 0ms
```

## Notes

- `AddFile(...)` is not part of the built-in logging providers, so the file logging is done by middleware that writes with `File.AppendAllText` behind a lock.
- The `logs/` folder is created at startup and is ignored by Git.
- Disk space is measured on the drive that holds the application's base directory.
