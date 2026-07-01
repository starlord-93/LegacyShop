using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

// ----------------------------------------------------------------------------
// Program.cs — LegacyShop (.NET 8 Minimal Hosting Model)
//
// Migration notes
// ---------------
// • Global.asax / Global.asax.cs  → renamed to *.bak (excluded from build)
// • App_Start/RouteConfig.cs      → renamed to *.bak; default route is now
//                                   registered inline via app.MapControllerRoute()
// • App_Start/FilterConfig.cs     → renamed to *.bak; HandleErrorAttribute is
//                                   replaced by app.UseExceptionHandler() +
//                                   app.UseStatusCodePages(); the MVC error
//                                   filter is wired via AddControllersWithViews()
// • App_Start/BundleConfig.cs     → renamed to *.bak; System.Web.Optimization
//                                   bundling is NOT available in .NET 8. Static
//                                   assets (CSS / JS) are served directly via
//                                   app.UseStaticFiles() from the wwwroot folder.
// • Web.config                    → superseded by appsettings.json
// • Views/Web.config              → renamed to *.bak (legacy Razor host config)
// • Properties/AssemblyInfo.cs    → renamed to *.bak; SDK-style projects
//                                   auto-generate assembly attributes.
// • Startup.cs                    → renamed to *.bak; all configuration is now
//                                   consolidated here in Program.cs.
// ----------------------------------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Service registrations
// ---------------------------------------------------------------------------

// AddControllersWithViews() registers the full MVC pipeline (controllers,
// views, Razor, model binding, validation, etc.).
//
// Replaces:
//   • AreaRegistration.RegisterAllAreas()   — areas are auto-discovered in .NET 8
//   • FilterConfig.RegisterGlobalFilters()  — HandleErrorAttribute is covered by
//                                              UseExceptionHandler() middleware below.
//     The options lambda is kept so additional global IActionFilter / IExceptionFilter
//     implementations can be added here without structural changes:
//       options.Filters.Add(new MyExceptionFilter());
builder.Services.AddControllersWithViews(options =>
{
    // Placeholder for global MVC filters migrated from FilterConfig.cs.
    // FilterConfig originally registered: filters.Add(new HandleErrorAttribute())
    // In ASP.NET Core, unhandled exceptions are handled by UseExceptionHandler()
    // configured in the middleware pipeline below. No direct equivalent of
    // HandleErrorAttribute exists in Microsoft.AspNetCore.Mvc; the middleware
    // approach is the idiomatic .NET 8 replacement.
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// Middleware pipeline
// Order follows the recommended ASP.NET Core pipeline sequence.
// ---------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    // Detailed exception page during development.
    app.UseDeveloperExceptionPage();
}
else
{
    // Replaces: global HandleErrorAttribute from FilterConfig.RegisterGlobalFilters.
    // Unhandled exceptions are caught and routed to Home/Error.
    app.UseExceptionHandler("/Home/Error");

    // Adds the HTTP Strict-Transport-Security (HSTS) header in production.
    app.UseHsts();
}

// Redirect HTTP requests to HTTPS (mirrors IIS/system.webServer enforcement).
app.UseHttpsRedirection();

// ---------------------------------------------------------------------------
// Static files
// Replaces: BundleConfig.RegisterBundles(BundleTable.Bundles)
//
// System.Web.Optimization (ScriptBundle / StyleBundle) is NOT available in
// .NET 8. All static assets (CSS, JavaScript, images) must be placed under
// the wwwroot/ directory and are served directly by UseStaticFiles().
//
// Update Razor views to reference individual files, e.g.:
//   <link rel="stylesheet" href="~/Content/bootstrap.css" />
//   <link rel="stylesheet" href="~/Content/site.css" />
//   <script src="~/Scripts/jquery.js"></script>
// ---------------------------------------------------------------------------
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ---------------------------------------------------------------------------
// Route registration
// Replaces: RouteConfig.RegisterRoutes(RouteTable.Routes)
//
// Legacy route (RouteConfig.cs):
//   url:      "{controller}/{action}/{id}"
//   defaults: controller="Home", action="Index", id=UrlParameter.Optional
//
// Modern equivalent (pattern uses '?' for optional segments):
//   "{controller=Home}/{action=Index}/{id?}"
//
// The IgnoreRoute("{resource}.axd/{*pathInfo}") is not needed in ASP.NET Core;
// .axd HTTP handler endpoints do not exist in the .NET 8 pipeline.
// ---------------------------------------------------------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
