using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace Poultry
{
    public class PoultryContext : DbContext
    {
        public PoultryContext() : base("name=PoultryContext") { }

        public DbSet<Chicken> Chickens { get; set; }
        public DbSet<EggProduction> EggProductions { get; set; }
        public DbSet<FeedStock> FeedStocks { get; set; }
        public DbSet<Sales> Sales { get; set; }
    }
}