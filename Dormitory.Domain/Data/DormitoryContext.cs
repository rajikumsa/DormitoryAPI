using Microsoft.EntityFrameworkCore;
using universityDormitoryAPI.Models;

namespace universityDormitoryAPI.Data
{
    public class DormitoryContext : DbContext
    {
        public DormitoryContext(DbContextOptions<DormitoryContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomAssignment> RoomAssignments { get; set; }
    }
}
