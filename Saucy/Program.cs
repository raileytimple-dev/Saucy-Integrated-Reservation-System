using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using SaucyMVC.Data;
using SaucyMVC.Services;

// Dates are stored exactly as the restaurant's local time, without time zone conversion.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);
// Console and debug logging work without requiring access to the Windows Event Log.
// This prevents an ordinary application warning from terminating a request.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

DatabaseConnection database;
using (var startupLogging = LoggerFactory.Create(logging => logging.AddConsole()))
    database = await DatabaseConnection.ResolveAsync(builder.Configuration, startupLogging.CreateLogger("Database"));

builder.Services.AddSingleton(database);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<SaucyDbContext>(o => {
    if (database.IsDemo) o.UseSqlite(database.ConnectionString);
    else o.UseNpgsql(database.ConnectionString, postgres => postgres.EnableRetryOnFailure(3));
});
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => {
    o.IdleTimeout = TimeSpan.FromHours(4);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderWorkflowService>();
builder.Services.Configure<ReservationAutomationOptions>(
    builder.Configuration.GetSection(ReservationAutomationOptions.SectionName));
builder.Services.AddScoped<ReservationAutomationService>();
builder.Services.AddHostedService<ReservationAutomationWorker>();

// Render terminates HTTPS and forwards plain HTTP, so read the original scheme from its headers.
builder.Services.Configure<ForwardedHeadersOptions>(o => {
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();
app.UseForwardedHeaders();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); app.UseHttpsRedirection(); }
app.UseStaticFiles(new StaticFileOptions {
    OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "public,max-age=86400"
});
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapGet("/healthz", () => Results.Json(new {
    status = "ok",
    database = database.IsDemo ? "demo" : database.Problem == null ? "postgresql" : "unavailable",
    problem = database.Problem
}));
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope()) {
    try {
        var db = scope.ServiceProvider.GetRequiredService<SaucyDbContext>();
        await DatabaseSchema.EnsureCreatedAsync(db);
        await DatabaseSeeder.SeedAsync(db, app.Configuration);
    } catch (Exception ex) {
        var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
        log.LogError(ex, "Database initialization failed. Check ConnectionStrings__DefaultConnection.");
    }
}
app.Run();
