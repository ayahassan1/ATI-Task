namespace StudentCourses.Api.Models
{
	public class Course
	{
		public int Id { get; set; }
		public string Description { get; set; } = default!;
		public string Name { get; set; } = default!;
		public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
	}
}
