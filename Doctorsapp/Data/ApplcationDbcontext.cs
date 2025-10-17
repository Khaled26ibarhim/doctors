
using Doctorsapp.Models;
using Microsoft.EntityFrameworkCore;

namespace Doctorsapp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<patientbooking> patientbookings { get; set; }
    }
}
