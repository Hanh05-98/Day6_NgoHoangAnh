using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Day6_NgoHoangAnh.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Day6_NgoHoangAnh.Data
{
    public class Day6_NgoHoangAnhContext : IdentityDbContext
    {
        public Day6_NgoHoangAnhContext (DbContextOptions<Day6_NgoHoangAnhContext> options)
            : base(options)
        {
        }

        public DbSet<Day6_NgoHoangAnh.Models.Product> Product { get; set; } = default!;
        public DbSet<Day6_NgoHoangAnh.Models.Product> Category { get; set; } = default!;

    }
}
