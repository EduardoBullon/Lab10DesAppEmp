using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lab10.Models;

namespace Lab10.Data
{
    public class Lab10Context : DbContext
    {
        public Lab10Context (DbContextOptions<Lab10Context> options)
            : base(options)
        {
        }

        public DbSet<Lab10.Models.Invoice> Invoice { get; set; } = default!;
    }
}
