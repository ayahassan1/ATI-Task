using Microsoft.AspNetCore.Mvc;
using StudentCourses.Api.Dtos;
using StudentCourses.Api.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
	private readonly AppDbContext _db;
	public StudentsController(AppDbContext db) => _db = db;


[HttpPost]
public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto dto)
{
	if (dto.CourseIds.Length < 1 || dto.CourseIds.Length > 2)
		return BadRequest("Student must be registered in 1 or 2 courses.");

	var emailExists = await _db.Students
		.AnyAsync(s => s.Email == dto.Email);

	if (emailExists)
	{
		return Conflict("This email is already registered.");
	}

	var student = new Student
	{
		Name = dto.Name,
		Email = dto.Email,
		Address = dto.Address,
		BirthDate = dto.BirthDate
	};

	foreach (var courseId in dto.CourseIds.Distinct())
	{
		student.StudentCourses.Add(new StudentCourse { CourseId = courseId });
	}

	_db.Students.Add(student);
	await _db.SaveChangesAsync();

	return CreatedAtAction(nameof(GetById), new { id = student.Id }, student.Id);
}

[HttpGet("{id:int}")]
	public async Task<ActionResult<Student>> GetById(int id)
		=> await _db.Students.FindAsync(id) is { } s ? Ok(s) : NotFound();
}
