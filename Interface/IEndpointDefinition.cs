namespace MinimalAPIsOrganization.Interface
{
    // Interfaces/IEndpointDefinition.cs
    public interface IEndpointDefinition
    {
        void DefineEndpoints(IEndpointRouteBuilder app);
        void DefineServices(IServiceCollection services); // Optional: for endpoint-specific DI
    }
}
