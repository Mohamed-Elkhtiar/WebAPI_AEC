using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI_AEC.Models;
using WebAPI_AEC.Repository;

namespace WebAPI_AEC.Controllers
{
    [Route("api/[controller]")]//un
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository CategoryRepository;

        public CategoryController(ICategoryRepository CategoryRepository)
        {
            this.CategoryRepository = CategoryRepository;
        }


        [HttpGet]
        public IActionResult ShowAll()
        {
           List<Category> Categorys= CategoryRepository.GetAll();

            return Ok(Categorys);
        }

        [HttpPost]
        public IActionResult Add(Category Category)
        {
            if (ModelState.IsValid) { 
            CategoryRepository.Add(Category);
                CategoryRepository.Save();
                return CreatedAtAction("FindById", new {id= Category.Id },Category);//200
            }
            return BadRequest(ModelState);//400
        }

        [HttpGet("{id:int}")]
        public ActionResult FindById(int id) {
        
            Category dept =CategoryRepository.GetById(id);
            if (dept != null) {
                return Ok(dept);
            }
            return NotFound();

        }
        [HttpGet("{name:alpha}")]
        public ActionResult FindByName(string name)
        {

            List<Category> categories = CategoryRepository.GetbyName(name);
            if (categories != null)
            {
                return Ok(categories);
            }
            return NotFound();

        }
        [HttpPut("{Catid:int}")]
        public ActionResult update(int catid, Category Category)
        {
            //
            Category catfromdb = CategoryRepository.GetById(catid);

            if (catfromdb != null) { 
                catfromdb.Name = Category.Name;
                catfromdb.Description = Category.Description;
                CategoryRepository.Save();
                return NoContent();
            }
            return BadRequest(ModelState);
        }
        [HttpDelete("{id:int}")]
        public ActionResult Delete(int id) {
        
            Category CatFromDB = CategoryRepository.GetById(id);
            if (CatFromDB != null)
            {
                CategoryRepository.Delete(CatFromDB);
                CategoryRepository.Save();
                return NoContent();
            }
            return BadRequest(ModelState);
        
        }
    }
}
