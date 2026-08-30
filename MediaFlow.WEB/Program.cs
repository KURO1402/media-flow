using MediaFlow.WEB.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC con vistas Razor
builder.Services.AddControllersWithViews();

// Necesario para que ApiClient pueda leer el token desde la sesión
builder.Services.AddHttpContextAccessor();

// Sesión: aquí se guarda el JWT, el nombre y el rol del usuario logueado
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// HttpClient tipado apuntando a la API de MediaFlow
builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
        ?? throw new InvalidOperationException("Falta configurar 'ApiBaseUrl' en appsettings.json");
    client.BaseAddress = new Uri(apiBaseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// La sesión debe habilitarse antes de que los controllers la usen
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
