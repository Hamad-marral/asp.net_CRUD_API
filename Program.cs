using Microsoft.EntityFrameworkCore;
using StudentAPI.Models;


var builder = WebApplication.CreateBuilder(args);

// 1. Sirf Controllers ki service add karein
builder.Services.AddControllers();


var provider = builder.Services.BuildServiceProvider();
var configuration = provider.GetRequiredService<IConfiguration>();
builder.Services.AddDbContext<MyDbContext>(item=>item.UseSqlServer(configuration.GetConnectionString("dbc")));
builder.WebHost.UseUrls("http://localhost:5087");

var app = builder.Build();
 
// 2. Routing aur Controllers ko map karein
app.UseAuthorization();
app.MapControllers();

app.Run();