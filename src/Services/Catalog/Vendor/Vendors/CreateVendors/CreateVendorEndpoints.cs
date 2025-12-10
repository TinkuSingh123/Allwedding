using BuildingBlocks.CQRS;
using Carter;
using Mapster;
using MediatR;

namespace Vendor.Vendors.CreateVendors
{
    public record CreateVendorRequest(string Name, string Email, string Phone, string AboutUs, string AlternamePhoneNo, string AddressLine1, string AddressLine2, int CountryId,
        int Stateid, int CityId, int DistrictId, int ZipCode, string LogoImage);
    public record CreateVendorResponse(Guid Guid);
    public class CreateVendorEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/Vendors", async (CreateVendorRequest request, ISender sender) =>
            {
                var command = request.Adapt<CreateVendorCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<CreateVendorResponse>();
                return Results.Created($"/Vendors/{response.Guid}", response);
            }).WithName("CreateVendor")
            .Produces<CreateVendorResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Create vendors")
            .WithDescription("Create vendors");
          
        }
    }
}
