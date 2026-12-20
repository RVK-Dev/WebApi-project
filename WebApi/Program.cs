using Entity.Models;
using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repository;
using Service;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddTransient<IOrdersReposetory, OrdersReposetory>();
builder.Services.AddTransient<IOrdersService, OrdersService>();

builder.Services.AddTransient<IProductsService, ProductsService>();
builder.Services.AddTransient<IProductsReposetory, ProductsReposetory>();

builder.Services.AddTransient<ICategoryService, CategoryService>();
builder.Services.AddTransient<ICatagoryReposetory, CatagoryReposetory>();

builder.Services.AddTransient<IUserService, UserService >();
builder.Services.AddTransient<IUserRepository, UserRepository>();

builder.Services.AddTransient<IPasswordService, PasswordService>();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddDbContext<StoreExContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString
    ("School")), ServiceLifetime.Transient);
builder.Host.UseNLog();



var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("School"))
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
