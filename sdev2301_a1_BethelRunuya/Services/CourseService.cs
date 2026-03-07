using sdev2301_a1_BethelRunuya.Data;
using sdev2301_a1_BethelRunuya.Entities;

namespace sdev2301_a1_BethelRunuya.Services
{
    public class CourseService
    {
        private readonly AppDbContext _db;

        public CourseService(AppDbContext db)
        {
            _db = db;
        }

        public bool AddCourse(string code, string name, int credits)
        {
            if (credits < 0) return false;

            bool exists = _db.Courses.Any(c => c.Code == code);
            if (exists) return false;

            var course = new Course
            {
                Code = code,
                Name = name,
                Credits = credits
            };

            _db.Courses.Add(course);
            _db.SaveChanges();
            return true;
        }

        public List<Course> GetAllCourses()
        {
            return _db.Courses.ToList();
        }

        public List<(Course Course, int Count)> GetEnrollmentCounts()
        {
            var result = new List<(Course, int)>();

            var courses = _db.Courses.ToList();

            foreach (var c in courses)
            {
                int count = _db.Students
                    .Where(s => s.Courses.Any(course => course.Id == c.Id))
                    .Count();

                result.Add((c, count));
            }

            return result;
        }
    }
}