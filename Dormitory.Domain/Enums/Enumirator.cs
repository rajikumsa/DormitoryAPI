namespace Dormitory.Domain.Data
{
    public class Enumirator
    {
        public enum Status
        {
            Active = 1,
            Inactive = 2,
            Delete = 3,
            Occupied = 4,
        }

        public enum Gender
        {
            Male = 1,
            Female = 2,
          
        }

        public enum Seniority
        {
            First = 1,
            Second = 2,
            Third = 3,
            Fourth = 4,
            Fifth = 5,
        }

        public enum RecordStatus
        {
            Active = 1,
            Inactive = 2,
            Deleted = 3,
        }

        public enum UserRole
        {
            Admin = 1,
            Manager = 2,
            User = 3
        }
    }
}
