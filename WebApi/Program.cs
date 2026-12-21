using Entity.Models;
using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repository;
using Service;
using WebApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddTransient<IRatingReposetory, RatingReposetory>();
builder.Services.AddTransient<IRatingService, RatingService>();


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
    ("StoreEx")), ServiceLifetime.Transient);
builder.Host.UseNLog();



var app = builder.Build();
app.UseErrorHandlingMiddleware();
app.MapWhen(context => context.Request.Path.ToString().Contains("/api"),
    apiApp =>
    {
        apiApp.UseRouting();
        apiApp.UseRatingMiddleware();
        apiApp.UseEndpoints(endpoint =>
        {
        endpoint.MapControllers();
        });

    });



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("School") || app.Environment.IsEnvironment("Home"))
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
