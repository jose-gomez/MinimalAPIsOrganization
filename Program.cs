
using Carter;
using MinimalAPIsOrganization.Endpoints;
using MinimalAPIsOrganization.Interface;

namespace MinimalAPIsOrganization
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            // Map endpoints from extension methods
            app.MapUserEndpoints();

            // Auto-discover and register endpoint definitions
            var endpointDefinitions = typeof(Program).Assembly
                .GetTypes()
                .Where(t => typeof(IEndpointDefinition).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
                .Select(Activator.CreateInstance)
                .Cast<IEndpointDefinition>()
                .ToList();

            foreach (var definition in endpointDefinitions)
            {
                definition.DefineServices(builder.Services);
            }

            foreach (var definition in endpointDefinitions)
            {
                definition.DefineEndpoints(app);
            }

            // Use Carter. Remember to install using dotnet add package Carter
            app.MapCarter();


            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.Run();
        }
    }
}
