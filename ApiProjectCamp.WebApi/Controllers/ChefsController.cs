using ApiProjectCamp.WebApi.Context;
using ApiProjectCamp.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjectCamp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChefsController : ControllerBase
    {
        private readonly ApiContext _context;

        public ChefsController(ApiContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult ChefList() 
        {
            var values =_context.Chefs;
            return Ok(values);
        }
        [HttpPost]
        public IActionResult CreateChef([FromBody] Chef chef)
        {
            _context.Chefs.Add(chef);
            _context.SaveChanges();
            return Ok("Şef Uğurla Əlavə Edildi");
        }
        [HttpDelete]
        public IActionResult DeleteChef(int id) 
        {
            var value = _context.Chefs.Find(id);
            _context.Chefs.Remove(value);
            _context.SaveChanges();
            return Ok("Şef Silindi");
        }
        [HttpGet("GetChef")]
        public IActionResult GetChef(int id) 
        {
            var value = _context.Chefs.Find(id);
            return Ok(value);
        }
        [HttpPut]
        public IActionResult UpdateChef(Chef chef) 
        {
            _context.Chefs.Update(chef);
            _context.SaveChanges();
            return Ok("Güncəlləmə Uğurla Əlavə Edildi");
        }
    }
}
