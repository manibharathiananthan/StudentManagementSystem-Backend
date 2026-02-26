using DBContext.Data;
using Microsoft.EntityFrameworkCore;
using Service.Implementation;
using Service.Interface;
using Service.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IStudentService,StudentService>();
builder.Services.AddScoped<IDepartmentService,DepartmentService>();
builder.Services.AddAutoMapper(typeof(StudentServiceProfile));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});



builder.Services.AddDbContext<ApplicationDBContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("AllowReact");
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
