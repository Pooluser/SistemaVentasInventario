using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Services;
using SistemaVentasInventario.Web.Services.Portal;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Portal.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables().AddCommandLine(args);
builder.Services.AddControllersWithViews();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Falta ConnectionStrings:DefaultConnection en appsettings.json.");
var verificarConexion = new SqlConnectionStringBuilder(connectionString);


// Desactiva MARS para conservar los puntos de guardado de las transacciones.
var sqlConnection = new SqlConnectionStringBuilder(connectionString) { MultipleActiveResultSets = false }.ConnectionString;
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(sqlConnection));
builder.Services.AddOptions<PortalOptions>().Bind(builder.Configuration.GetSection("Portal"))
    .ValidateDataAnnotations()
    .Validate(o => o.Transferencia != null && o.Yape != null && o.Plin != null &&
        new[] { o.Transferencia, o.Yape, o.Plin }.All(d => !d.Habilitado ||
            (!string.IsNullOrWhiteSpace(d.Titular) && d.Titular.Length <= 100 &&
             !string.IsNullOrWhiteSpace(d.Destino) && d.Destino.Length <= 200)),
        "Un medio de pago habilitado necesita titular (máximo 100) y destino (máximo 200).")
    .Validate(o => o.Transferencia != null && o.Yape != null && o.Plin != null && o.Metodos().Count > 0,
        "Habilita al menos un método de pago válido.")
    .ValidateOnStart();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Account/AccessDenied";
    o.ExpireTimeSpan = TimeSpan.FromHours(8); o.SlidingExpiration = true;
    o.Cookie.Name = "SVI.Auth"; o.Cookie.HttpOnly = true; o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.EventsType = typeof(ValidarSesionCookie);
});
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ValidarSesionCookie>();
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<VentaService>();
builder.Services.AddScoped<InventarioService>();
builder.Services.AddScoped<PortalCuentaService>();
builder.Services.AddScoped<PortalPedidoService>();
builder.Services.AddHostedService<ReservasWorker>();
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync("Demasiados intentos. Espera un momento y vuelve a intentarlo.", token);
    };
    o.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    o.AddPolicy("registro", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromHours(1), QueueLimit = 0 }));
});

var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Inicio}/{action=Index}/{id?}");
app.Run();
