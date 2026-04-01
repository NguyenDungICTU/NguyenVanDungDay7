using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NguyenVanDungDay7.Models;

namespace NguyenVanDungDay7.Data
{
    public class NguyenVanDungDay7Context : DbContext
    {
        public NguyenVanDungDay7Context (DbContextOptions<NguyenVanDungDay7Context> options)
            : base(options)
        {
        }

        public DbSet<NguyenVanDungDay7.Models.Category> Category { get; set; } = default!;
        public DbSet<NguyenVanDungDay7.Models.Product> Product { get; set; } = default!;
    }
}
