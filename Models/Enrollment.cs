using System.ComponentModel.DataAnnotations;

namespace SchoolStudents.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollId { get; set; }

        // FK
        public int StudentId { get; set; }
        public int CourseId { get; set; }


        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
