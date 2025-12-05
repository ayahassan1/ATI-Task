namespace StudentCourses.Api.Dtos
{
	//API input/output models
	public record CourseStatisticsDto(
		int CourseId,
		string CourseCode,
		int RegisteredStudentsCount
	);
}
