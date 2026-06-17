# C# MES Workstation Assignment

This repository is a complete ASP.NET Core Razor Pages implementation of the MES workstation assignment. It uses C#, a small REST API, and a local SQLite database seeded with sample package data for `MES 10` and `MES 11`.

## What The App Does

- Shows the current workstation at the top of the screen.
- Lets the user switch between `MES 10` and `MES 11`.
- Loads package cards from a backend REST API.
- Keeps each package card at a constant width and height.
- Wraps cards responsively so a wide screen can show 4 cards per row, then 3, 2, or 1 as the window becomes smaller.
- Makes the package content area scroll when there are too many cards for the available height.
- Focuses the ICN label textbox when `Scan Label` is clicked.
- Shows a popup with the scanned textbox value when Enter is pressed and the textbox is not empty.
- Shows `New Package Creating` when `Create Package` is clicked.
- Shows `Scanning Package Layer` when `Scan Layer` is clicked.

## How To Run

Install the .NET 8 SDK first if it is not already installed.

```powershell
cd C:\Users\JianSen\Documents\Workstation_MES_10\WorkstationMesAssignment
dotnet restore
dotnet run --project .\src\WorkstationMesAssignment.Web
```

Then open the local URL shown in the terminal, usually:

```text
https://localhost:7098
```

The app creates `workstation-mes.db` automatically the first time it starts.

## Project Directory

```text
WorkstationMesAssignment/
  WorkstationMesAssignment.sln
  README.md
  src/
    WorkstationMesAssignment.Web/
      Program.cs
      appsettings.json
      Data/
        AppDbContext.cs
        DbSeeder.cs
      Models/
        Package.cs
        Workstation.cs
        PackageCardDto.cs
      Services/
        IPackageService.cs
        PackageService.cs
      Pages/
        Error.cshtml
        Error.cshtml.cs
        Index.cshtml
        Index.cshtml.cs
        Shared/
          _Layout.cshtml
      Properties/
        launchSettings.json
      Controllers/
        PackagesController.cs
      wwwroot/
        css/site.css
        js/site.js
```

## What Each Part Does

`Program.cs` starts the web app. It registers Razor Pages, API controllers, the SQLite database, and the package service. It also calls the database seeder on startup.

`appsettings.json` stores the SQLite connection string.

`Data/AppDbContext.cs` defines the database tables through Entity Framework Core. There are two main tables: `Workstations` and `Packages`.

`Data/DbSeeder.cs` creates the database and inserts starter data for `MES 10` and `MES 11` if the database is empty.

`Models/Workstation.cs` represents a workstation such as `MES 10`.

`Models/Package.cs` represents one package card record in the database.

`Models/PackageCardDto.cs` is the shape returned to the browser by the API. It keeps the API response small and avoids exposing database navigation properties.

`Services/PackageService.cs` contains the query logic for workstation names and package cards. This keeps the page and controller clean.

`Controllers/PackagesController.cs` exposes the REST API:

```text
GET /api/packages?workstation=MES%2010
```

`Pages/Index.cshtml` is the main screen. It renders the workstation selector, buttons, textbox, package area, and popup dialog.

`Pages/Index.cshtml.cs` loads the initial workstation list and package cards when the page first opens.

`Pages/Error.cshtml` is a simple fallback error page for non-development runs.

`Properties/launchSettings.json` gives the demo app predictable local URLs.

`wwwroot/css/site.css` controls the mock-screen layout, fixed package card dimensions, responsive wrapping, scrollable package panel, and visual styling.

`wwwroot/js/site.js` handles browser behavior: workstation switching, API calls, Enter key detection, popups, and textbox focus.

## How Everything Works

When the app starts, `Program.cs` creates a service scope and calls `DbSeeder.SeedAsync`. The seeder creates the SQLite database and inserts package records if the database is empty.

When the user opens the page, `Index.cshtml.cs` asks `PackageService` for the workstation names and the default `MES 10` package data. Razor renders those cards into the first page load.

When the user changes workstation, `site.js` calls the REST API:

```text
/api/packages?workstation=MES%2011
```

`PackagesController` receives that request, asks `PackageService` for the selected workstation's packages, and returns JSON. The browser then rebuilds the package cards from that JSON without reloading the page.

