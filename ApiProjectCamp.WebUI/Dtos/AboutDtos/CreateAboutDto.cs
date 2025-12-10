namespace ApiProjectCamp.WebUI.Dtos.AboutDtos
{
    public class CreateAboutDto
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string VideoCoverUrl { get; set; }
        public string VideoUrl { get; set; }
        public string Description { get; set; }
        public string ReservationNumber { get; set; }
        public IFormFile? Photo { get; set; }
        public IFormFile? VideoCover { get; set; }
    }
}
