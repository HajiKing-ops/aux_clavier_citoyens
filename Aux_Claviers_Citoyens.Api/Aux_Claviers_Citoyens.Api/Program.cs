using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Services;
using Aux_Claviers_Citoyens.Api.Repository;
using Aux_Claviers_Citoyens.Api.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
        );

});

// Register application services used by controllers
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IUtilisateurService,UtilisateurService>();
builder.Services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
builder.Services.AddScoped<ITournoiService, TournoiService>();
builder.Services.AddScoped<ITournoiRepository, TournoiRepository>();
builder.Services.AddScoped<IJeuRepository, JeuRepository>();
builder.Services.AddScoped<IJeuService, JeuService>();
builder.Services.AddScoped<IJoueurService, JoueurService>();
builder.Services.AddScoped<	IJoueurRepository, JoueurRepository>();
builder.Services.AddScoped<	IEquipeService, EquipeService>();
builder.Services.AddScoped<	IEquipeRepository, EquipeRepository>();
builder.Services.AddScoped<	IRoundService, RoundService>();
builder.Services.AddScoped<	IRoundRepository, RoundRepository>();

builder.Services.AddScoped<	IMatchService, MatchService>();
builder.Services.AddScoped<	IMatchRepository, MatchRepository>();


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
            // Reading JWt from the HttpOnly AccessToken cookie
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Cookies["AccessToken"];
                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;

            },
           
        };

    });

builder.Services.AddAuthorization();


builder.Services.AddControllers();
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
app.UseCors("AllowFlutterWeb"); // Apply CORS before authentication

app.UseAuthentication(); //  Validate the JWT from the AccessToken cookie
app.UseAuthorization();

app.MapControllers();

app.Run();