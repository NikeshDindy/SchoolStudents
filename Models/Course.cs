using System.ComponentModel.DataAnnotations;

namespace SchoolStudents.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required,StringLength(20)]
        public string Title { get; set; } = String.Empty;
        public string Credits { get; set; } = String.Empty;

        // one course had many enrollments
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}

