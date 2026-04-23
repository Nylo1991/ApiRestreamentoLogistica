using ApiRestreamentoLogistica.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiRasteamentoLogistica.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Encomenda> encomendas { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
    }
}
