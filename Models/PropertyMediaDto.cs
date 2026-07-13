namespace Properties_MediaProperties_API.Models;

public class PropertyMediaDto
{
    public int MediaId { get; set; }

    public string ListingKey { get; set; } = string.Empty;
    public string? ListingId { get; set; }

    public string? MediaKey { get; set; }
    public string? MediaCategory { get; set; }
    public string? MediaUrl { get; set; }
    public string? MimeType { get; set; }

    public int? MediaOrder { get; set; }
    public string? ShortDescription { get; set; }
    public string? Permission { get; set; }

    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; }

    public DateTime? ModificationTimestamp { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
