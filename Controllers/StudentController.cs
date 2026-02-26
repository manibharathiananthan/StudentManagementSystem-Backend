using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Service.DTO;
using Service.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentServiceDTO>>> GetAll()
        {
            var students = await _studentService.GetAllStudent();
            return Ok(students);
        }

       
        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<StudentServiceDTO>> GetById(int id)
        {
            var student = await _studentService.GetStudentById(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

       
        [HttpPost]
        public async Task<ActionResult<StudentServiceDTO>> Add(StudentServiceDTO student)
        {
            var addedStudent = await _studentService.AddStudent(student);
            return Ok(addedStudent);
        }

       
        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<StudentServiceDTO>> Update(int id, StudentServiceDTO student)
        {
            if (id != student.Id)
                return BadRequest("Id mismatch");

            var updatedStudent = await _studentService.UpdateStudent(student);

            if (updatedStudent == null)
                return NotFound();

            return Ok(updatedStudent);
        }

       
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<ActionResult> DeleteStudent(int id)
        {
            await _studentService.DeleteStudent(id);
          return Ok();
        }
    }
}
