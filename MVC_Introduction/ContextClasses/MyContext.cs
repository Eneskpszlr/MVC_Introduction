using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Models.Entities;
using System;

namespace MVC_Introduction.ContextClasses
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> opt) : base(opt)
        {

        }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { ID = 1, CategoryName = "Elektronik" },
                new Category { ID = 2, CategoryName = "Giyim" },
                new Category { ID = 3, CategoryName = "Araç"}
            );
        }
    }
}
