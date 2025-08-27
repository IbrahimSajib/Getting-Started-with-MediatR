using MediatRDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace MediatRDemo.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options) { }

        public DbSet<Item> Items { get; set; }
    }
}
