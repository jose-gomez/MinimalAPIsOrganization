namespace MinimalAPIsOrganization.Endpoints
{
    public static class UserEndpointsWithExtensionMethods
    {
        public static void MapUserEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/users", () => Results.Ok(new List<string> { "Alice", "Bob" }));

            app.MapPost("/users", (string name) =>
            {
                // Imagine saving the user here
                return Results.Created($"/users/{name}", name);
            });
        }
    }
}
