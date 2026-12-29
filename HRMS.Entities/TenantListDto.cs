namespace HRMS.Business.DTOs.Tenant
{
    public class TenantListDto
    {
        public int TenantId { get; set; }

        public string TenantCode { get; set; }

        public string CompanyName { get; set; }

        public string ContactPerson { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public int  Draw { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }
    }
}
