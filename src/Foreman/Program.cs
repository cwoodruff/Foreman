using htmxRazor.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls(builder.Configuration["Foreman:Urls"] ?? "http://127.0.0.1:5080");

builder.Services.AddRazorPages().WithRazorPagesRoot("/Features");
builder.Services.AddhtmxRazor();

var app = builder.Build();

app.UseStaticFiles();
app.UsehtmxRazor();

app.MapGet("/health", () => Results.Ok(new { status = "ok", lastSync = (DateTimeOffset?)null }));
app.MapGet("/", () => Results.Redirect("/Inbox"));
app.MapRazorPages();

app.Run();
