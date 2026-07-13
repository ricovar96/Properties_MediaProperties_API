using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties_MediaProperties_API.Entities
{
    public class Property
    {
        public int PropertyId { get; set; }

        public string ListingKey { get; set; } = string.Empty;
        public string? ListingId { get; set; }

        public string? StandardStatus { get; set; }
        public string? MlsStatus { get; set; }

        public string? PropertyType { get; set; }
        public string? PropertySubType { get; set; }

        public decimal? ListPrice { get; set; }
        public decimal? OriginalListPrice { get; set; }

        public int? BedroomsTotal { get; set; }
        public decimal? BathroomsTotal { get; set; }
        public int? BathroomsFull { get; set; }
        public int? BathroomsHalf { get; set; }

        public decimal? LivingArea { get; set; }
        public decimal? LotSizeSquareFeet { get; set; }
        public int? YearBuilt { get; set; }

        public string? UnparsedAddress { get; set; }
        public string? City { get; set; }
        public string? StateOrProvince { get; set; }
        public string? PostalCode { get; set; }
        public string? CountyOrParish { get; set; }
        public string? SubdivisionName { get; set; }

        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        public string? PublicRemarks { get; set; }

        public int? PhotosCount { get; set; }
        public string? PrimaryPhotoUrl { get; set; }

        public DateTime? OnMarketDate { get; set; }
        public DateTime? ListingContractDate { get; set; }
        public DateTime? ModificationTimestamp { get; set; }
        public DateTime? PhotosChangeTimestamp { get; set; }

        public bool IsActive { get; set; }
        public bool IsVisibleOnWebsite { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public ICollection<PropertyMedia> Media { get; set; } = new List<PropertyMedia>();
    }
}
