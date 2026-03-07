using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using DBApp;
using DBApp.Models;
using DBApp.Serivces;
using SQLitePCL;
using System.ComponentModel;
using System.Runtime.CompilerServices;

DBProgram program = new DBProgram();
program.Run();

public class DBProgram
{

        private static string _dbPath = Path.Combine(
               AppDomain.CurrentDomain.BaseDirectory, "demo.db");

        private static DbContextOptions<AppDbContext> _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={_dbPath}").Options;

        private static AppDbContext _context = new AppDbContext(_options);

        private static CourseServices CourseServices = new CourseServices(_context);
        private static EnrollmentServices EnrollmentServices = new EnrollmentServices(_context);
        private static StudentServices StudentServices = new StudentServices(_context);

    public async void Run() {
        Console.WriteLine("\n\t\tStarting Demo Of DB\n");

        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();

        Console.WriteLine("\nAdding Courses to the DB");

        Course course = new Course();
        course.Name = "Introduction to Enterprise Application Development";
        course.Code = "SDEV2301";
        course.Credits = 3.0;

        await CourseServices.Course_Add(course);

        course = new Course();
        course.Name = "Rapid Backend Application Development";
        course.Code = "SDEV2401";
        course.Credits = 3.0;

        await CourseServices.Course_Add(course);

        course = new Course();
        course.Name = "Collaborative Sofware Development Practices";
        course.Code = "SDEV1802";
        course.Credits = 3.0;

        await CourseServices.Course_Add(course);


        Console.WriteLine("\nAdding Students to the DB");

        Student student = new Student();
        student.FullName = "Daffy Duck";
        student.EnrollmentDate = DateTime.Today;

        await StudentServices.Student_Add(student);

        student = new Student();
        student.FullName = "Bugs Bunny";
        student.EnrollmentDate = DateTime.Today;

        await StudentServices.Student_Add(student);

        student = new Student();
        student.FullName = "Elmer Fudd";
        student.EnrollmentDate = DateTime.Today;

        await StudentServices.Student_Add(student);

        bool runProgram = true;
        string menuChoice;

        while (runProgram)
        {
            Console.WriteLine("\nOptions:");
            Console.WriteLine("\tStudents");
            Console.WriteLine("\tCourses");
            Console.WriteLine("\tEnrollment");
            Console.WriteLine("\tExit");
            Console.WriteLine("\n Please Enter your option: ");
            menuChoice = Console.ReadLine() ?? "";
            if (menuChoice.ToLower().Trim() == "students")
            {
                await StudentMenu();
            }
            else if (menuChoice.ToLower().Trim() == "courses")
            {
                await CourseMenu();
            }
            else if (menuChoice.ToLower().Trim() == "enrollment")
            {
                await EnrollMenu();
            }
            else if (menuChoice.ToLower().Trim() == "exit")
            {
                Console.WriteLine("\nThank you for trying the demo, have a nice day!");
                runProgram = false;
            }
            else
            {
                Console.WriteLine("Invalid Input, please try again.");
            }
        }
    }
    private async Task AddStudent()
    {
        Console.WriteLine("\nAdding New Student enter the below information.");
        Console.WriteLine("Full Name:");
        string fullName = Console.ReadLine() ?? "";
        Student student = new Student();
        student.FullName = fullName;
        student.EnrollmentDate = DateTime.Today;
        try
        {
            await StudentServices.Student_Add(student);
            Console.WriteLine($"\nAdded a new student: {fullName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error Adding new student: {ex.Message}");
        }
        await StudentMenu();
    }
    private async Task ListStudents()
    {
        List<Student> students = await StudentServices.Student_List();
        Console.WriteLine("\nStudents:");
        foreach (Student student in students)
        {
            Console.WriteLine($"\tStudent Name: {student.FullName}");
            Console.WriteLine($"\t\tStudent ID: {student.Id}");
            Console.WriteLine($"\t\tStudent Enrollment Date: {student.EnrollmentDate.Date.ToString()}");
        }
        await StudentMenu();
    }
    private async Task EnrollStudent()
    {
        Console.WriteLine("\nPlease enter the following to enroll a student in a course:");
        Enrollment enrollment = new Enrollment();
        enrollment.StudentId = GetValidStudentID();
        enrollment.CourseId = GetValidCourseID();
        try
        {
            Student student = await StudentServices.Get_Student_By_ID(enrollment.StudentId);
            Course course = await CourseServices.Get_Course_By_ID(enrollment.CourseId);
            await EnrollmentServices.Enroll_Student_In_Course(enrollment);
            Console.WriteLine($"Successfully enrolled {student.FullName} in {course.Name}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error Enrolling student in course: {ex.Message}");
        }
        await StudentMenu();
    }
    private async Task DropStudentEnrollment()
    {
        Console.WriteLine("\nPlease enter the following to enroll drop a student from a course:");
        int studentId = GetValidStudentID();
        int courseId = GetValidCourseID();
        try
        {
            Student student = await StudentServices.Get_Student_By_ID(studentId);
            Course course = await CourseServices.Get_Course_By_ID(courseId);
            await EnrollmentServices.Drop_Student_From_Course(studentId, courseId);
            Console.WriteLine($"Successfully dropped {student.FullName} from {course.Name}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error Dropping student from course: {ex.Message}");
        }
        await StudentMenu();
    }
    private async Task AddCourse()
    {
        Course course = new Course();
        Console.WriteLine("\nAdding New Course enter the below information.");
        Console.WriteLine("Course Name:");
        course.Name = Console.ReadLine() ?? "";
        Console.WriteLine("Course Code:");
        course.Code = Console.ReadLine() ?? "";
        if (await CourseServices.Course_Exists(course.Code))
        {
            Console.WriteLine($"Course with the code {course.Code} Already exists. Code must be unique.");
        }
        else
        {
            course.Credits = GetValidCourseCredits();
            try
            {
                Console.WriteLine($"Successfully Added {course.Name} to the DB");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Adding Course: {ex.Message}");
            }
        }
        await CourseMenu();
    }
    private async Task ListCourses()
    {
        List<Course> courses = await CourseServices.Course_List();
        Console.WriteLine("\nCourses:");
        foreach (Course course in courses)
        {
            IEnumerable<Student> students = await EnrollmentServices.Students_In_Course(course.Code);
            Console.WriteLine($"\tName: {course.Name}");
            Console.WriteLine($"\t\tCourse ID: {course.Id}");
            Console.WriteLine($"\t\tCourse Code: {course.Code}");
            Console.WriteLine($"\t\tCourse Credits: {course.Credits}");
            Console.WriteLine("\t\tStudents enrolled in Course:");
            foreach (Student student in students)
            {
                Console.WriteLine($"\t\t\t Id: {student.Id}, Name: {student.FullName}");
            }
        }
        await CourseMenu();
    }
    private async Task EnrollInCourse()
    {
        Console.WriteLine("\nPlease enter the following to enroll a student in a course:");
        Enrollment enrollment = new Enrollment();
        enrollment.StudentId = GetValidStudentID();
        enrollment.CourseId = GetValidCourseID();
        try
        {
            Student student = await StudentServices.Get_Student_By_ID(enrollment.StudentId);
            Course course = await CourseServices.Get_Course_By_ID(enrollment.CourseId);
            await EnrollmentServices.Enroll_Student_In_Course(enrollment);
            Console.WriteLine($"Successfully enrolled {student.FullName} in {course.Name}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error Enrolling student in course: {ex.Message}");
        }
        await EnrollMenu();
    }
    private async Task DropCourse()
    {
        Console.WriteLine("\nPlease enter the following to drop a student from a course:");
        int studentId = GetValidStudentID();
        int courseId = GetValidCourseID();
        try
        {
            Student student = await StudentServices.Get_Student_By_ID(studentId);
            Course course = await CourseServices.Get_Course_By_ID(courseId);
            await EnrollmentServices.Drop_Student_From_Course(studentId, courseId);
            Console.WriteLine($"Successfully dropped {student.FullName} from {course.Name}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error Dropping student from course: {ex.Message}");
        }
        await EnrollMenu();
    }
    private async Task StudentMenu()
    {
        Console.WriteLine("\nStudent Menu");
        Console.WriteLine("\nOptions:");
        Console.WriteLine("\tAdd");
        Console.WriteLine("\tList");
        Console.WriteLine("\tEnroll");
        Console.WriteLine("\tDrop");
        Console.WriteLine("\tBack");
        string menuChoice = Console.ReadLine() ?? "";
        if (menuChoice.ToLower().Trim() == "add")
        {
            await AddStudent();
        }
        else if (menuChoice.ToLower().Trim() == "list")
        {
            await ListStudents();
        }
        else if (menuChoice.ToLower().Trim() == "enroll")
        {
            await EnrollStudent();
        }
        else if (menuChoice.ToLower().Trim() == "drop")
        {
            await DropStudentEnrollment();
        }
        //If back do nothing and it will simply re-enter the main while loop.
        else if (menuChoice.ToLower().Trim() != "back")
        {
            Console.WriteLine("Invalid Input, please try again.");
            //Recursive loop.
            await StudentMenu();
        }


    }
    private async Task CourseMenu()
    {
        Console.WriteLine("\nCourse Menu");
        Console.WriteLine("\nOptions:");
        Console.WriteLine("\tAdd");
        Console.WriteLine("\tList");
        Console.WriteLine("\tBack");
        string menuChoice = Console.ReadLine() ?? "";
        if (menuChoice.ToLower().Trim() == "add")
        {
            await AddCourse();
        }
        else if (menuChoice.ToLower().Trim() == "list")
        {
            await ListCourses();
        }
        //If back do nothing and it will simply re-enter the main while loop.
        else if (menuChoice.ToLower().Trim() != "back")
        {
            Console.WriteLine("Invalid Input, please try again.");
            //Recursive loop.
            await CourseMenu();
        }
    }
    private async Task EnrollMenu()
    {
        Console.WriteLine("\nEnroll Menu");
        Console.WriteLine("\nOptions:");
        Console.WriteLine("\tEnroll");
        Console.WriteLine("\tDrop");
        Console.WriteLine("\tCounts");
        Console.WriteLine("\tBack");
        string menuChoice = Console.ReadLine() ?? "";
        if (menuChoice.ToLower().Trim() == "enroll")
        {
            await EnrollInCourse();
        }
        else if (menuChoice.ToLower().Trim() == "drop")
        {
            await DropCourse();
        }
        else if (menuChoice.ToLower().Trim() == "counts")
        {
            await EnrollmentServices.Course_Enrollment_Counts();
        }
        //If back do nothing and it will simply re-enter the main while loop.
        else if (menuChoice.ToLower().Trim() != "back")
        {
            Console.WriteLine("Invalid Input, please try again.");
            await EnrollMenu();
        }
        
    }

