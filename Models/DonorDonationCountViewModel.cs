using Microsoft.AspNetCore.Mvc;

namespace BloodBankManagement.Models
{
    public class DonorDonationCountViewModel
    {
        public int DonorId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string BloodGroup { get; set; } = string.Empty;

        public int TotalDonations { get; set; }
    }
}
