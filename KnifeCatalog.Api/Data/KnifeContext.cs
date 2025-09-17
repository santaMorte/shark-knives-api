using KnifeCatalog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KnifeCatalog.Api.Data
{
    public class KnifeContext : DbContext
    {
        public KnifeContext(DbContextOptions<KnifeContext> options) : base(options) { }

        public DbSet<Knife> Knives => Set<Knife>();
    }
}
