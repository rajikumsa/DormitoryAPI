using System.ComponentModel.DataAnnotations;

namespace universityDormitoryAPI.Models
{
    public class Student
    {
       [Key] public string StudentID { get; set; }
        public string Name { get; set; }
        public string Year { get; set; }
    }
}
