using CRUD_API.DataAccess;
using CRUD_API.DataAccess.Entity;
using CRUD_API.DataAccess.Repository;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {

        private readonly IMenuRepository menuRepository;

        public MenuController(IMenuRepository menuRepository)
        {
            this.menuRepository = menuRepository;
        }
 
        //Create

        [HttpPost]
        public ActionResult Create(Menu menu)
        {
            var result = menuRepository.CreateMenu(menu);
            if (result)
            {
                return Ok("Menu created successfully");
            }
            else
            {
                return BadRequest();
            }
         }
          

        //Read

        [HttpGet]
        public ActionResult GetAllMenu()
        {
             var result = menuRepository.GetAllMenu();
             return Ok(result);
        }

        
        //localhost:port/api/menu/id
        [HttpGet("{id}")]
        public ActionResult GetMenuById(int id)
        {
            var result = menuRepository.GetMenuById(id);
            if (result == null) return NotFound("Menu not found");

            return Ok(result);
          
        }
        

        //Update

        [HttpPut]
        public ActionResult Update(Menu menu)
        {
            var currentMenu = menuRepository.GetMenuById(menu.Id);
            if (currentMenu == null) return NotFound("Menu not found");

            var result = menuRepository.UpdateMenu(menu);
            if (result)
            {
                return Ok("Menu updated successfully");
            }
            else
            {
                return BadRequest();
            }
        }
 
        //Delete
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var currentMenu = menuRepository.GetMenuById(id);
            if (currentMenu == null) return NotFound("Menu not found");

            var result = menuRepository.DeleteMenu(id);
            if (result)
            {
                return Ok("Menu deleted successfully");
            }
            else
            {
                return BadRequest();
            }
        }

    }
}
