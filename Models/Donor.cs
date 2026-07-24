using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BloodBankManagement.Models;

[Table("Donor")]
public partial class Donor
{
    [Key]
    public int DonorId { get; set; }

    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string BloodGroup { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string ContactNo { get; set; } = null!;

    [StringLength(60)]
    public string City { get; set; } = null!;

    public DateOnly? LastDonationDate { get; set; }

    [InverseProperty("Donor")]
    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
