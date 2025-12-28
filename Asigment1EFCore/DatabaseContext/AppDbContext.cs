using Asigment1EFCore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.DatabaseContext
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =.;Database =ITI_Airline;Trusted_Connection = true;TrustServerCertificate = true");
        }

        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Aircraft_Routes> aircraft_Routes   { get; set; }

        public DbSet<Airline> Airline { get; set; }

        public DbSet<Airline_Phones> airline_Phones { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Course_Instructor> course_Instructors { get; set; }

        public DbSet<Departments> Departments { get; set; }

        public DbSet<Emp_Qualifications> Emp_Qualifications { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Instructor> Instructors { get; set; }
        
        public DbSet<Route> Route { get; set; }

        public DbSet<Stud_Course> Stud_Courses { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Topics> Topics { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        //Put Composite Key by Fluent Api
       protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Airline_Phones>().HasKey(ap => new { ap.AL_Id, ap.Phones });

            modelBuilder.Entity<Aircraft_Routes>().HasKey(ar => new { ar.AC_Id, ar.Route_Id });

            modelBuilder.Entity<Course_Instructor>().HasKey(ci => new { ci.Course_Id, ci.Inst_Id });

            modelBuilder.Entity<Stud_Course>().HasKey(sc => new { sc.Stud_Id, sc.Course_Id });

            modelBuilder.Entity<Emp_Qualifications>().HasKey(eq => new { eq.Emp_Id, eq.Qualifications });
        }





    }
}
