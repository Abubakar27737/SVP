using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using PIA_Model.Helper;
using PIA_Model.Models;

namespace PIA_Model.Contexts
{
    public class PIADbContext : IdentityDbContext<
                                        PIAUser, PIARole, string,
                                        PIAUserClaim, PIAUserRole, PIAUserLogin,
                                        PIARoleClaim, PIAUserToken>
    {
        public PIADbContext(DbContextOptions<PIADbContext> options)
            : base(options)
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer(
        //        @"Server=160.153.246.102;Database=TRMS-Validator-DB;Trusted_Connection=True;integrated security=false;user id=coscotex;password=Kim923469!;MultipleActiveResultSets=true", options => options.EnableRetryOnFailure());
        //    }
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            DbContextHelper.IsActiveAutomaticBuilder(modelBuilder);

            modelBuilder.HasDefaultSchema("PIA");

            modelBuilder.Entity<PIAUser>(b =>
            {
                // Each User can have many UserClaims
                b.HasMany(e => e.Claims)
                .WithOne(e => e.User)
                .HasForeignKey(uc => uc.UserId)
                .IsRequired();

                // Each User can have many UserLogins
                b.HasMany(e => e.Logins)
                .WithOne(e => e.User)
                .HasForeignKey(ul => ul.UserId)
                .IsRequired();

                // Each User can have many UserTokens
                b.HasMany(e => e.Tokens)
                .WithOne(e => e.User)
                .HasForeignKey(ut => ut.UserId)
                .IsRequired();

                // Each User can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                .WithOne(e => e.User)
                .HasForeignKey(ur => ur.UserId)
                .IsRequired();
            });

            modelBuilder.Entity<PIARole>(b =>
            {
                // Each Role can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                .WithOne(e => e.Role)
                .HasForeignKey(ur => ur.RoleId)
                .IsRequired();

                // Each Role can have many associated RoleClaims
                b.HasMany(e => e.RoleClaims)
                .WithOne(e => e.Role)
                .HasForeignKey(rc => rc.RoleId)
                .IsRequired();
            });
        }

        public DbSet<PIAPermission> PIAPermission { get; set; }
        public DbSet<PIARolePermission> PIARolePermission { get; set; }
        public DbSet<PIAWorkFlow> PIAWorkFlow { get; set; }
        public DbSet<ProcessFlow> ProcessFlow { get; set; }
        public DbSet<ApplicationVariable> ApplicationVariable { get; set; }
        public DbSet<AuditTrail> AuditTrail { get; set; }
        public DbSet<Institution> Institution { get; set; }
        public DbSet<InstitutionType> InstitutionType { get; set; }
        public DbSet<RFIDetails> RFIDetails { get; set; }
        public DbSet<CargoType> CargoType { get; set; }
        public DbSet<CargoTypeRegulator> CargoTypeRegulator { get; set; }
        public DbSet<InspectionAttachment> InspectionAttachment { get; set; }
        public DbSet<InspectionAttachmentType> InspectionAttachmentType { get; set; }
        public DbSet<Terminal> Terminal { get; set; }
        public DbSet<Regulator> Regulator { get; set; }
        public DbSet<RegulatorCertificateVerification> RegulatorCertificateVerification { get; set; }
        public DbSet<WorkflowCommunication> WorkflowCommunication { get; set; }
        public DbSet<Cargo> Cargo { get; set; }
        public DbSet<Shipment> Shipment { get; set; }
        public DbSet<QualityGrade> QualityGrade { get; set; }
        public DbSet<ActualCargoQuantity> ActualCargoQuantity { get; set; }
        public DbSet<Container> Container { get; set; }
        public DbSet<ContainerType> ContainerType { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<ShippingLine> ShippingLine { get; set; }
        public DbSet<TRMSRejectionReason> TRMSRejectionReason { get; set; }
        public DbSet<FxAttachment> FxAttachment { get; set; }
        public DbSet<FxAttachmentType> FxAttachmentType { get; set; }
        public DbSet<FxRequest> FxRequest { get; set; }
        public DbSet<FxWorkflowCommunication> FxWorkflowCommunication { get; set; }
        public DbSet<FxCurrency> FxCurrency { get; set; }
        public DbSet<FxCurrencyHistory> FxCurrencyHistory { get; set; }

    }

    public class PIADbContextFactory : IDesignTimeDbContextFactory<PIADbContext>
    {
        public PIADbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PIADbContext>();
            optionsBuilder.UseSqlServer(
                @"Server=ITDDLTP24519\SQLEXPRESS;Database=PIA_Portal;Trusted_Connection=True;integrated security=false;user id=piauser;password=piauser;MultipleActiveResultSets=true", options => options.EnableRetryOnFailure());

            return new PIADbContext(optionsBuilder.Options);
        }
    }
}
