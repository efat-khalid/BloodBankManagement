using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BloodBankManagement.Models;

[Table("Donation")]
public partial class Donation
{
    [Key]
    public int DonationId { get; set; }

    public int DonorId { get; set; }

    public DateOnly DonationDate { get; set; }

    public int VolumeMl { get; set; }

    [StringLength(100)]
    public string CampName { get; set; } = null!;

    [ForeignKey("DonorId")]
    [InverseProperty("Donations")]
    public virtual Donor Donor { get; set; } = null!;
}
