using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BloodBankManagement.Models;

public partial class BloodBankDBContext : DbContext
{
    public BloodBankDBContext()
    {
    }

    public BloodBankDBContext(DbContextOptions<BloodBankDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Donation> Donations { get; set; }

    public virtual DbSet<Donor> Donors { get; set; }

 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Donation>(entity =>
        {
            entity.HasKey(e => e.DonationId).HasName("PK__Donation__C5082EFBDC51956E");

            entity.HasOne(d => d.Donor).WithMany(p => p.Donations).HasConstraintName("FK_Donation_Donor");
        });

        modelBuilder.Entity<Donor>(entity =>
        {
            entity.HasKey(e => e.DonorId).HasName("PK__Donor__052E3F787F8573B6");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
