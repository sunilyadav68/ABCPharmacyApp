
namespace ABCPharmacyApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Only add controllers
            builder.Services.AddControllers();

            var app = builder.Build();

            // Order matters for instant loading of your UI
            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseRouting();
            app.MapControllers();

            app.Run();

        }
    }
}
