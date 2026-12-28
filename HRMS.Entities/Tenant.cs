using System.ComponentModel.DataAnnotations;

namespace HRMS.Entities
{
    public class Tenant
    {
        public long TenantId { get; set; }

        // Company Information
        public string TenantCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "The Company Name field is required.")]
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyShortName { get; set; }
        
        [Required(ErrorMessage = "The Contact Person field is required.")]
        public string ContactPerson { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Website { get; set; }

        // Address Information
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Pincode { get; set; }

        // Business Information
        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }
        public string? CINNumber { get; set; }

        // Company Settings
        public string? LogoPath { get; set; }
        public string TimeZone { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;

        // Subscription Information
        public long? SubscriptionPlanId { get; set; }
        public DateTime? SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }

        // Status
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        // Audit Information
        public DateTime CreatedDate { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long? ModifiedBy { get; set; }
    }
}