    private int GetValidStudentID()
    {
        bool idValid = false;
        string userInput = "";
        int studentId = 0;
        while (!idValid)
        {
            Console.WriteLine("\tStudent ID: ");
            userInput = Console.ReadLine();
            try
            {
                studentId = int.Parse(userInput);
                idValid = true;
            }
            catch
            {
                Console.WriteLine($"{userInput} was not a valid integer, please try again.");
            }
        }
        return studentId;
    }
    private int GetValidCourseID()
    {
        bool idValid = false;
        string userInput = "";
        int courseId = 0;
        while (!idValid)
        {

            Console.WriteLine("\tCourse ID: ");
            userInput = Console.ReadLine();
            try
            {
                courseId = int.Parse(userInput);
                idValid = true;
            }
            catch
            {
                Console.WriteLine($"{userInput} was not a valid integer, please try again.");
            }
        }
        return courseId;
    }
    private double GetValidCourseCredits()
    {
        bool idValid = false;
        string userInput = "";
        double courseCredits = 0.0;
        while (!idValid)
        {

            Console.WriteLine("Course Credits: ");
            userInput = Console.ReadLine();
            try
            {
                courseCredits = double.Parse(userInput);
                idValid = true;
            }
            catch
            {
                Console.WriteLine($"{userInput} was not a valid decimal number, please try again.");
            }
        }
        return courseCredits;
    }
}
