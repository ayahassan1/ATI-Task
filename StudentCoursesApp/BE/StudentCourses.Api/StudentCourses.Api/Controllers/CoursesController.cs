using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCourses.Api.Models;


	[Route("api/[controller]")]
	[ApiController]
	public class CoursesController : ControllerBase
	{
		private readonly AppDbContext _db;

		public CoursesController(AppDbContext db)
		{
			_db = db;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<Course>>> GetAllCourses()
		{
			var courses = await _db.Courses.ToListAsync();
			return Ok(courses);
		}
	}
