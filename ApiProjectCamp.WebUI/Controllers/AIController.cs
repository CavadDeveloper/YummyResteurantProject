using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using System.Net.Http.Headers;

namespace ApiProjectCamp.WebUI.Controllers
{
    public class AIController : Controller
    {
        public IActionResult CreateRecipeWithOpenAI()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateRecipeWithOpenAI(string prompt)
        {
            var ApiKey = "OpenAI:ApiKey";
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ApiKey);
            var requestData = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
                   new
                   {
                       role="system" ,
                       content="Sən restoran üçün yemək tövsiyələri verən bir süni intellekt vasitəsisən. Məqsədimiz istifadəçi tərəfindən daxil edilən ərzaqlara görə yemək resepti təklif etməkdir."},
                   new{role="system",content=prompt}

                },
                temperature=0.5
            };
            var response = await client.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestData);

            if(response.IsSuccessStatusCode)
            {
                var result =await response.Content.ReadFromJsonAsync<OpenAIResponse>();
                var content = result.choices[0].message.content;
                ViewBag.recipe = content;                
            }
            else
            {
                ViewBag.recipe="Bir Xəta Oldu: " + response.StatusCode;
            }
            return View();
        }
        public class OpenAIResponse
        {
            public List <Choice> choices { get; set; }
        }
        public class Choice 
        {
            public Message message { get; set; }
        }
        public class Message
        {
            public string role { get; set; }
            public string content { get; set; }
        }
    }
}
