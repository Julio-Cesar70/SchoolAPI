using Microsoft.AspNetCore.Mvc;
using School.Application.DTOs.Course;
using School.Application.Interfaces;
using School.Domain.Entities;

namespace School.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateCourse(CoursePostDTO coursePostDTO)
        {
            var createdCourse = await _courseService.AddAsync(coursePostDTO);
            return Ok(new { message = "Curso criado com sucesso!" });
        }

        [HttpPut]
        public async Task<ActionResult> UpdateCourse(CoursePutDTO coursePutDTO)
        {
            var updatedCourse = await _courseService.UpdateAsync(coursePutDTO);
            return Ok(new { message = "Curso atualizado com sucesso" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCourse(int id)
        {
            var deletedCourse = await _courseService.DeleteAsync(id);
            return Ok(new { message = "Curso excluído com sucesso" });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetCourseById(int id)
        {
            var courseEntity = await _courseService.GetByIdAsync(id);
            return Ok(courseEntity);
        }

        [HttpGet]
        public async Task<ActionResult> GetAllCourses()
        {
            var courses = await _courseService.GetAllAsync();
            return Ok(courses);
        }
    }
}