The card layout uses CSS grid:

```css
grid-template-columns: repeat(auto-fill, var(--card-width));
```

That means each card keeps the same width, and the browser only changes how many cards fit per row.

The ICN textbox listens for the Enter key. If the textbox contains a value, the app shows a popup with the scanned value. If the textbox is empty, nothing happens.

## Implementation Options Considered

### Option 1: Razor Pages + REST API + SQLite

This is the implemented approach.

Pros:
- Simple single-project structure.
- Mostly C#.
- Easy to demo.
- Includes a real backend API.
- Includes a real local database.
- Fits the short assignment timeline.

Cons:
- Some browser behavior still needs JavaScript.
- Not as interactive as Blazor for large real-time dashboards.

### Option 2: Blazor Server

Pros:
- More UI behavior can be written in C#.
- Good for internal dashboard-style tools.
- Strong component model.

Cons:
- More framework-specific moving parts.
- Requires SignalR connection behavior.
- Slightly heavier for a small 2-hour assessment.

### Option 3: ASP.NET Core MVC

Pros:
- Familiar enterprise pattern.
- Clear controller/view separation.
- Good for larger multi-page systems.

Cons:
- More ceremony than Razor Pages for a single screen.
- The assignment only needs one main page.

### Option 4: ASP.NET Core Web API + Separate SPA

Pros:
- Clean frontend/backend separation.
- Similar to many production full-stack architectures.
- Frontend could be React, Angular, or Vue.

Cons:
- Two projects to configure and demo.
- More dependency setup.
- Too heavy for the short timeline.

### Option 5: In-Memory Database

Pros:
- Fastest to set up.
- No database file needed.

Cons:
- Data disappears after restart.
- Does not demonstrate prepared database usage as strongly as SQLite.

## Work Planning

| No | Activity | Start Date | End Date | Effort used |
|---|---|---|---|---|
| 1 | Requirement Analysis | 2026-06-16 | 2026-06-16 | 0.25 hours |
| 2 | Design | 2026-06-16 | 2026-06-16 | 0.25 hours |
| 3 | Construction | 2026-06-16 | 2026-06-16 | 1.00 hour |
| 4 | Testing | 2026-06-16 | 2026-06-16 | 0.35 hours |
| 5 | Documentation / Demo Preparation | 2026-06-16 | 2026-06-16 | 0.15 hours |

## Risks And Issues

| No | Description | How to resolve |
|---|---|---|
| 1 | No actual barcode scanner hardware available. | Use keyboard input and Enter key as the scanner replacement, as allowed by the assignment. |
| 2 | No prepared database was provided. | Use SQLite with seeded sample workstation/package data. |
| 3 | Mock screen has limited design detail beyond the screenshot. | Match layout, spacing, card behavior, and key visual hierarchy as closely as possible. |
| 4 | Responsive card layout must keep card size constant. | Use CSS grid with fixed card width and wrapping columns. |
| 5 | Time limit is short. | Prioritize required functionality, clean demo flow, and readable code over unnecessary extras. |

## Manual Test Checklist

- App starts and shows `MES 10` by default.
- `MES 10` and `MES 11` show different package data from SQLite.
- Browser width supports 4, 3, 2, and 1 card rows while card dimensions remain constant.
- Package area scrolls when content exceeds available height.
- Empty ICN textbox plus Enter shows no popup.
- Non-empty ICN textbox plus Enter shows the scanned value.
- `Scan Label` focuses the textbox.
- `Create Package` shows `New Package Creating`.
- `Scan Layer` shows `Scanning Package Layer`.

## Demo Script

1. Start the app and show that the page opens on `MES 10`.
2. Point out the fixed package cards and the scrollable package area.
3. Resize the browser to show the responsive wrapping behavior.
4. Click the workstation selector and switch to `MES 11`.
5. Explain that the package cards are loaded from `/api/packages`.
6. Click `Scan Label` and show that the ICN textbox receives focus.
7. Type an ICN value and press Enter to show the popup.
8. Clear the textbox and press Enter to show that no popup appears.
9. Click `Create Package` and `Scan Layer` to show the required messages.
