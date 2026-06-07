using Lumicore_ViewModel.ImageContent;

namespace Lumicore_UI_Blazor.ProgramExtension
{
    public static class ViewModelExtensions
    {
        public static IServiceCollection AddViewModels(
            this IServiceCollection services)
        {
            services.AddTransient<ImageContent_ViewModel>();
            services.AddTransient<ImageSingle_Modal_ViewModel>();

            return services;
        }
    }
}
