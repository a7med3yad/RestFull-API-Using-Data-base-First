using ApiTest1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiTest1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    //https://localhost:7174/api/Departments
    public class DepartmentsController : ControllerBase
    {
        private readonly TestDataBaseContext _dp;

        public DepartmentsController(TestDataBaseContext _dp)
        {
            this._dp = _dp;
        }


        //Get 
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_dp.Departments.ToList());
        }

        //Get by Id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var d = _dp.Departments.Find(id);
            if (d == null) return NotFound();
            return Ok(d);
        }
        //Create
        [HttpPost]
        public IActionResult  Create(Department newDepartment)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            _dp.Departments.Add(newDepartment);
            _dp.SaveChanges();
            return Created();
        }
        //Edit 
        [HttpPut]
        public IActionResult Edit(Department updateDepartment,int id)
        {
            if (updateDepartment.DepartmentId == id) return NotFound();
            if(!ModelState.IsValid)return BadRequest(ModelState);

            var UpdateDept = _dp.Departments.Find(id);
            if(UpdateDept==null)return BadRequest(ModelState);
            UpdateDept.Name = updateDepartment.Name;
            UpdateDept.ManagerName = updateDepartment.ManagerName;
            UpdateDept.Description= updateDepartment.Description;
            UpdateDept.Location= updateDepartment.Location;
            _dp.SaveChanges();
            return NoContent();

        }
        //Delete
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var d = _dp.Departments.Find(id);
            if (d==null) return BadRequest(ModelState);
            _dp.Departments.Remove(d);
            _dp.SaveChanges();
            return NoContent(); 
        }
    }
}
