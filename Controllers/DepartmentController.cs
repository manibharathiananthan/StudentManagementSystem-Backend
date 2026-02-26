using AutoMapper;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.DTO;
using Service.Implementation;
using Service.Interface;

namespace StudentManagement_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService department;
        

        public DepartmentController(IDepartmentService departmentService,IMapper mapper)
        {
            department = departmentService;
           
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentServiceDTO>> >GetAllDepartment()
        {
          var result= await department.GetAllDepartment();
            return Ok(result);
            
        }
        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<DepartmentServiceDTO>> GetDeptById(int id)
        {
            var result = await department.GetDeptById(id);
            

            if(result==null)
                return NotFound();
                    return Ok(result);
        }
      

        [HttpPost]
        public async Task<ActionResult<DepartmentServiceDTO>> AddDepartment(DepartmentServiceDTO dept)
        {
            var result = await department.AddDept(dept);

            return Ok(result);
        }
        [HttpPut]
        [Route("{id:int}")]
        public async Task<ActionResult<DepartmentServiceDTO>>UpdateDepartment(DepartmentServiceDTO dept,int id)
        {
            if (id != dept.DepartmentId)
            {
                return BadRequest("Id Missmatch");
            }
            var Dpt = await department.UpdateDept(dept);
            if (Dpt == null)
            {
                return NotFound();
            }
            return Ok(Dpt);
        }
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            await department.DeleteDept(id);
            return Ok();
        }
        


    }
}
