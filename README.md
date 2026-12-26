# User Management API

A simple ASP.NET Core Web API for managing users (CRUD), built with help from Microsoft Copilot as part of the Back-End Development with .NET course.

## Features
- CRUD endpoints: GET, POST, PUT, DELETE for users
- Input validation (`UserRequestValidator`)
- Middleware: error handling, request logging, and token authentication

## How to Run
```
dotnet run
```
## Activities and Copilot's Role

### Activity 1: Writing and Enhancing API Code
- Used Copilot to scaffold the project and generate CRUD endpoints.
- Copilot suggested the Minimal API structure and the `FirstOrDefault` lookups.
- I changed the lambda variable names and the namespace to match the project.

### Activity 2: Debugging API Code
- Used Copilot to find a bug (`index out of range`) and an integer division issue.
- Copilot identified a race condition in the in-memory list and suggested `ConcurrentDictionary`.
- I reviewed each change before applying it. See `DEBUG_SUMMARY.md` for details.

### Activity 3: Implementing and Managing Middleware
- Used Copilot to write logging, error handling, and token authentication middleware.
- Copilot helped order the middleware in `Program.cs`.
- I removed debug output and the test endpoint before submitting.

See `Copilot-Documentation.md` for the full list of prompts and changes.