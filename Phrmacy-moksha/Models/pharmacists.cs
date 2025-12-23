using Pharmacy_management_system.Models;

public class Pharmacist
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string PhoneNumber { get; set; }

    public long PharmacyId { get; set; }

    public string Status { get; set; } // Pending, Active, Rejected
    public string ActivationCode { get; set; }
    public bool IsActivated { get; set; }

    public string? Token { get; set; }
    public Pharmacy? Pharmacy { get; set; }
}
