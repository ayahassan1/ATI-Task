namespace StudentCourses.Api.Models
{
	public class Student
	{
		public int Id { get; set; }
		public string Name { get; set; } = default!;
		public string Address { get; set; }
		public DateTime BirthDate { get; set; }
		public string Email { get; set; } = default!;
		public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
	}
}
