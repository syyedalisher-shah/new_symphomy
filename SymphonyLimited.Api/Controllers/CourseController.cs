using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SymphonyLimited.Api.DTOs;
using SymphonyLimited.Api.Services;
namespace SymphonyLimited.Api.Controllers   // ⚠️ apne project ke namespace ke hisaab se rakha hai
{
    [ApiController]
    [Route("api/courses")]
    public sealed class CoursesController : ControllerBase
    {
        private readonly ICoursesService _service;

        // ✅ Service injection (NO DbContext here)
        public CoursesController(ICoursesService service)
        {
            _service = service;
        }

        // =====================================================
        // PUBLIC — GET ALL COURSES
        // =====================================================
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var courses = await _service.GetAllCoursesAsync(ct);
            return Ok(courses);
        }

        // =====================================================
        // PUBLIC — GET COURSE BY ID
        // =====================================================
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            try
            {
                var course = await _service.GetCourseByIdAsync(id, ct);
                return Ok(course);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    title = "Course not found",
                    detail = ex.Message
                });
            }
        }

        // =====================================================
        // ADMIN — CREATE COURSE
        // =====================================================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [FromBody] CreateCourseDto dto,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var created = await _service.CreateCourseAsync(dto, ct);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    title = "Duplicate course title",
                    detail = ex.Message
                });
            }
        }

        // =====================================================
        // ADMIN — UPDATE COURSE
        // =====================================================
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateCourseDto dto,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var updated = await _service.UpdateCourseAsync(id, dto, ct);
                return Ok(updated);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    title = "Course not found",
                    detail = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    title = "Duplicate course title",
                    detail = ex.Message
                });
            }
        }

        // =====================================================
        // ADMIN — DELETE COURSE
        // =====================================================
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            try
            {
                await _service.DeleteCourseAsync(id, ct);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    title = "Course not found",
                    detail = ex.Message
                });
            }
        }
    }
}