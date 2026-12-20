using ToDoPrj.WebMvc.Services;

namespace ToDoPrj.WebMvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            var httpClientBuilder = builder.Services.AddHttpClient<ToDoApiClient>(client =>
            {
                var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7290";
                client.BaseAddress = new Uri(apiBaseUrl);
            });

            if (builder.Environment.IsDevelopment())
            {
                httpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                });
            }

            var app = builder.Build();

            
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
