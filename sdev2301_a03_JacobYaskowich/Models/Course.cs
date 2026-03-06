using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBApp.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Code is required. Code cannot be empty.")]
        public string Code { get; set; }
        public string Name { get; set; }
        [Range(minimum: 0, maximum: float.MaxValue, ErrorMessage = "Credits must be greater than 0.")]
        public double Credits { get; set; }
    }
}
