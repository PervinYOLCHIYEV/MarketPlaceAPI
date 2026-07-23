using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Mapper;
using SmartMarketPlaceAPI.Middlewares;
using SmartMarketPlaceAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Logging.ClearProviders();


var logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/TestWalks_Log.txt", rollingInterval: RollingInterval.Day)  //what does this means ?? 
    .MinimumLevel.Information()  
    .CreateLogger();
// what type of levels do we have what are their differences ?? : Trace   if you choose the Trace then you can log all of them 
//                                                                Debug
//                                                                Info
//                                                                Warning
//                                                                Error
//                                                                Critical
builder.Logging.AddSerilog(logger);


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddSwaggerGen(options =>
{

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SmartMarketPlace API",
        Version = "v1"
    });


    //Add login support to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });

    //Authorize button
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
    });

});

//Before adding the authentication just add Identity solution
builder.Services.AddIdentityCore<IdentityUser>() //Add the core Identity system for managing users
.AddRoles<IdentityRole>()//Enable role management
.AddTokenProvider<DataProtectorTokenProvider<IdentityUser>>("SmartMarket") // Register a system that generates secure tokens for users
.AddEntityFrameworkStores<MarketAuthDbContext>() //Store all Identity data in a database using Entity Framework Core
.AddDefaultTokenProviders();

builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IProductsRepository, SQLProductRepository>();
builder.Services.AddScoped<ICartRepository, SQLCartRepository>();
builder.Services.AddScoped<ICategoryRepository , SQLCategoryRepository>();
builder.Services.AddScoped<IAddressRepository, SQLAddressRepository>();
builder.Services.AddScoped<IOrderRepository, SQLOrderRepository>(); 
builder.Services.AddScoped<IPaymentRepository, SQLPaymentRepository>();
builder.Services.AddDbContext<MarketAuthDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("MarketAuth")));

builder.Services.AddDbContext<MarketDbContext>(options=>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("MarketDbConnection")));       


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateAudience = true ,
    ValidateIssuer = true ,
    ValidateLifetime = true ,
    ValidateIssuerSigningKey = true ,
    ValidIssuer = builder.Configuration["Jwt:Issuer"],
    ValidAudience = builder.Configuration["Jwt:Audience"],
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
}
);

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequiredUniqueChars = 0;
    options.Password.RequiredLength = 6;
});


builder.Services.AddAutoMapper(typeof(AutoMapperProfile));



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlerMiddleware> ();  // what is the job of this?

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
