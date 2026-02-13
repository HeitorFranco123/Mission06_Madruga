# Mission06 Practice Project (Joel Hilton Film Collection)

This is a practice ASP.NET Core MVC app (net8.0) using EF Core + SQLite.

## Features (matches the rubric goals)
- Runs without errors (after restoring packages)
- Shared navigation menu
- Home page with heading + image
- "Get to Know Joel" page with required links + clickable image
- Form page to enter films
- SQLite database via EF Core
- Seeds 3 movies on startup
- Clean, simple code structure

## How to run
1. Install the .NET SDK (8.x)
2. From the project folder, run:
   - `dotnet restore`
   - `dotnet run`
3. Open the local URL shown in the terminal.

The SQLite file `MovieCollection.sqlite` will be created in the project root on first run.

## Notes
- Images in `/wwwroot/img/` are placeholders so the project works out of the box.
  Replace them with the images you want.

## Making it personal later
The easiest path is to keep the same structure and:
- Rename `Movie` to your own entity (e.g., `Card`, `InventoryItem`, etc.)
- Replace fields in `Models/Movie.cs` and update the form in `Views/Movies/Create.cshtml`
- Adjust seeding in `Data/DbInitializer.cs`
