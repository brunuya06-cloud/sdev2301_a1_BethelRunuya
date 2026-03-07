using Microsoft.EntityFrameworkCore;
using sdev2301_a1_BethelRunuya.Data;
using sdev2301_a1_BethelRunuya.Services;

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlite("Data Source=school.db")
    .Options;

var db = new AppDbContext(options);

var studentService = new StudentService(db);
var courseService = new CourseService(db);
var enrollmentService = new EnrollmentService(db);

bool running = true;

while (true)
{
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. List Students");
    Console.WriteLine("3. Add Course");
    Console.WriteLine("4. List Courses");
    Console.WriteLine("5. Enroll Student in Course");
    Console.WriteLine("6. Drop Student from Course");
    Console.WriteLine("7. List Students in a Course");
    Console.WriteLine("8. Course Enrollment Counts");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Full Name: ");
            string name = Console.ReadLine();
            Console.Write("Enrollment Date: ");
            string date = Console.ReadLine();
            studentService.AddStudent(name, date);
            Console.WriteLine("Student added.");
            break;
        case "2":
            var students = studentService.GetAllStudents();
            foreach (var s in students)
                Console.WriteLine($"{s.Id} - {s.FullName} ({s.EnrollmentDate})");
            break;

        case "3":
            Console.Write("Course Code: ");
            string courseCode = Console.ReadLine();
            Console.Write("Course Name: ");
            string courseName = Console.ReadLine();
            Console.Write("Credits: ");
            int credits = int.Parse(Console.ReadLine());
            if (courseService.AddCourse(courseCode, courseName, credits))
                Console.WriteLine("Course added.");
            else
                Console.WriteLine("Course code already exists.");
            break;

        case "4":
            var courses = courseService.GetAllCourses();
            foreach (var c in courses)
                Console.WriteLine($"{c.Id} - {c.Code} {c.Name} ({c.Credits})");
            break;

        case "5":
            Console.Write("Student ID: ");
            int studentId = int.Parse(Console.ReadLine());
            Console.Write("Course ID: ");
            int courseId = int.Parse(Console.ReadLine());
            if (enrollmentService.EnrollStudent(studentId, courseId))
                Console.WriteLine("Enrolled.");
            else
                Console.WriteLine("Could'nt enroll.");
            break;

        case "6":
            Console.Write("Student ID: ");
            int dropStudentId = int.Parse(Console.ReadLine());
            Console.Write("Course ID: ");
            int dropCourseId = int.Parse(Console.ReadLine());
            if (enrollmentService.DropStudent(dropStudentId, dropCourseId))
                Console.WriteLine("Dropped.");
            else
                Console.WriteLine("Couldn't drop.");
            break;

        case "7":
            Console.Write("Course ID: ");
            int listCourseId = int.Parse(Console.ReadLine());
            var list = enrollmentService.GetStudentsInCourse(listCourseId);
            foreach (var s in list)
                Console.WriteLine($"{s.Id} - {s.FullName}");
            break;
        case "8":
            var counts = courseService.GetEnrollmentCounts();
            foreach (var item in counts)
                Console.WriteLine($"{item.Course.Code} - {item.Course.Name}: {item.Count}");
            break;
        default:
            Console.WriteLine("Invalid choice.");
            break;




    }
}