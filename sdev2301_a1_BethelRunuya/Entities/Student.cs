using System;
using System.Collections.Generic;
using System.Text;

namespace sdev2301_a1_BethelRunuya.Entities
{
    public class Student
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public DateTime EnrollmentDate { get; set; }

        public List<Course> Courses { get; set; } = new();
    }
}
