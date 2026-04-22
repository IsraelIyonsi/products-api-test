using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Products.Application.Constants;
using Products.Infrastructure.Auth;

namespace Products.Api.Extensions;

public static class ServiceCollectionExtensions
{
    private const string BearerScheme = JwtBearerDefaults.AuthenticationScheme;
    private const string SwaggerBearerDescription = "JWT Authorization header. Example: \"Bearer {token}\"";

    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

        services.AddAuthentication(BearerScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(BearerScheme)
            .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
            {
                var settings = jwtOptions.Value;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    RequireSignedTokens = true,
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = AuthConstants.Claims.Username,
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role
                };
            });

        return services;
    }

    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthConstants.Policies.CanCreateProducts,
                policy => policy.RequireRole(AuthConstants.Roles.Admin));

            options.AddPolicy(AuthConstants.Policies.CanReadProducts,
                policy => policy.RequireAuthenticatedUser());
        });

        return services;
    }

    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(ApiInfo.SwaggerDocName, new OpenApiInfo
            {
                Title = ApiInfo.ServiceName,
                Version = ApiInfo.SwaggerDocVersion,
                Description = ApiInfo.SwaggerDocDescription
            });

            var bearerScheme = new OpenApiSecurityScheme
            {
                Name = AuthConstants.AuthorizationHeader,
                Type = SecuritySchemeType.Http,
                Scheme = AuthConstants.BearerSchemeLower,
                BearerFormat = AuthConstants.JwtBearerFormat,
                In = ParameterLocation.Header,
                Description = SwaggerBearerDescription,
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = BearerScheme
                }
            };

            options.AddSecurityDefinition(BearerScheme, bearerScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [bearerScheme] = Array.Empty<string>()
            });
        });

        return services;
    }

    public static IServiceCollection AddClientCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration
            .GetSection(ConfigKeys.ClientOriginsSection)
            .Get<string[]>() ?? Array.Empty<string>();

        services.AddCors(options =>
        {
            options.AddPolicy(ConfigKeys.DefaultCorsPolicy, policy =>
            {
                if (origins.Length == 0)
                {
                    policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
                }
                else
                {
                    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
                }
            });
        });

        return services;
    }
}
