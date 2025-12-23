using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Pharmacy_management_system.DTOs;
using Pharmacy_management_system.Models;
using Pharmacy_management_system.Repositories;
using Pharmacy_management_system.Repositories.Credit;
using Pharmacy_management_system.Repositories.Favourite;
using Pharmacy_management_system.Repositories.Implementations;
using Pharmacy_management_system.Repositories.Interfaces;
using Pharmacy_management_system.Repositories.Review;
using Pharmacy_management_system.Services;
using Pharmacy_system.Appdbcontext;
using Pharmacy_system.Interfaces;
using Pharmacy_system.Repositories.Product;
using Pharmacy_system.Repositories.User;
using Pharmacy_system.Services;
using PhrmacyV2.Services;
using Stripe;
using System.Text;
using YourNamespace.Models;
using Pharmacy_system.Repositories.SystemAdmins;
using System.Text.Json.Serialization;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);


QuestPDF.Settings.License = LicenseType.Community;

var stripeSettings = builder.Configuration.GetSection("Stripe");
StripeConfiguration.ApiKey = stripeSettings["SecretKey"];

Console.WriteLine("✅ Stripe configured with secret key: " + new string('*', stripeSettings["SecretKey"]?.Length ?? 0 - 4) + stripeSettings["SecretKey"]?.Substring(stripeSettings["SecretKey"]?.Length ?? 0 - 4));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.MaxDepth = 64;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPdfOrderService, PdfOrderService>();

builder.Services.AddHttpClient<IIxxilonService, IxxilonService>();
builder.Services.AddScoped<IIxxilonService, IxxilonService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISystemAdminRepository, SystemAdminRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>(); // تم إزالة التكرار وإبقاء نسخة واحدة
builder.Services.AddScoped<IPharmacyRepository, PharmacyRepository>();
builder.Services.AddScoped<CreditIRepo, CreditRepo>();
builder.Services.AddScoped<IUserRepositoryyy, UserRepositoryyy>();
builder.Services.AddScoped<IRepo_Favourite, Repo_Favourite>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ReviewsIRepo, ReviewsRepo>();

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IProductService, Pharmacy_system.Services.ProductService>();
builder.Services.AddScoped<ITokenService, Pharmacy_system.Services.TokenService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddDbContext<PharmacyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

builder.Services.AddMemoryCache();

builder.Services.Configure<KlarnaSettings>(builder.Configuration.GetSection("Klarna"));
builder.Services.AddHttpClient<IKlarnaService, KlarnaService>();
builder.Services.AddScoped<IKlarnaService, KlarnaService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddLogging();
var key = builder.Configuration["Jwt:Key"] ?? throw new ArgumentNullException("Jwt:Key");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();