using Bll;
using IBll;
using Dal;
using Dal.Interfaces;
using Dal.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// רישום מסד הנתונים (ClinicDBContext)
//builder.Services.AddDbContext<ClinicDBContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<ClinicDBContext>(options =>
    options.UseLazyLoadingProxies()
           .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// רישום שכבות DAL ו-BLL
builder.Services.AddScoped<Dal.Interfaces.ISpecialtyDal, Dal.SpecialtyDal>();
builder.Services.AddScoped<IBll.ISpecialtyBll, Bll.SpecialtyBll>();
builder.Services.AddScoped<Dal.Interfaces.IDoctorDal, Dal.DoctorDal>();
builder.Services.AddScoped<IBll.IDoctorBll, Bll.DoctorBll>();
builder.Services.AddScoped<Dal.Interfaces.IPatientDal, Dal.PatientDal>();
builder.Services.AddScoped<IBll.IPatientBll, Bll.PatientBll>();
builder.Services.AddScoped<IBll.IAppointmentBll, Bll.AppointmentBll>();
builder.Services.AddScoped<Dal.Interfaces.IAppointmentDal, Dal.AppointmentDal>();

// הגדרת CORS עבור פרויקט ה-Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();