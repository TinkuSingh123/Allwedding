namespace Vendor.Models
{
    public class Vendors
    {

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string AboutUs { get; set; }
        public string AlternamePhoneNo { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public int CountryId { get; set; }
        public int Stateid { get; set; }
        public int CityId { get; set; }
        public int DistrictId { get; set; }
        public int ZipCode { get; set; }
        public string LogoImage { get; set; }
    }

}