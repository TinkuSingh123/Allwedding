using Carter;
using Mapster;
using MediatR;
using Vendor.Vendors.CreateVendors;

namespace Vendor.Vendors.GetVendors
{
    public record GetVendorResults(IEnumerable<Vendor.Models.Vendors> Vendors);
    public class GetVendorEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/Vendors", async (ISender sender) =>
            {
           
                var result = await sender.Send(new GetVendorQuery());
                var response = result.Adapt<GetVendorResults>();
                return Results.Ok(response);
            }).WithName("GetVendor")
            .Produces<GetVendorResults>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get vendors")
            .WithDescription("Get vendors");
        }
    }
}
