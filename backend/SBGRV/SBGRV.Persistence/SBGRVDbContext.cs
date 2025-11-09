using AutoMapper.Features;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SBGRV.Domain;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using static System.Formats.Asn1.AsnWriter;

namespace SBGRV.Persistence
{
    public class SBGRVDbContext: AuditableDbContext
    {
        public SBGRVDbContext(DbContextOptions<SBGRVDbContext> options, IHttpContextAccessor httpContextAccessor)
           : base(options, httpContextAccessor)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AspNetUserRoles>()
           .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<AspNetUsers>(entity =>
            {

               
               
            });
            modelBuilder.Entity<BloodGroup>(entity =>
            {

            });
            modelBuilder.Entity<BusinessLine>(entity =>
            {

            });
       
            // Executive-Party one-to-many relationship
            modelBuilder.Entity<Party>()
                .HasOne(p => p.Executive)
                .WithMany(e => e.Parties)
                .HasForeignKey(p => p.ExecutiveId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TourInfo>()
                   .HasKey(t => t.TourId);


            modelBuilder.Entity<PartyBalanceRecovery>(entity =>
            {
                entity.HasKey(t => t.CollectionId);


                entity.Property(e => e.CollectionAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Latitude).HasColumnType("decimal(18,6)");
                entity.Property(e => e.Longitude).HasColumnType("decimal(18,6)");

            });



            modelBuilder.Entity<CollectionOutstandingBalance>(entity =>
            {
                // Define primary key
                entity.HasKey(c => c.Id);

                // Relationship with Party
                entity.HasOne(c => c.Party)
                      .WithMany(p => p.CollectionOutstandingBalances)
                      .HasForeignKey(c => c.PartyId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship with Executive
                entity.HasOne(c => c.Executive)
                      .WithMany(e => e.CollectionOutstandingBalances)
                      .HasForeignKey(c => c.ExecutiveId)
                      .OnDelete(DeleteBehavior.Restrict);


                entity.Property(e => e.A4DueAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.BalanceAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.DifferenceAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.DisputeAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.HygieneDueAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.OutStandingAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SAPOutStandingBalance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TissueDueAmount).HasColumnType("decimal(18,2)");

            });

            modelBuilder.Entity<Division>(entity =>
            {
                // Define primary key
                entity.HasKey(c => c.Id);

                
            });
            modelBuilder.Entity<District>(entity =>
            {
                // Define primary key
                entity.HasKey(d => d.Id);

                // Define relationship with Division
                entity.HasOne(d => d.Division)
                      .WithMany(div => div.Districts)
                      .HasForeignKey(d => d.Division_Id)
                      .OnDelete(DeleteBehavior.Restrict);
            
            });

            modelBuilder.Entity<Thana>(entity =>
            {
                // Define primary key
                entity.HasKey(d => d.Id);

                // Define relationship with Division
                entity.HasOne(d => d.District)
                      .WithMany(div => div.Districts)
                      .HasForeignKey(d => d.District_Id)
                      .OnDelete(DeleteBehavior.Restrict);

            });
            modelBuilder.Entity<ComfirmLatitudeLongitude>(entity =>
            {               // Define primary key
                entity.HasKey(d => d.Id);

                entity.Property(e => e.Latitude).HasColumnType("decimal(18,6)");
                entity.Property(e => e.Longitude).HasColumnType("decimal(18,6)");

            });

            modelBuilder.Entity<AuditRecord>(entity =>
            {
                entity.HasKey(e => e.RecordId); // define PK
                entity.Property(e => e.CreateDate).HasDefaultValueSql("GETDATE()");
            });

            // Configure PartyBalanceDetail entity
            modelBuilder.Entity<PartyBalanceDetail>(entity =>
            {
                entity.HasKey(e => e.PartyBalanceDetailId);

                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SAPBalance).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<PartyBalanceHistory>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SAPBalance).HasColumnType("decimal(18,2)");
            });

        }
        public virtual DbSet<AspNetUserRoles> AspNetUserRoles { get; set; } = null!;
        public virtual DbSet<AspNetUsers> AspNetUsers { get; set; } = null!;
        public virtual DbSet<AspNetRoles> AspNetRoles { get; set; } = null!;
        public virtual DbSet<BloodGroup> BloodGroups { get; set; } = null!;
        public virtual DbSet<BusinessLine> BusinessLines { get; set; } = null!;
        public virtual DbSet<Party> Parties { get; set; } = null!;
        public virtual DbSet<Executive> Executives { get; set; } = null!;
        public virtual DbSet<TourInfo> TourInfos { get; set; } = null!;
        public virtual DbSet<PartyBalanceRecovery> PartyBalanceRecoveries { get; set; } = null!;

        public virtual DbSet<CollectionOutstandingBalance> CollectionOutstandingBalances { get; set; } = null!;

        public virtual DbSet<Division> Divisions { get; set; } = null!;
        public virtual DbSet<District> Districts { get; set; } = null!;
        public virtual DbSet<Thana> Thanas { get; set; } = null!;

        public virtual DbSet<ComfirmLatitudeLongitude> ComfirmLatitudeLongitudes { get; set; } = null!;
        public virtual DbSet<PartyBalanceDetail> PartyBalanceDetails { get; set; } = null!;
        public virtual DbSet<PartyBalance> PartyBalances { get; set; } = null!;
        public virtual DbSet<AuditRecord> AuditRecords { get; set; } = null!;
        public virtual DbSet<PartyBalanceHistory> PartyBalanceHistories { get; set; } = null!;

    }
}
