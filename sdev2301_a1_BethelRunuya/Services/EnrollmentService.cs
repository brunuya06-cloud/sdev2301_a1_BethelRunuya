using Microsoft.EntityFrameworkCore;
using sdev2301_a1_BethelRunuya.Data;
using sdev2301_a1_BethelRunuya.Entities;

namespace sdev2301_a1_BethelRunuya.Services
{
    public class EnrollmentService
    {
        private readonly AppDbContext _db;
        public EnrollmentService(AppDbContext db)
        {
            _db = db;
        }
        public bool EnrollStudent(int studentId, int courseId)
        {
            var student = _db.Students.Include(s => s.Courses).FirstOrDefault(s => s.Id == studentId);
            var course = _db.Courses.FirstOrDefault(c => c.Id == courseId);
            if (student == null || course == null)
                return false;
            if (student.Courses.Any(c => c.Id == courseId))
                return false;
            student.Courses.Add(course);
            _db.SaveChanges();
            return true;
        }
        public bool DropStudent(int studentId, int courseId)
        {
            var student = _db.Students.Include(s => s.Courses).FirstOrDefault(s => s.Id == studentId);
            if (student == null)
                return false;
            var course = student.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course == null)
                return false;
            student.Courses.Remove(course);
            _db.SaveChanges();
            return true;
        }
        public List<Student> GetStudentsInCourse(int courseId)
        {
            return _db.Courses
                .Where(c => c.Id == courseId)
                .SelectMany(c => c.Students)
                .OrderBy(s => s.FullName)
                .ToList();
        }
    }
}
