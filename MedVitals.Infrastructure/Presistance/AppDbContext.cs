using MedVitals.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace MedVitals.Infrastructure.Presistance
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<VitalLog> VitalLogs { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Rename tables to match specifications and avoid reserved words
            builder.Entity<AppUser>().ToTable("App_User");
            builder.Entity<VitalLog>().ToTable("App_VitalLog");
            builder.Entity<Doctor>().ToTable("App_Doctor");
            builder.Entity<Patient>().ToTable("App_Patient");
            builder.Entity<Appointment>().ToTable("App_Appointment");

            // Configure AppUser -> VitalLog relationship (Cascade Delete)
            builder.Entity<VitalLog>()
                .HasOne(v => v.User)
                .WithMany(u => u.VitalLogs)
                .HasForeignKey(v => v.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Doctor -> AppUser relationship
            builder.Entity<Doctor>()
                .HasOne(d => d.AppUser)
                .WithMany()
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Patient -> AppUser relationship
            builder.Entity<Patient>()
                .HasOne(p => p.AppUser)
                .WithMany()
                .HasForeignKey(p => p.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Appointment -> Patient and Appointment -> Doctor relationships (Restrict Delete)
            builder.Entity<Appointment>(entity =>
            {
                entity.HasOne(a => a.Patient)
                      .WithMany(p => p.Appointments)
                      .HasForeignKey(a => a.PatientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Doctor)
                      .WithMany(d => d.Appointments)
                      .HasForeignKey(a => a.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
