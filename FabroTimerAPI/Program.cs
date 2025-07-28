using FabroTimerAPI.Data;
using MySql.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FabroTimerAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplication app = BuildApp(args);

            InitializeApp(app);

            app.Run();
            Console.WriteLine("App is running");
        }

        private static void InitializeApp(WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();
            app.MapControllers();
        }

        private static WebApplication BuildApp(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.WebHost.ConfigureKestrel(options =>
            {
                options.ListenAnyIP(5000);
            });

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySQL(builder.Configuration.GetConnectionString("Database"))
            );

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            return builder.Build();
        }
    }
}