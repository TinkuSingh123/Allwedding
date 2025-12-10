using BuildingBlocks.CQRS;
using Marten;
using Marten.Linq.QueryHandlers;
using System.Collections;

namespace Vendor.Vendors.GetVendors
{

    public record GetVendorQuery() : IQuery<GetVendorResult>;
    public record GetVendorResult(IEnumerable<Vendor.Models.Vendors> Vendors);
    public class GetVendorHandler(IDocumentSession session, ILogger<GetVendorHandler> logger) : IQueryHalndler<GetVendorQuery, GetVendorResult>
    {
        public async Task<GetVendorResult> Handle(GetVendorQuery request, CancellationToken cancellationToken)
        {
            var vendors = await session.Query<Vendor.Models.Vendors>().ToListAsync(cancellationToken);
            return new GetVendorResult(vendors);
        }
    }
}
