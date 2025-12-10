using ApiProjectCamp.WebUI.Dtos.TestimonialDtos;
using ApiProjectCamp.WebUI.Dtos.YummyEventDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjectCamp.WebUI.Controllers
{
    public class YummyEventController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public YummyEventController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> YummyEventList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7255/api/YummyEvents");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultYummyEventDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateYummyEvent()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateYummyEvent(CreateYummyEventDto createYummyEventDto)
        {
            if (createYummyEventDto.Photo != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(createYummyEventDto.Photo.FileName);
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/yummyevents", fileName);


                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await createYummyEventDto.Photo.CopyToAsync(stream);
                }

                // şəkilin url-ni qeyd et
                createYummyEventDto.ImageUrl = "/images/yummyevents/" + fileName;
            }

            // API-yə göndərilən obyekt sadəcə string-lər olacaq
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(new
            {
                createYummyEventDto.Title,
                createYummyEventDto.Description,
                createYummyEventDto.ImageUrl,
                createYummyEventDto.Status,
                createYummyEventDto.Price,
            });

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://localhost:7255/api/YummyEvents", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("YummyEventList");

            return View();
        }
    
        public async Task<IActionResult> DeleteYummyEvent(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7255/api/YummyEvents?id=" + id);
            return RedirectToAction("YummyEventList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateYummyEvent(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7255/api/YummyEvents/GetYummyEvent?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetYummyEventByIdDto>(jsonData);
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateYummyEvent(UpdateYummyEventDto updateYummyEventDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateYummyEventDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7255/api/YummyEvents/", stringContent);
            return RedirectToAction("YummyEventList");
        }
    }
}
