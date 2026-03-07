using Microsoft.EntityFrameworkCore;
using DBApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBApp.Serivces
{
    public class EnrollmentServices
    {
        private readonly AppDbContext _context;

        public EnrollmentServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task Enroll_Student_In_Course(Enrollment enrollment)
        {

            ArgumentNullException.ThrowIfNull(enrollment, nameof(enrollment));

            var context = new ValidationContext(enrollment);
            Validator.ValidateObject(enrollment, context, true);

            bool hasStudentId = await _context.Students.AnyAsync(s => s.Id == enrollment.StudentId);
            if (!hasStudentId) {
                throw new ArgumentException($"No student with StudentId: {enrollment.StudentId} exists");
            }
            bool hasCourseId = await _context.Courses.AnyAsync(c => c.Id == enrollment.CourseId);
            if (!hasCourseId)
            {
                throw new ArgumentException($"No course with Course Id: {enrollment.StudentId} exists");
            }
            bool isDuplicate = await _context.Enrollments.AnyAsync(e => e.StudentId == enrollment.StudentId && e.CourseId == enrollment.CourseId);
            if (isDuplicate) {
                throw new ArgumentException($"Student is already enrolled in that course");
            }

            _context.Enrollments.Add(enrollment);

            await _context.SaveChangesAsync();
        }


        public async Task Drop_Student_From_Course(int studentID, int courseID) {
          
            var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.StudentId == studentID && e.CourseId == courseID);
            if (enrollment == null)
            {
                throw new ArgumentException("Student is not enrolled in that course so it can't be dropped");
            }
            _context.Enrollments.Remove(enrollment);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Student>> Students_In_Course(string courseCode)
        {

            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Code == courseCode);

            if (course == null)
            {
                throw new ArgumentException($"Course {courseCode} does not exist");
            }
            var studentIds = await _context.Enrollments
                                .Where(e => e.CourseId == course.Id)
                                .Select(e => e.StudentId)
                                .ToListAsync();
            var classList = await _context.Students
                                    .Where(s => studentIds.Contains(s.Id))
                                    .ToListAsync();
            return classList;
        }

        public async Task Course_Enrollment_Counts() {
            var courses = await _context.Courses.ToListAsync();

            foreach (var course in courses) {
                var enrollments = await _context.Enrollments.Where(e => e.CourseId == course.Id).ToListAsync();
                Console.WriteLine($"Course {course.Name} has {enrollments.Count} enrollments.");
            }
        }
    }
}