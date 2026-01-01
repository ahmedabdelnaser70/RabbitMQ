
using Producer.Services;
using Scalar.AspNetCore;
using Shared.Configurations;

namespace Producer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var rabbitmqConfig = builder.Configuration.GetSection(nameof(RabbitMQConfigurations)).Get<RabbitMQConfigurations>();
            builder.Services.AddSingleton(rabbitmqConfig);
            builder.Services.AddScoped<IRbbitMQService, RbbitMQService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            //app.UseAuthorization();
            app.MapControllers();

            app.MapControllers();

            app.Run();
        }
    }
}
