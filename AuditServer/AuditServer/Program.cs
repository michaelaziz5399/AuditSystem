#region Using Directives
using AuditServer.DataBase.DBContext;
using AuditServer.DataBase.Entities;
using AuditServer.Mapper;
using AuditServer.Services.AttendanceServices;
using AuditServer.Services.AuditorService;
using AuditServer.Services.AuthService;
using AuditServer.Services.BackgroundServices;
using AuditServer.Services.BranchService;
using AuditServer.Services.DelegationService;
using AuditServer.Services.DepartmentServices;
using AuditServer.Services.GovernorateServices;
using AuditServer.Services.RegionalDirectiveServices;
using AuditServer.Services.RegionServices;
using AuditServer.Services.RoleServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
#endregion

var builder = WebApplication.CreateBuilder(args);


#region Database Context Configuration

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
#endregion

#region Identity Framework Configuration

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;

    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();
#endregion

#region Authentication & JWT Bearer Token Configuration
var jwtSettings = builder.Configuration.GetSection("JWT");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // تترك false في بيئة التطوير المحلية
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]!))
    };
});
#endregion


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
#region Mapper

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(AuthMappingProfile).Assembly);
    cfg.AddMaps(typeof(RegionalDirectiveProfile).Assembly);
    cfg.AddMaps(typeof(AuditorMappingProfile).Assembly);
    cfg.AddMaps(typeof(DepartmentProfile).Assembly);
    cfg.AddMaps(typeof(GeographyProfile).Assembly);
    cfg.AddMaps(typeof(RoleProfile).Assembly);
    cfg.AddMaps(typeof(DelegationProfile).Assembly);
    cfg.AddMaps(typeof(AttendanceProfile).Assembly);
});

#endregion

#region تسجيل الخدمات (Scoped & Hosted Services)
builder.Services.AddScoped<IAuthRepo, AuthRepo>();
builder.Services.AddScoped<IAuditorRepo, AuditorRepo>();
builder.Services.AddScoped<IRegionalDirectiveRepo, RegionalDirectiveRepo>();
builder.Services.AddScoped<IRegionRepo, RegionRepo>();
builder.Services.AddScoped<IGovernorateRepo, GovernorateRepo>();
builder.Services.AddScoped<IBranchRepo, BranchRepo>();
builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
builder.Services.AddScoped<IRoleRepo,RoleRepo>();
builder.Services.AddScoped<IAttendanceRepo,AttendanceRepo>();
builder.Services.AddScoped<IDelegationRepo,DelegationRepo>();
builder.Services.AddHostedService<TokenCleanupHostedService>();
builder.Services.AddHostedService<DelegationStatusSyncBackgroundService>();
#endregion

#region CORS Policy Configuration (For Angular Frontend Integration)

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
#endregion

var app = builder.Build();

#region Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // تفعيل OpenAPI و Scalar API UI
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Audit Management System API Reference";
        options.Theme = ScalarTheme.Purple;
    });
}
#endregion

#region Database Migration and Seeding
app.UseHttpsRedirection();

app.UseCors("AllowAngularDev");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
#endregion