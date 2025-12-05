using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCourses.Api.Dtos;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
	private readonly AppDbContext _db;
	public StatisticsController(AppDbContext db) => _db = db;

	[HttpGet("courses")]
	public async Task<ActionResult<IEnumerable<CourseStatisticsDto>>> GetCourseStats()
	{
		var stats = await _db.Courses
			.Select(c => new CourseStatisticsDto(
				c.Id,
				c.Name,   
				c.StudentCourses.Count))
			.ToListAsync();

		return Ok(stats);
	}

}
