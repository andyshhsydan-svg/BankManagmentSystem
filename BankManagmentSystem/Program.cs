using BankManagmentSystem.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Data Source=ANDISHEH\\SQL2025;Initial Catalog=BankManagmentSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30")));

builder.Services.AddControllersWithViews();
builder.Services.AddControllers().AddJsonOptions(
    option=> {
        option.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase; });
var app = builder.Build();


app.UseRouting();
app.UseStaticFiles();

//app.MapGet("/", () => "Hello World!");

app.MapControllers();
app.Run();
