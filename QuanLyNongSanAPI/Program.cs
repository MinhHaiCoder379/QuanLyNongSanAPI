using Microsoft.EntityFrameworkCore;
using QuanLyNongSanAPI.Data;
using QuanLyNongSanAPI.Services;
using QuanLyNongSanAPI.Services.Interfaces; // nếu có

var builder = WebApplication.CreateBuilder(args);

// Kết nối DB
builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng ký các service (chú ý dùng đúng tên class)
builder.Services.AddScoped<FarmService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<WarehouseService>();
builder.Services.AddScoped<BatchService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
