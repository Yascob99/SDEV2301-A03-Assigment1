using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBApp.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "FullName is required. Name cannot be empty.")]
        [StringLength(100, ErrorMessage = "Name is limited to 100 characters.")]
        public string? FullName { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }
}
