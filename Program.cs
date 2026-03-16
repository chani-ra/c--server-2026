using c__repository_2026.c__service_2026.Interfaces;
using c__repository_2026.c__service_2026.Services;
using Service.Interfaces;
using c__SQL_2026.Identification; // ודאי שזה ה-namespace של ה-DbContext שלך
using c__nRepository_2026.Interfaces; // ה-namespace של ה-Repositories
using c__nRepository_2026.Repositories; // ה-namespace של מימושי הרפוזיטורי
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. הוספת תמיכה בקונטרולרים ו-Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. רישום ה-DbContext (חשוב מאוד לחיבור ל-SQL)
builder.Services.AddDbContext<IdentificationContext>();

// 3. רישום כל הסרביסים (Business Logic)
builder.Services.AddScoped<ICharacterService, CharacterService>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IGalleryService, GalleryService>();
builder.Services.AddScoped<IDetectedService, DetectedCharacterService>();

// 4. רישום כל הרפוזיטוריז (Data Access)
builder.Services.AddScoped<ICharacterRepository, CharacterRepository>();
builder.Services.AddScoped<IImageRepository, ImageRepository>();
builder.Services.AddScoped<IGalleryRepository, GalleryRepository>();
builder.Services.AddScoped<IDetectedRepository, DetectedCharacterRepository>();

var app = builder.Build();

// 5. הגדרת דף ה-Swagger (יופיע רק בפיתוח)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// מאפשר ל-API למצוא את ה-Controllers שלך
app.MapControllers();

app.Run();