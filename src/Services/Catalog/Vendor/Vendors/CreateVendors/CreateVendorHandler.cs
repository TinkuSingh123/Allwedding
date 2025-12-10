using BuildingBlocks.CQRS;
using Marten;
using MediatR;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Input;
using Vendor.Models;


namespace Vendor.Vendors.CreateVendors
{
    public record CreateVendorCommand(string Name, string Email, string Phone, string AboutUs, string AlternamePhoneNo, string AddressLine1, string AddressLine2, int CountryId,
        int Stateid, int CityId, int DistrictId, int ZipCode, string LogoImage):ICommand<CreateVendorResult>;
    public record CreateVendorResult(Guid VendorGUID);
    internal class CreateVendorHandler(IDocumentSession session) : ICommandHandler<CreateVendorCommand, CreateVendorResult>
    {
        public async Task<CreateVendorResult> Handle(CreateVendorCommand command, CancellationToken cancellationToken)
        {
            var vendor = new Vendor.Models.Vendors
            {     
                
                Name = command.Name,
                Email = command.Email,
                Phone = command.Phone,
                AboutUs = command.AboutUs,
                AlternamePhoneNo = command.AlternamePhoneNo,
                AddressLine1 = command.AddressLine1,
                AddressLine2 = command.AddressLine2,
                CountryId = command.CountryId,
                CityId = command.CityId,
                Stateid = command.Stateid,
                DistrictId = command.DistrictId,
                ZipCode = command.ZipCode,
                LogoImage = command.LogoImage               
            };
            session.Store(vendor);
            await session.SaveChangesAsync(cancellationToken);
            return new CreateVendorResult(vendor.Id);
        }
    }
}
