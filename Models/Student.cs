using System.ComponentModel.DataAnnotations;

namespace SchoolStudents.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required,StringLength(20)]
        public string? Name { get; set; }
        public int Age { get; set; }

        // one student has many enrollments
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
