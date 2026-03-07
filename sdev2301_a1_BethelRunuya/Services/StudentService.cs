using sdev2301_a1_BethelRunuya.Data;
using System;
using System.Collections.Generic;
using System.Text;


namespace sdev2301_a1_BethelRunuya.Services
{
    public class StudentService
    {
        private readonly AppDbContext _db;
        public StudentService(AppDbContext db)
        {
            _db = db;
        }
        public void AddStudent(string fullName, string enrollmentDate)
        {
            var student = new Student
            {
                FullName = fullName,
                EnrollmentDate = enrollmentDate
            };

            _db.Students.Add(student);
            _db.SaveChanges();
        }

        public List<Student> GetAllStudents()
        {
            return _db.Students.ToList();
        }
    }
}
