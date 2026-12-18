using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddDbContextPool<SampleContext>(
    options => options.UseMySQL(builder.Configuration.GetConnectionString("Default"))
);
builder.Services.AddCors((p) => p.AddDefaultPolicy(policy => policy.WithOrigins("*")
         .AllowAnyHeader()
       .AllowAnyMethod()
             ));
builder.Services.AddTransient<IEmployeeService, EmployeeService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();


