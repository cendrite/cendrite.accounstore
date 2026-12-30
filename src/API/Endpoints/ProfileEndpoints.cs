using API.Common;
using API.Requests;
using Application.Features.Profile.Queries.Get;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints;

internal sealed class ProfileEndpoints : IEndpoint
{
    public void MapRoutes(IEndpointRouteBuilder routeBuilder)
    {
        var group = routeBuilder.MapGroup("api/profile")
            .WithTags("Profile");

        group.MapPost("/", async ([FromBody] SaveProfileRequest req, ISender sender, HttpContext ctx) =>
            {
                var result = await sender.Send(req.MapToCommand(ctx.User.GetUserId(), ctx.User.GetDeviceId()));
                return result.Success ? Results.Ok() : result.ToProblemDetails();
            })
            .RequireAuthorization()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapGet("/{version}", async (string version, [FromHeader(Name = "If-None-Match")] string? ifNoneMatch, ISender sender, HttpContext ctx) =>
            {
                var result = await sender.Send(new GetProfileQuery(version, ifNoneMatch?.Trim('"')));
                if (!result.Success)
                    return result.ToProblemDetails();

                var profile = result.RequiredValue;
                ctx.Response.Headers.ETag = $"\"{profile.ContentTag}\"";
                return profile.Content is null ? Results.StatusCode(StatusCodes.Status304NotModified) : Results.Ok(profile.Content);
            })
            .Produces<ProfileContentDto>()
            .Produces(StatusCodes.Status304NotModified)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
