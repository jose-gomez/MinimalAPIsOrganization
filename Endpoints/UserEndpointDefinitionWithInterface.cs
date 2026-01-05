using MinimalAPIsOrganization.Interface;

namespace MinimalAPIsOrganization.Endpoints
{
    public class UserEndpointDefinitionWithInterface : IEndpointDefinition
    {
        public void DefineEndpoints(IEndpointRouteBuilder app)
        {
            app.MapGet("/users", () => Results.Ok(new List<string> { "Alice", "Bob" }));

            app.MapPost("/users", (string name) => Results.Created($"/users/{name}", name));
        }

        public void DefineServices(IServiceCollection services)
        {
            // Register services specific to user endpoints, e.g.,
            // services.AddScoped<IUserRepository, UserRepository>();
        }
    }
}
