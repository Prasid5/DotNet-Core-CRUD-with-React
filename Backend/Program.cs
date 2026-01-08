using Backend.Models;
using Microsoft.EntityFrameworkCore;

var  MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy  =>
                      {
                        //   policy.WithOrigins("http://example.com",
                        //                       "http://www.contoso.com");//It means this API is accessible  to these two sites.
                          policy.WithOrigins("https://localhost:5173")
                          .AllowAnyMethod()// It will allow all the method not only the GET.
                          .AllowAnyHeader();// It will allow X-Pagination.
                      });
});

//services
builder.Services.AddControllers();
string connectionString=builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new ArgumentNullException("connectionString is null");
builder.Services.AddDbContext<ApplicationDBContext>(options =>options.UseNpgsql(connectionString));

var app = builder.Build();

app.UseCors(MyAllowSpecificOrigins);

//middleware
app.MapControllers();

app.Run();
