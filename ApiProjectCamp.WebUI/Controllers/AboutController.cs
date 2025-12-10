using ApiProjectCamp.WebUI.Dtos.AboutDtos;
using ApiProjectCamp.WebUI.Dtos.AboutDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiProjectCamp.WebUI.Controllers
{
    public class AboutController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AboutController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> AboutList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7255/api/Abouts");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultAboutDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateAbout()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAbout(CreateAboutDto createAboutDto)
        {
            //if (createAboutDto.Photo != null)
            //{
            //    var fileName = Guid.NewGuid() + Path.GetExtension(createAboutDto.Photo.FileName);
            //    var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/abouts", fileName);


            //    using (var stream = new FileStream(savePath, FileMode.Create))
            //    {
            //        await createAboutDto.Photo.CopyToAsync(stream);
            //    }

            //    // şəkilin url-ni qeyd et
            //    createAboutDto.ImageUrl = "/images/abouts/" + fileName;

            //}
            //if (createAboutDto.VideoCover != null)
            //{
            //    var fileName = Guid.NewGuid() + Path.GetExtension(createAboutDto.VideoCover.FileName);
            //    var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/abouts", fileName);
            //    using (var stream = new FileStream(savePath, FileMode.Create))
            //        await createAboutDto.VideoCover.CopyToAsync(stream);

            //    createAboutDto.VideoCoverUrl = "/images/abouts/" + fileName;
            //}
            //// API-yə göndərilən obyekt sadəcə string-lər olacaq
            //var client = _httpClientFactory.CreateClient();
            //var jsonData = JsonConvert.SerializeObject(new
            //{
            //    createAboutDto.Title,
            //    createAboutDto.ImageUrl,
            //    createAboutDto.VideoCoverUrl,
            //    createAboutDto.VideoUrl,
            //    createAboutDto.Description,
            //    createAboutDto.ReservationNumber,

            //});

            //var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            //var response = await client.PostAsync("https://localhost:7255/api/Abouts", content);

            //if (response.IsSuccessStatusCode)
            //    return RedirectToAction("AboutList");

            //return View();

            if (createAboutDto.Photo != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(createAboutDto.Photo.FileName);
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/abouts", fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await createAboutDto.Photo.CopyToAsync(stream);
                }

                createAboutDto.ImageUrl = "/images/abouts/" + fileName;
            }

            if (createAboutDto.VideoCover != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(createAboutDto.VideoCover.FileName);
                var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/abouts", fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await createAboutDto.VideoCover.CopyToAsync(stream);
                }

                createAboutDto.VideoCoverUrl = "/images/abouts/" + fileName;
            }

            // 3️ API-yə göndərmək üçün multipart form-data hazırlayırıq
            var client = _httpClientFactory.CreateClient();
            using var content = new MultipartFormDataContent();

            // Mətn tipləri
            content.Add(new StringContent(createAboutDto.Title ?? ""), "Title");
            content.Add(new StringContent(createAboutDto.Description ?? ""), "Description");
            content.Add(new StringContent(createAboutDto.VideoUrl ?? ""), "VideoUrl");
            content.Add(new StringContent(createAboutDto.ReservationNumber ?? ""), "ReservationNumber");
            content.Add(new StringContent(createAboutDto.ImageUrl ?? ""), "ImageUrl");
            content.Add(new StringContent(createAboutDto.VideoCoverUrl ?? ""), "VideoCoverUrl");

            var response = await client.PostAsync("https://localhost:7255/api/Abouts", content);


            if (response.IsSuccessStatusCode)
                return RedirectToAction("AboutList");

            // Əgər alınmasa, səhifə olduğu kimi qalır
            return View();
        
    }
    
        public async Task<IActionResult> DeleteAbout(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7255/api/Abouts?id=" + id);
            return RedirectToAction("AboutList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateAbout(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7255/api/Abouts/GetAbout?id=" + id);
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var value = JsonConvert.DeserializeObject<GetAboutByIdDto>(jsonData);
            return View(value);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateAbout(UpdateAboutDto updateAboutDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateAboutDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7255/api/Abouts/", stringContent);
            return RedirectToAction("AboutList");
        }
    }
}