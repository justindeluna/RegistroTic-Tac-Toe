using Microsoft.EntityFrameworkCore;
using RegistroTic_Tac_Toe.Models;

namespace RegistroTic_Tac_Toe.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Jugadores> Jugadores { get; set; } = null!;
    }
}
