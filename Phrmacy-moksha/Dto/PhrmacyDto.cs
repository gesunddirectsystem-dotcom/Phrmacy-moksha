namespace Pharmacy_management_system.Dto
{
    // Response بعد إنشاء/تحديث صيدلية
    public class PharmacyResponseDto
    {
        public long Id { get; set; }
        public string PharmacyName { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public bool IsApiActive { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? LogoUrl { get; set; }
    }

    // DTO لإنشاء صيدلية جديدة
    public class PharmacyCreateDto
    {
        public string PharmacyName { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string? WebsiteUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    // DTO لتحديث صيدلية
    public class PharmacyUpdateDto
    {
        public string PharmacyName { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string? WebsiteUrl { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    // DTO لتغيير حالة API
    public class PharmacyToggleApiDto
    {
        public bool IsApiActive { get; set; }
    }

    // DTO لتوليد API Key (سيتم توليده مرة واحدة فقط)
    public class PharmacyGenerateApiKeyDto
    {
        // فارغ لأنه يتم توليد API Key تلقائياً إذا لم يكن موجود
    }
}

public class PharmacistSignUpDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string PhoneNumber { get; set; }
    public string ApiKey { get; set; }
}

public class PharmacistLoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class PharmacistActivationDto
{
    public string Email { get; set; }
    public string ActivationCode { get; set; }
}

public class PharmacistResetPasswordDto
{
    public string Email { get; set; }
    public string NewPassword { get; set; }
}


///////////////////////////////////////////////////////////
// DELIVERY DTOs
///////////////////////////////////////////////////////////
public class DeliveryResetPasswordRequestDto
{
    public string Email { get; set; }
}

public class DeliveryResetPasswordVerifyDto
{
    public string Email { get; set; }
    public string VerificationCode { get; set; }
    public string NewPassword { get; set; }
}
public class DeliverySignUpDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string PhoneNumber { get; set; }
    public string PharmacyApiKey { get; set; }
}

public class DeliveryLoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class DeliveryActivationDto
{
    public string Email { get; set; }
    public string ActivationCode { get; set; }
}

public class DeliveryResetPasswordDto
{
    public string Email { get; set; }
    public string NewPassword { get; set; }
}



// طلب كود إعادة تعيين الباسورد
public class PharmacistResetPasswordRequestDto
{
    public string Email { get; set; }
}
public class StaffDto
{
    public long Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty; // Pharmacist or Delivery
}

// التحقق من الكود وتغيير الباسورد
public class PharmacistResetPasswordVerifyDto
{
    public string Email { get; set; }
    public string VerificationCode { get; set; }
    public string NewPassword { get; set; }
}
