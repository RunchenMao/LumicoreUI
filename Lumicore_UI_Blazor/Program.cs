using Lumicore_UI_Blazor.Components;
using Lumicore_UI_Blazor.ProgramExtension;

namespace Lumicore_UI_Blazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder =
                WebApplication.CreateBuilder(args);

            builder.Services
                .AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddLumicoreServices(
                builder.Configuration);
            
            //ViewModelµƒ“¿¿µ◊¢»Î√«
            builder.Services.AddViewModels();


            //builder.WebHost.UseUrls(
            //    "http://0.0.0.0:8000",
            //    "http://[::]:9000"
            //);

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseAntiforgery();

            app.MapStaticAssets();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}