using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SafeServeUI.Services; //  Add this for JwtAuthHandler

namespace SafeServeUI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //  Add MVC (Controllers + Views)
            builder.Services.AddControllersWithViews();

            //  Register IHttpContextAccessor (Required for JwtAuthHandler)
            builder.Services.AddHttpContextAccessor();

            //  Add JwtAuthHandler
            builder.Services.AddScoped<JwtAuthHandler>();

            //  Configure HttpClient to call Backend API (with JWT support)
            builder.Services.AddHttpClient("SafeServe360API", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7085/api/"); // Backend API Base URL
            }).AddHttpMessageHandler<JwtAuthHandler>();

            //  Add Session for JWT Storage
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            //  Middleware Pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession(); //  Enable session BEFORE Authorization
            app.UseAuthorization();

            //  Default Route (Login Page First)
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
