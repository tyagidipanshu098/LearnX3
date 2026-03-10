using System.ComponentModel.DataAnnotations;

namespace LearnX.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        [Required]
        public string CourseName { get; set; }
        [Required]
        public string CourseDescription { get; set; }
        [Required]
        public string CourseImageURL { get; set; }
        [Required]
        public string CourseRating { get; set; }
        [Required]

        public int CourseDuration { get; set; }
        [Required]
        public string CourseDifficulty { get; set; }
        [Required]
        public int EnrolledStudentsCount { get; set; }
        [Required]
        public string CourseOverview { get; set; }
        public string YoutubeLink { get; set; }
        public string NotesLink { get; set; }

    }
}
