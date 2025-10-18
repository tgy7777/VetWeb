using Microsoft.EntityFrameworkCore;
using Vet.Models;

namespace Vet.Data
{
    public class VetContext : DbContext
    {
        public VetContext(DbContextOptions<VetContext> options) : base(options) { }

        public DbSet<Mama> Mamalar { get; set; } // Mama tablosu
    }
}