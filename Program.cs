using ConstructAPI.Middleware;
using ConstructAPI.Repositories;
using ConstructAPI.Repositories.Interfaces;
using ConstructAPI.Services;
using ConstructAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "ConstructAPI", Version = "v1" });
});

// CORS — origins loaded from appsettings.json "AllowedOrigins"
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();

builder.Services.AddCors(opt => opt.AddPolicy("MobileApp", p =>
    p.WithOrigins(allowedOrigins)
     .SetIsOriginAllowedToAllowWildcardSubdomains()
     .AllowAnyMethod()
     .AllowAnyHeader()));

// Repositories
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IRequestRepository, RequestRepository>();
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();

// Services
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<RequestService>();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Chrome Private Network Access — short-circuit OPTIONS preflight completely
// so the CORS middleware cannot interfere with the required response headers
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Method == "OPTIONS" &&
        ctx.Request.Headers.ContainsKey("Access-Control-Request-Private-Network"))
    {
        ctx.Response.StatusCode = 204;
        ctx.Response.Headers["Access-Control-Allow-Private-Network"] = "true";
        ctx.Response.Headers["Access-Control-Allow-Origin"] = "*";
        ctx.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS, PATCH";
        ctx.Response.Headers["Access-Control-Allow-Headers"] = "Content-Type, Accept, Authorization";
        ctx.Response.Headers["Access-Control-Max-Age"] = "86400";
        return; // do NOT call next() — return immediately
    }
    await next();
});

app.UseCors("MobileApp");
app.UseAuthorization();
app.MapControllers();

app.Run();
