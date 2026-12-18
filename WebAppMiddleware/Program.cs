//using WebAppMiddleware.Middleware.Middleware;

namespace WebAppMiddleware
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddTransient<CustomMiddlewareDemo>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.UseMyMiddleware();
            //app.Use(async (context, next) =>
            //{
            //    await context.Response.WriteAsync("Getting Response from 1st Middleware");
            //    await next();
            //    await context.Response.WriteAsync("Getting reverse from 1st Middleware");
            //});
            app.Run(async (context) =>
            {
                await context.Response.WriteAsync("Getting Response from 2nd Middleware");
            });
            
            //app.UseMiddleware<CustomMiddlewareDemo>();
            /*app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();*/

            app.Run();
        }
    }
}
