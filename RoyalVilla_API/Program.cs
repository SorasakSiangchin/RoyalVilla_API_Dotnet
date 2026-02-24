using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using RoyalVilla_API.Data;
using RoyalVilla_API.Models;
using RoyalVilla.DTO;
using RoyalVilla_API.Services;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var key = Encoding.ASCII.GetBytes(builder.Configuration.GetSection("JwtSettings")["Secret"]);

// AddAuthentication() = ลงทะเบียน Authentication Service + ตั้งค่าวิธีตรวจสอบตัวตนของ User
builder.Services.AddAuthentication(option =>
{
    // JwtBearerDefaults.AuthenticationScheme -> ใช้ JWT (JSON Web Token) เป็นวิธีตรวจสอบ
    // ใช้ DefaultAuthenticateScheme ตรวจสอบ
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    // DefaultChallengeScheme -> วิธีที่ใช้เมื่อ User ไม่มี Token หรือ Token ไม่ถูกต้อง (ส่ง 401 Unauthorized)
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    // DefaultScheme -> Scheme (วิธี) ที่ใช้เป็น Default ทั่วไป เมื่อไม่ได้ระบุ Scheme อื่น ๆ
    option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(option =>
{
    option.RequireHttpsMetadata = false;       // ① บังคับ HTTPS หรือไม่ (dev = false, prod = true)
    option.SaveToken = true;                   // ② เก็บ Token ไว้ใช้ใน HttpContext.Items ของ current request
    option.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,       // ③ ตรวจสอบลายเซ็น
        IssuerSigningKey = new SymmetricSecurityKey(key),  // ④ ใช้ Secret Key
        
        ValidateIssuer = false,                // ⑤ ไม่ตรวจสอบ Issuer
        ValidateAudience = false,              // ⑥ ไม่ตรวจสอบ Audience
        
        ValidateLifetime = true,               // ⑦ ตรวจสอบว่า Token หมดอายุหรือไม่
        ClockSkew = TimeSpan.Zero              // ⑧ ไม่ยอมให้เกินเวลา
    };
});

builder.Services.AddCors();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// มาทำความเข้าใจ
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document , context , cancellationToken) =>
    {
        document.Components ??= new();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http ,
                Scheme = "bearer" ,
                BearerFormat = "JWT" ,
                Description = "Enter JWT Bearer Token"
            }
        };

        document.Security = [
            new OpenApiSecurityRequirement {
                {
                    new OpenApiSecuritySchemeReference("Bearer") ,
                    new List<string>()
                }
            }
        ];

        return Task.CompletedTask;
    });
});

builder.Services.AddAutoMapper(o =>
{
    o.CreateMap<Villa , VillaCreateDTO>().ReverseMap();
    o.CreateMap<Villa , VillaUpdateDTO>().ReverseMap();
    o.CreateMap<Villa , VillaDTO>().ReverseMap();
    o.CreateMap<VillaUpdateDTO , VillaDTO>().ReverseMap();
    o.CreateMap<User, UserDTO>().ReverseMap();

    o.CreateMap<VillaAmenities, VillaAmenitiesCreateDTO>().ReverseMap();
    o.CreateMap<VillaAmenities, VillaAmenitiesUpdateDTO>().ReverseMap();
    o.CreateMap<VillaAmenities, VillaAmenitiesDTO>().ForMember(
        dest => dest.VillaName , opt => opt.MapFrom(src => src.Villa != null ? src.Villa.Name : string.Empty));
    o.CreateMap<VillaAmenitiesDTO, VillaAmenities>().ReverseMap();
});

builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();
await SeedDataAsync(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// WithExposedHeaders() = ระบุว่า headers ไหนใน Response ที่ Client สามารถเข้าถึงได้
app.UseCors(o => o.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("*"));
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task SeedDataAsync (WebApplication app)
{
    // 1. สร้าง Dependency Injection scope เพื่อจัดการ services
    // Scope คือ "กล่อง" ที่เก็บ services ไว้ชั่วคราว เมื่อ scope จบลง → services ถูกทำความสะอาด(Dispose)
    using var scope = app.Services.CreateScope();
    // 2. ดึง ApplicationDbContext จาก DI container (DI Container เป็นระบบอัตโนมัติที่สร้างและจัดการ services แล้วให้แอปใช้งาน)
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    // 3. รัน migrations (สร้าง/อัปเดต database schema)
    await context.Database.MigrateAsync();
}