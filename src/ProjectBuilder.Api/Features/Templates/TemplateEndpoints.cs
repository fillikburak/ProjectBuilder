namespace ProjectBuilder.Api.Features.Templates;

public static class TemplateEndpoints
{
    public static IEndpointRouteBuilder MapTemplateEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/templates").WithTags("Templates");

        group.MapGet("/", ListTemplates.Handle).WithName("ListTemplates");
        group.MapGet("/{key}", GetTemplate.Handle).WithName("GetTemplate");

        return app;
    }
}
