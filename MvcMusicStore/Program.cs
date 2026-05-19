using Microsoft.AspNetCore.Mvc;
using MvcMusicStore.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Service registrations
// Replaces: RegisterGlobalFilters(GlobalFilters.Filters) from Global.asax.cs
//           services.AddControllersWithViews() from Startup.cs
// ---------------------------------------------------------------------------
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ---------------------------------------------------------------------------
// EF database initializer
// Migrated from: Database.SetInitializer(new MvcMusicStore.Models.SampleData())
//                called inside Application_Start() in Global.asax.cs
// In ASP.NET Core there is no System.Data.Entity.Database.SetInitializer;
// the equivalent startup hook is executed here via the service provider.
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetService<MusicStoreEntities>();
    if (db != null)
    {
        System.Data.Entity.Database.SetInitializer(new SampleData());
        db.Database.Initialize(force: false);
    }
}

// ---------------------------------------------------------------------------
// Middleware pipeline
// Replaces the Configure(IApplicationBuilder app, ...) method in Startup.cs
// ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // Replaces: HandleErrorAttribute global filter behaviour for non-dev environments
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();

// Migrated from: app.UseStaticFiles() in Startup.cs
app.UseStaticFiles();

// Migrated from: app.UseRouting() in Startup.cs
app.UseRouting();

// Migrated from: Forms authentication (web.config) — ASP.NET Core uses cookie auth
app.UseAuthentication();

// Migrated from: app.UseAuthorization() in Startup.cs
app.UseAuthorization();

// ---------------------------------------------------------------------------
// Route registration
// Migrated from: RegisterRoutes(RouteTable.Routes) in Global.asax.cs
//   - routes.IgnoreRoute("{resource}.axd/{*pathInfo}") is not needed in
//     ASP.NET Core and is intentionally omitted.
//   - routes.MapRoute("Default", "{controller}/{action}/{id}",
//       new { controller = "Home", action = "Index", id = UrlParameter.Optional })
//     becomes app.MapControllerRoute() below.
// ---------------------------------------------------------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action}/{id?}",
    defaults: new { controller = "Home", action = "Index" });

app.Run();
