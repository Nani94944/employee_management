using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using employee_management.Data;
using employee_management.Services;

var builder = WebApplication.CreateBuilder ( args );

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext> ( options =>
    options.UseMySql ( builder.Configuration.GetConnectionString ( "DefaultConnection" ) ,
    new MySqlServerVersion ( new Version ( 8 , 0 , 21 ) ) ) );

builder.Services.AddScoped<IAuthService , AuthService> ();
builder.Services.AddScoped<IEmployeeService , EmployeeService> ();
builder.Services.AddScoped<IDepartmentService , DepartmentService> ();
builder.Services.AddScoped<IAttendanceService , AttendanceService> ();
builder.Services.AddScoped<IReportService , ReportService> ();

builder.Services.AddControllers ();
builder.Services.AddEndpointsApiExplorer ();
builder.Services.AddSwaggerGen ( c =>
{
    c.SwaggerDoc ( "v1" , new OpenApiInfo { Title="Employee Management API" , Version="v1" } );

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition ( "Bearer" , new OpenApiSecurityScheme
    {
        Description="JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"" ,
        Name="Authorization" ,
        In=ParameterLocation.Header ,
        Type=SecuritySchemeType.ApiKey ,
        Scheme="Bearer"
    } );

    c.AddSecurityRequirement ( new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    } );
} );

// Add JWT Authentication
builder.Services.AddAuthentication ( JwtBearerDefaults.AuthenticationScheme )
    .AddJwtBearer ( options =>
    {
        options.TokenValidationParameters=new TokenValidationParameters
        {
            ValidateIssuerSigningKey=true ,
            IssuerSigningKey=new SymmetricSecurityKey ( Encoding.UTF8
                .GetBytes ( builder.Configuration.GetSection ( "AppSettings:Token" ).Value ) ) ,
            ValidateIssuer=false ,
            ValidateAudience=false
        };
    } );

var app = builder.Build ();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment ())
{
    app.UseSwagger ();
    app.UseSwaggerUI ();
}

app.UseHttpsRedirection ();

app.UseAuthentication ();
app.UseAuthorization ();

app.MapControllers ();

app.Run ();