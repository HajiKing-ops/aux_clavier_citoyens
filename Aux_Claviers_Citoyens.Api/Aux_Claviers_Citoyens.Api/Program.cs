using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    // The existing status column stores three numeric values in TINYINT(1).
    var configuredConnection = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");
    var connectionString = new MySqlConnectionStringBuilder(configuredConnection)
    {
        TreatTinyAsBoolean = false
    }.ConnectionString;

    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
        );

});

// Share one scoped EF Core context across the request models.
builder.Services.AddScoped<AuthModel>();
builder.Services.AddScoped<UtilisateurModel>();
builder.Services.AddScoped<JeuModel>();
builder.Services.AddScoped<JoueurModel>();
builder.Services.AddScoped<TournoiModel>();
builder.Services.AddScoped<EquipeModel>();
builder.Services.AddScoped<RoundModel>();
builder.Services.AddScoped<MatchModel>();



// CORS policy - allows the Flutter web client to send requests with cookies
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFlutterWeb", policy =>
    {
        policy.WithOrigins()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});


// Configuration JWT authentication and custom validation events
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Read JWT setting from configuration
        var jwtKey = builder.Configuration["Jwt:Key"];
        var jwtIssuer = builder.Configuration["Jwt:Issuer"];
        var jwtAudience = builder.Configuration["Jwt:Audience"];

        // Validate issuer, audience, lifetime and signing key
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey!)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            // Read the JWT cookie before the standard Authorization header fallback.
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Cookies[AuthModel.AccessTokenCookie];
                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;

            },
            OnChallenge = context =>
            {
                if (!context.Request.Path.StartsWithSegments("/api"))
                {
                    context.HandleResponse();
                    var returnUrl = context.Request.GetEncodedPathAndQuery();
                    var query = QueryString.Create("returnUrl", returnUrl);
                    context.Response.Redirect(context.Request.PathBase + "/connexion" + query);
                }
                return Task.CompletedTask;
            }
        };

    });

builder.Services.AddAuthorization();


builder.Services.AddControllersWithViews();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (app.Configuration.GetValue("Deployment:UseHttpsRedirection", true))
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseWhen(context => !context.Request.Path.StartsWithSegments("/api"), web =>
{
    if (!app.Environment.IsDevelopment())
        web.UseExceptionHandler("/erreur/500");
    web.UseStatusCodePagesWithReExecute("/erreur/{0}");
});

app.UseRouting();
app.UseCors("AllowFlutterWeb");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
