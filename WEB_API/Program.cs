
using Gym;
using GymBL;
using GymDAL;
// using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. שירותי בסיס של Web API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // דורש חבילת Swashbuckle.AspNetCore (או השאירי AddOpenApi אם לא התקנת Swagger)

// 2. רישום מסד הנתונים והשכבות שלך (Dependency Injection)
// אם GymContext מגדיר בעצמו OnConfiguring עם ConnectionString:
builder.Services.AddDbContext<GymContext>();

// רישום מחלקות ה-BL וה-DAL (דוגמה לפי ישויות המערכת שלך):
builder.Services.AddScoped<ICustomerBL, CustomerBL>();
builder.Services.AddScoped<ICustomerDAL, CustomerDAL>();

// הוסיפי כאן זוג שורות דומה עבור שאר הישויות (מנויים, אימונים וכו'):
// builder.Services.AddScoped<ISubscriptionBL, SubscriptionBL>();
// builder.Services.AddScoped<ISubscriptionDAL, SubscriptionDAL>();

// 3. הגדרת CORS (חובה לחיבור ל-React)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 4. הגדרת צינור עיבוד הבקשות (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowReact"); // חייב להופיע לפני MapControllers

app.UseAuthorization();

app.MapControllers();

app.Run();