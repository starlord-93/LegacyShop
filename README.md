# LegacyShop

Scaffolded ASP.NET MVC 5 (.NET Framework 4.8) baseline project, matching Steps A1–A4 of the KT session.

## What's here

- `LegacyShop.sln` / `LegacyShop/LegacyShop.csproj` — classic (non-SDK) Web Application project targeting `net48`.
- `LegacyShop/packages.config` — references the standard MVC5 template NuGet packages (Microsoft.AspNet.Mvc, WebPages, Razor, jQuery, Bootstrap, Modernizr, Newtonsoft.Json, etc.).
- `LegacyShop/Models/Product.cs` — Step A2.
- `LegacyShop/Controllers/ProductsController.cs` — Step A3 (plus a standard `HomeController`).
- `LegacyShop/Views/Products/Index.cshtml` — Step A4 (plus standard `_Layout.cshtml`, `Home/*` views).

## Before you can build (Step A5)

This environment has no Visual Studio / MSBuild / dotnet CLI installed, so the project could not be built or run here. To do Step A5:

1. Open `LegacyShop.sln` in Visual Studio 2019+ with the ".NET desktop development" / "ASP.NET and web development" workload installed.
2. Let VS restore NuGet packages (Build menu → "Restore NuGet Packages", or it will prompt automatically). This pulls down the actual jQuery/Bootstrap/Modernizr script and CSS files referenced by `App_Start/BundleConfig.cs` — those binaries weren't fetched into this scaffold.
3. Press F5 and browse to `/Products` to see the three-row catalogue.
