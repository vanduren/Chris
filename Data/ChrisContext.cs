using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Chris.Models;

namespace Chris.Data
{
    public class ChrisContext : DbContext
    {
        public ChrisContext (DbContextOptions<ChrisContext> options)
            : base(options)
        {
        }

        public DbSet<Chris.Models.Category> Category { get; set; } = default!;
        public DbSet<Chris.Models.Product> Product { get; set; } = default!;
    }
}
