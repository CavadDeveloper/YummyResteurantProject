using ApiProjectCamp.WebUI.Dtos.TestimonialDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjectCamp.WebUI.Controllers
{
    public class TestimonialController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TestimonialController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> TestimonialList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7255/api/Testimonials");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultTestimonialDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateTestimonial()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateTestimonial(CreateTestimonialDto createTestimonialDto)
        {
            
            if (createTestimonialDto.Photo != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(createTestimonialDto.Photo.FileName);
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/testimonials", fileName);

                
                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await createTestimonialDto.Photo.CopyToAsync(stream);
                }

                // şəkilin url-ni qeyd et
                createTestimonialDto.imageUrl = "/images/testimonials/" + fileName;
            }

            // API-yə göndərilən obyekt sadəcə string-lər olacaq
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(new
            {
                createTestimonialDto.nameSurname,
                createTestimonialDto.title,
                createTestimonialDto.comment,
                createTestimonialDto.imageUrl
            });

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://localhost:7255/api/Testimonials", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("TestimonialList");

            return View();
        }

        public async Task<IActionResult> DeleteTestimonial(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7255/api/Testimonials?id=" + id);
            return RedirectToAction("TestimonialList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateTestimonial(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"https://localhost:7255/api/Testimonials/GetTestimonial?id={id}");
            if (!responseMessage.IsSuccessStatusCode)
                return RedirectToAction("TestimonialList");

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetTestimonialByIdDto>(jsonData);

            // View üçün uyğun DTO
            var updateDto = new UpdateTestimonialDto
            {
                testimonialId = value.testimonialId,
                nameSurname = value.nameSurname,
                title = value.title,
                comment = value.comment,
                imageUrl = value.imageUrl
            };

            return View(updateDto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTestimonial(UpdateTestimonialDto updateTestimonialDto)
        {
            
            if (updateTestimonialDto.Photo != null)
            {
                // Köhnə şəkili sil (əgər varsa)
                if (!string.IsNullOrEmpty(updateTestimonialDto.imageUrl))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", updateTestimonialDto.imageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                
                var newFileName = Guid.NewGuid() + Path.GetExtension(updateTestimonialDto.Photo.FileName);
                var newSavePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/testimonials", newFileName);

                using (var stream = new FileStream(newSavePath, FileMode.Create))
                {
                    await updateTestimonialDto.Photo.CopyToAsync(stream);
                }

               
                updateTestimonialDto.imageUrl = "/images/testimonials/" + newFileName;
            }

            // API-yə göndəriləcək JSON
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(new
            {
                updateTestimonialDto.testimonialId,
                updateTestimonialDto.nameSurname,
                updateTestimonialDto.title,
                updateTestimonialDto.comment,
                updateTestimonialDto.imageUrl
            });

            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("https://localhost:7255/api/Testimonials/", content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("TestimonialList");

            return View(updateTestimonialDto);
        }

    }
}
