namespace StudentCourses.Api.Dtos
{
	//API input/output models
	public record CreateStudentDto(
		string Name,
		string Email,
		string Address,
		DateTime BirthDate,
		int[] CourseIds
	);
}
