using Microsoft.EntityFrameworkCore;
using UrasAydin_sinav.Models;

namespace UrasAydin_sinav {
    public class KampusContext : DbContext {
        public KampusContext(DbContextOptions<KampusContext> options) : base(options) { }
        public DbSet<Etkinlik> Etkinlikler { get; set; }
    }
}
