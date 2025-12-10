using ApiProjectCamp.WebUI.Dtos.ChefDtos;
using ApiProjectCamp.WebUI.Dtos.TestimonialDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjectCamp.WebUI.Controllers
{
    public class ChefController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ChefController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> ChefList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7255/api/Chefs");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultChefDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateChef()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateChef(CreateChefDto createChefDto)
        {
            if (createChefDto.Photo != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(createChefDto.Photo.FileName);
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/chefs", fileName);


                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await createChefDto.Photo.CopyToAsync(stream);
                }

                // şəkilin url-ni qeyd et
                createChefDto.ImageUrl = "/images/chefs/" + fileName;
            }

            // API-yə göndərilən obyekt sadəcə string-lər olacaq
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(new
            {
                createChefDto.NameSurname,
                createChefDto.Title,
                createChefDto.Description,
                createChefDto.ImageUrl,
                
            });

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://localhost:7255/api/Chefs", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("ChefList");
                    

            return View();
        }
        public async Task<IActionResult> DeleteChef(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7255/api/Chefs?id=" + id);
            return RedirectToAction("ChefList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateChef(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7255/api/Chefs/GetChef?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetChefByIdDto>(jsonData);
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateChef(UpdateChefDto updateChefDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateChefDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7255/api/Chefs/", stringContent);
            return RedirectToAction("ChefList");
        }
    }
}
