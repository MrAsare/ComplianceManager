using System.Text.Json;
using System.Text.Json.Serialization;
using ComplianceManager.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using Microsoft.OpenApi;
using Amazon.S3;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddDefaultAWSOptions(
    builder.Configuration.GetAWSOptions()
);


builder.Services.AddAWSService<IAmazonS3>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri(
                    "https://login.microsoftonline.com/04bdb5b6-dd8c-4669-afb7-a1c604b33561/oauth2/v2.0/authorize"),

                TokenUrl = new Uri(
                    "https://login.microsoftonline.com/04bdb5b6-dd8c-4669-afb7-a1c604b33561/oauth2/v2.0/token"),

                Scopes = new Dictionary<string, string>
                {
                    {
                        "api://72b39ff8-e7b1-4e33-8b5e-38dcc6fdc266/Obligations.ReadWrite",
                        "Access ComplianceManager API"
                    }
                }
            }
        }
    });

    options.AddSecurityRequirement(document =>
    new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("oauth2", document),
            new List<string>
            {
                "api://72b39ff8-e7b1-4e33-8b5e-38dcc6fdc266/Obligations.ReadWrite"
            }
        }
    });

});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddScoped<IFileStorageService, S3FileStorageService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.OAuthClientId("46b6d0ba-76b5-40f6-9398-88976fea9b6e");
        options.OAuthUsePkce();
    });
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
