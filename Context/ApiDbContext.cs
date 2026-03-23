using hospital_application.Models;
using Microsoft.EntityFrameworkCore;

namespace hospital_application.Context
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }

        public DbSet<Patient> Pacientes { get; set; }

    }
}
