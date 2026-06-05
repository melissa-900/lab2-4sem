using Lab2.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Lab2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hospital>().HasData(
                new Hospital { Id = 1, Name = "КНП «Київська міська студентська поліклініка»", Address = "вул. Політехнічна, 25/29" },
                new Hospital { Id = 2, Name = "Філія №4, КНП «КДЦ» Святошинського району", Address = "вул. Академіка Булаховського, 26" }
            );

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, FullName = "Андрій Андрійович Андрієнко", Specialization = "Терапевт", HospitalId = 1 },
                new Doctor { Id = 2, FullName = "Мельник Анна Сергіївна", Specialization = "Хірург", HospitalId = 1 },
                new Doctor { Id = 3, FullName = "Петренко Василь Вадимович", Specialization = "Офтальмолог", HospitalId = 2 }
            );

            modelBuilder.Entity<Patient>().HasData(
                new Patient { Id = 1, FullName = "Рудь Мелісса Вадимівна" },
                new Patient { Id = 2, FullName = "Шевченко Олександр Григорович" }
            );

            modelBuilder.Entity<Hospital>().HasIndex(h => h.Name).IsUnique();
            modelBuilder.Entity<Doctor>().HasIndex(d => d.FullName).IsUnique();
            modelBuilder.Entity<Patient>().HasIndex(p => p.FullName).IsUnique();
        }
    }
}