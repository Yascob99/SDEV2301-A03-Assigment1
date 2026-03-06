using Microsoft.EntityFrameworkCore;
using DBApp.Models;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;


namespace DBApp.Serivces
{
    public class StudentServices
    {
        private readonly AppDbContext _context;

        public StudentServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task Student_Add(Student student) {

            ArgumentNullException.ThrowIfNull(student, nameof(student));

            var context = new ValidationContext(student);
                Validator.ValidateObject(student, context, true);

            _context.Students.Add(student);

            await _context.SaveChangesAsync();
        }

        public async Task<List<Student>> Student_List()
        {
            return await _context.Students
                                .OrderBy(s => s.FullName)
                                .ToListAsync();
        }

        public async Task<int> Get_Student_Id_From_Name(string name) {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.FullName == name);

            if (student == null) {
                throw new ArgumentException($"Student {name} does not exist");
            }

            return student.Id;
        }
        public async Task<Student> Get_Student_By_ID(int studentId) {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == studentId);

            if (student == null)
            {
                throw new ArgumentException($"Course named {studentId} does not exist");
            }

            return student;
        }
    }
}
