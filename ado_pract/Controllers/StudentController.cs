using ado_pract.Model;
using ado_pract.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ado_pract.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IService _service;
        public StudentController(IService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            var result=_service.AddStudent(student);
            return Ok(student);
        }
        [HttpGet]
        public IActionResult  GetStudent()
        {
            var result = _service.GetStudent();
            return Ok(result);
        }
        [HttpPut]
        public IActionResult UpdateStudent(int Id,Student student)
        {   
            var result = _service.UpdateStudent(Id,student);
            return Ok(result);
        }
        [HttpDelete]
        public IActionResult DeleteStudent(int id)
        {
            bool result = _service.DeleteStudent(id);
            if (!result)
            {
                return NotFound("not found");
            }
            return Ok("student deleted");
        }
    }
}
