namespace InstituteManagement.Domain.Entities;

public class ManagedFile
{
    public Guid ManagedFileId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public string OwnerUserId { get; set; } = string.Empty;
    public string UploadedByUserId { get; set; } = string.Empty;
    public string UploadedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public ICollection<ManagedFileVersion> Versions { get; set; } = new List<ManagedFileVersion>();
}

public class ManagedFileVersion
{
    public Guid ManagedFileVersionId { get; set; }
    public Guid ManagedFileId { get; set; }
    public int VersionNumber { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoragePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public long SizeBytes { get; set; }
    public string Sha256 { get; set; } = string.Empty;
    public string UploadedByUserId { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public ManagedFile? File { get; set; }
}

public class OtherRevenueCategory
{
    public int OtherRevenueCategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<OtherRevenueTransaction> Transactions { get; set; } = new List<OtherRevenueTransaction>();
}

public class OtherRevenueTransaction
{
    public int OtherRevenueTransactionId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int CategoryId { get; set; }
    public DateOnly TransactionDate { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string? PayerName { get; set; }
    public string? ReferenceNumber { get; set; }
    public string Status { get; set; } = "Paid";
    public string? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public OtherRevenueCategory? Category { get; set; }
}
