using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore;
using TechAir_Backend_API;
using TechAir_Backend_API.Data;
using TechAir_Backend_API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Scalar.AspNetCore;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes.Add("oauth2", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.OAuth2,
            Flows = new OpenApiOAuthFlows
            {
                AuthorizationCode = new OpenApiOAuthFlow
                {
                    AuthorizationUrl = new Uri("http://localhost:8080/realms/Field%20Service%20Management%20API/protocol/openid-connect/auth"),
                    TokenUrl = new Uri("http://localhost:8080/realms/Field%20Service%20Management%20API/protocol/openid-connect/token"),

                    Scopes = new Dictionary<string, string>
                    {
                        { "openid",             "OpenID Connect" },
                        { "email",              "Datos de email del usuario" },
                        { "Full_Acces",  "field" },
                    }
                }
            }
        });

        // El security requirement indica qué scopes se pedirán por defecto
        document.Security =
        [
            new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("oauth2"),
                    ["openid", "email", "Full_Acces"]
                }
            }
        ];

        return Task.CompletedTask;
    });
});


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(jwtoptions =>
{
    jwtoptions.Authority = "http://localhost:8080/realms/Field%20Service%20Management%20API";
    jwtoptions.Audience = "Field Service API";
    jwtoptions.RequireHttpsMetadata = false;
});

builder.Services.AddAuthorization();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITechnicianAssignmentService, TechnicianAssignmentService>();
builder.Services.AddAuthorizationBuilder();
builder.Services.AddPagination(options =>
{
    options.DefaultSize = 5;
});

var app = builder.Build();

app.UseStatusCodePages();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Field Service Management API";
        // Indicar qué esquema usar por defecto en la UI de Scalar
        options.AddPreferredSecuritySchemes("oauth2");
        // Configurar el flujo Authorization Code con los datos del cliente Keycloak
        options.AddAuthorizationCodeFlow("oauth2", flow =>
        {
            // Cliente público dedicado a Scalar en Keycloak
            flow.ClientId = "frontend";
            flow.Pkce = Scalar.AspNetCore.Pkce.Sha256;
            // Incluir el scope que activa el Audience Mapper → aud: ["Field Service API"]
            flow.SelectedScopes = ["openid", "email", "Full_Acces"];
        });
    });
}

// En producción siempre redirigir a HTTPS, pero en dev se usa HTTP para
// evitar Mixed Content al conectar con Keycloak (que también corre en HTTP)
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.Run();
