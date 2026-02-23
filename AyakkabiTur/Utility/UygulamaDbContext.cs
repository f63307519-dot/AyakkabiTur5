using AyakkabiTur.Models;
using Microsoft.EntityFrameworkCore;

namespace AyakkabiTur.Utility
{
    public class UygulamaDbContext : DbContext
    {


        public UygulamaDbContext(DbContextOptions <UygulamaDbContext> options) : base(options) { }

        public DbSet<AyakkabiTuru>AyakkabiTurleri { get; set; }
    }
}
