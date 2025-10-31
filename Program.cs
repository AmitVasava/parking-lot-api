using ParkingLotApp.Domain.model;
using ParkingLotApp.service;

namespace ParkingLotApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Register domain singletons / services
            // If you have a ParkingLot singleton class with ParkingLot.Instance:
            builder.Services.AddSingleton(ParkingLot.Instance);

            // Register gates (example singletons with IDs)
            builder.Services.AddSingleton<EntryGate>(_ => new EntryGate("EG1"));
            builder.Services.AddSingleton<ExitGate>(_ => new ExitGate("XG1"));

            // Register application service that will orchestrate parking
            builder.Services.AddSingleton<IParkingService, ParkingService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
