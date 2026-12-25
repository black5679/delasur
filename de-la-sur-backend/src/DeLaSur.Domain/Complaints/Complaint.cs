using DeLaSur.Domain.ReferenceData;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Complaints;

public sealed class Complaint : AuditableEntity
{
    public string? Code { get; private set; }
    public string ConsumerName { get; private set; } = null!;
    public string DocumentType { get; private set; } = null!;
    public string DocumentNumber { get; private set; } = null!;
    public IdentityDocumentType? IdentityDocumentType { get; }
    public string Address { get; private set; } = null!;
    public string Phone { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public bool IsMinor { get; private set; }
    public string? RepresentativeName { get; private set; }
    public string? RepresentativeAddress { get; private set; }
    public string? RepresentativePhone { get; private set; }
    public string? RepresentativeEmail { get; private set; }
    public ComplaintGoodType GoodType { get; private set; }
    public string GoodDescription { get; private set; } = null!;
    public decimal? ClaimedAmount { get; private set; }
    public ComplaintType Type { get; private set; }
    public string Detail { get; private set; } = null!;
    public string Request { get; private set; } = null!;
    public string Status { get; private set; } = "Pending";
    public ComplaintStatus? ComplaintStatus { get; }
    public string? ProviderResponse { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    private Complaint() { }

    public Complaint(string consumerName, string documentType, string documentNumber, string address,
        string phone, string email, bool isMinor, string? representativeName, string? representativeAddress,
        string? representativePhone, string? representativeEmail, string goodType, string goodDescription,
        decimal? claimedAmount, string type, string detail, string request)
    {
        ConsumerName = consumerName.Trim();
        DocumentType = documentType.Trim().ToUpperInvariant();
        DocumentNumber = documentNumber.Trim();
        Address = address.Trim();
        Phone = phone.Trim();
        Email = email.Trim();
        IsMinor = isMinor;
        RepresentativeName = Normalize(representativeName);
        RepresentativeAddress = Normalize(representativeAddress);
        RepresentativePhone = Normalize(representativePhone);
        RepresentativeEmail = Normalize(representativeEmail);
        GoodType = Enum.Parse<ComplaintGoodType>(goodType.Trim(), true);
        GoodDescription = goodDescription.Trim();
        ClaimedAmount = claimedAmount;
        Type = Enum.Parse<ComplaintType>(type.Trim(), true);
        Detail = detail.Trim();
        Request = request.Trim();
        IsActive = true;
    }

    public void AssignCode() => Code = $"DLS-{CreatedAt:yyyy}-{Id:D9}";
    public void Respond(string response)
    {
        ProviderResponse = response.Trim();
        Status = "Answered";
        RespondedAt = DateTime.UtcNow;
    }
    public void ChangeStatus(string status) => Status = status.Trim();
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
