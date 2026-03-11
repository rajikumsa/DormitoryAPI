using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Dormitory.Domain.Models;
using System.Collections.Generic;
using System.Collections;

namespace Dormitory.Domain.Data
{
    public class DormitoryContext : IdentityDbContext<AppUser>
    {
        public DormitoryContext(DbContextOptions<DormitoryContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<BlockRoom> BlockRooms { get; set; }
        public DbSet<BlockAssignment> BlockAssignments { get; set; }
        public DbSet<RoomAssignment> RoomAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Name = "User",
                    NormalizedName = "USER"
                },
            };
            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}