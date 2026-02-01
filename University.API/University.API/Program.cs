using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using University.API.Core.DTOs;
using University.API.Core.Handlers;
using University.API.Error.Logs;
using University.API.Filter;
using University.API.Middleware;
using University.API.Random;
using University.API.Repository.Context;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;
using University.API.Repository.Repositories;
using University.API.Repository.Tenancy;
using University.API.Resolver;

var builder = WebApplication.CreateBuilder(args);

var tenants = new Dictionary<string, Tenant>(StringComparer.OrdinalIgnoreCase)
{
    ["default"] = new Tenant
    {
        Id = "default",
        Name = "Default",
        ConnectionString = "Server=CPAMMOP-NH01;Database=default;Uid=cfpp;Pwd=Password1!;TrustServerCertificate=True;"
    },
    ["sample"] = new Tenant
    {
        Id = "sample",
        Name = "Sample",
        ConnectionString = "Server=CPAMMOP-NH01;Database=sample;Uid=cfpp;Pwd=Password1!;TrustServerCertificate=True;"
    },
    ["Demo"] = new Tenant
    {
        Id = "Demo",
        Name = "Demo",
        ConnectionString = "Server=CPAMMOP-NH01;Database=demo;Uid=cfpp;Pwd=Password1!;TrustServerCertificate=True;"
    }
};

builder.Services.AddScoped<TenantContext>();

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IGradeRepository, GradeRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();

builder.Services.AddScoped<IRandomTest, RandomTest>();
builder.Services.AddScoped<University.API.Error.Logs.ILogger, Logger>();

builder.Services.AddSingleton<IResolver>(new HeaderResolver(tenants));
builder.Services.AddSingleton<IResolver>(new SubdomainResolver(tenants));

string variable = "USE_TENANT";
bool useTenant = Environment.GetEnvironmentVariable(variable) == "true";

builder.Services.AddDbContext<SqlContext>(
    (sp, options) => 
    {
        var config = sp.GetRequiredService<IConfiguration>();
        var tenantContext = sp.GetRequiredService<TenantContext>();
        
        if (useTenant)
        {
            var tenant = tenantContext.Current ?? throw new InvalidOperationException("Tenant not resolved yet.");            
            options.UseSqlServer(tenant.ConnectionString);
        }
        else 
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
        }            
    }
);

builder.Services.AddControllers(
    options => options.Filters.Add<ErrorFilter>());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(config =>
    config.RegisterServicesFromAssemblies(typeof(CreateStudentMiddleData).Assembly));

builder.Services.AddAutoMapper(config =>
    {
        config.CreateMap<Student, StudentDto>();
        config.CreateMap<Subject, SubjectDto>();
        config.CreateMap<Grade, GradeDto>();
    }
);

builder.Logging.AddLog4Net("LogConfig.config");

var app = builder.Build();

if (useTenant)
{
    app.UseMiddleware<TenantMiddleware>();
}

using (var scope = app.Services.CreateScope())
{
    if (useTenant)
    {
        foreach (var tenant in tenants)
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseSqlServer(tenant.Value.ConnectionString)
                .EnableSensitiveDataLogging(false)
                .EnableDetailedErrors()
                .Options;

            using var context = new SqlContext(options);
            var pending = await context.Database.GetPendingMigrationsAsync();
            if (pending.Any())
            {
                await context.Database.MigrateAsync();
            }
        }
    }
    else
    {
        var context = scope.ServiceProvider.GetRequiredService<SqlContext>();
        context.Database.Migrate();
    }        
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "University API v1");
    options.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
