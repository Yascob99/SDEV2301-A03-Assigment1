using Microsoft.EntityFrameworkCore;
using DBApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace DBApp.Serivces
{
    public class CourseServices
    {
        private readonly AppDbContext _context;

        public CourseServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task Course_Add(Course course)
        {

            ArgumentNullException.ThrowIfNull(course, nameof(course));

            var context = new ValidationContext(course);
            Validator.ValidateObject(course, context, true);

            _context.Courses.Add(course);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Course>> Course_List()
        {
            return await _context.Courses
                                .OrderBy(c => c.Code)
                                .ToListAsync();
        }
        public async Task<bool> Course_Exists(string code) {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Code == code);
            if (course == null)
            {
                return false;
            }
            if (course.Code != code) {
                return false;
            } 

            return true;
        }
        public async Task<Course> Get_Course_By_ID(int courseId)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                throw new ArgumentException($"Course with ID {courseId} does not exist");
            }

            return course;
        }
    }
}
