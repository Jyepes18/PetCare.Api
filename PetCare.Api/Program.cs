using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PetCare.Data.Entities;
using PetCare.Services.Models;
using PetCare.Data.Connection;
using PetCare.Data.Interfaces;
using PetCare.Data.Repositories;
using PetCare.Services.Interfaces;
using PetCare.Services.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Components ??= new();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT"
        };
        return Task.CompletedTask;
    });
    options.AddOperationTransformer((operation, context, _) =>
    {
        if (!context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            operation.Security = [new() { [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = [] }];
        return Task.CompletedTask;
    });
});

var jwt = builder.Configuration.GetRequiredSection(nameof(JwtSettings)).Get<JwtSettings>();
if (jwt is null || string.IsNullOrWhiteSpace(jwt.SecretKey) || Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32 ||
    string.IsNullOrWhiteSpace(jwt.Issuer) || string.IsNullOrWhiteSpace(jwt.Audience) || jwt.ExpirationMinutes <= 0)
    throw new InvalidOperationException("Configure JwtSettings con emisor, audiencia, duración y una clave de al menos 32 bytes.");

builder.Services.AddSingleton(jwt);
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new()
    {
        ValidateIssuerSigningKey = true, IssuerSigningKey = jwt.GetSigningKey(),
        ValidateIssuer = true, ValidIssuer = jwt.Issuer,
        ValidateAudience = true, ValidAudience = jwt.Audience,
        ValidateLifetime = true, RequireExpirationTime = true, ClockSkew = TimeSpan.Zero,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            var user = context.Principal!;
            try
            {
                user.GetUserId();
                user.RequiredClaim(ClaimTypes.Name);
                user.RequiredClaim(ClaimTypes.Email);
                user.RequiredClaim(JwtRegisteredClaimNames.Jti);
                if (user.RequiredClaim(ClaimTypes.Role) != user.GetUserType().ToString())
                    context.Fail("Rol inválido");
            }
            catch (UnauthorizedAccessException ex)
            {
                context.Fail(ex);
            }
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();

// Configuración de base de datos
builder.Services.Configure<PetCareConnection>(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException("La cadena de conexión no está configurada.");
});

// Inyección de dependencias
builder.Services.AddScoped<IPetCareClient, PetCareClient>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IPetRepository, PetRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProviderService, ProviderService>();
builder.Services.AddScoped<IServiceRespository, ServiceRespository>();
builder.Services.AddScoped<IServicesServices, ServicesServices>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IAvailabilityRepository, AvailabilityRepository>();
builder.Services.AddScoped<IAvailabilityService, AvailabilityService>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IProviderRepository>(services =>
    new ProviderRepository(services.GetRequiredService<ILogger<ProviderRepository>>(),
        services.GetRequiredService<IPetCareClient>(), publicOnly: !builder.Environment.IsDevelopment()));

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "PetCare API V1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
