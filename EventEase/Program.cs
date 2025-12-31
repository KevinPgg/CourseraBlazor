using EventEase.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register file-backed services
builder.Services.AddSingleton<EventEase.Services.UserService>(sp => new EventEase.Services.UserService(builder.Environment.ContentRootPath));
builder.Services.AddSingleton<EventEase.Services.RegistrationService>(sp => new EventEase.Services.RegistrationService(builder.Environment.ContentRootPath));
builder.Services.AddScoped<EventEase.Services.SessionState>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
