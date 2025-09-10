using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication8.DTO;
using WebApplication8.Model;
using WebApplication8.Service;

namespace WebApplication8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;
        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Create(EmployeeRequestDTO employeeResponsesDTO)
        {
            var emp = _service.Create(employeeResponsesDTO);
            return Ok(emp);
        }

        [HttpGet("{id}")]
        public IActionResult Getbyid(int id)
        {
           var emp= _service.GetById(id);
            return Ok(emp);
        }

        [HttpGet("getAll")]
        public IActionResult getAll()
        {
            var emp = _service.GetAll();
            return Ok(emp);
        }

        [HttpPut]
        public IActionResult update(EmployeeRequestDTO employeeResponsesDTO , int id) 
        {
            var updateempl = _service.Update(id , employeeResponsesDTO);
            return Ok(updateempl);
        }

        [HttpDelete]
        public IActionResult deletebyId(int id) 
        {
           _service.DeleteById(id);
            return NoContent();
        }

    }
}
