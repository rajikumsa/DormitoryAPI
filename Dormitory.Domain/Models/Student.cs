using System.ComponentModel.DataAnnotations;
using Dormitory.Domain.Audit;
using Dormitory.Domain.Data;
using static Dormitory.Domain.Data.Enumirator;
namespace Dormitory.Domain.Models
{
    public class Student : AuditLog
    {
        [Key]
        public string StudentId { get; set; } 
        public string Name { get; set; }
        public Gender Gender { get; set; }
        public Seniority Seniority { get; set; }
        public int yearofentrance { get; set; }
        public string Department { get; set; }
     
    } 
}
