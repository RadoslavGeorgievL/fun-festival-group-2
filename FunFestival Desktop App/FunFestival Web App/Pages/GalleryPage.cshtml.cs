using DataAccessLayer;
using Classes;
using ManagerClasses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using Microsoft.AspNetCore.Hosting;

namespace FunFestival_Web_App.Pages
{
    public class GalleryPageModel : PageModel
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private FestivalManager festManager;
        public List<Festival> upcomingFestivals;
        public List<Festival> historyFestivals;
        public Dictionary<Festival, string> festivalImages = new Dictionary<Festival, string>();
        public int StartPage { get; set; }
        public int EndPage { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int ItemsPerPage { get; set; } = 15;
        public int StartPageForUpcoming { get; set; }
        public int EndPageForUpcoming { get; set; }
        public int CurrentPageForUpcoming { get; set; }
        public int TotalPagesForUpcoming { get; set; }
        public int ItemsPerPageForUpcoming { get; set; } = 15;

        public GalleryPageModel(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            this.festManager = new FestivalManager(new DBFestival());
        }
        public string RandomFestivalImage { get; set; }

        public void OnGet(int pageNumber = 1, int pageNumberForUpcoming = 1)
        {
            try
            {
                upcomingFestivals = festManager.GetUpComingFestivals();
                historyFestivals = festManager.GetFestivals(pageNumber, 9);
                if (historyFestivals.Count < 1)
                {
                    ViewData["Error"] = "No festivals were found!";
                }
                else
                {
                    CurrentPage = pageNumber;
                    var festivalsCount = festManager.GetFestivalsNumber();
                    TotalPages = (int)Math.Ceiling(festivalsCount / (double)ItemsPerPage);
                    foreach (var festival in upcomingFestivals)
                    {
                        var photos = festManager.GetPhotosFromDatabase(festival);
                        festival.SetPictures(photos);
                        if (!festivalImages.ContainsKey(festival))
                        {
                            RandomFestivalImage = GetRandomImage();
                            festivalImages.Add(festival, RandomFestivalImage);
                        }
                    }
                    foreach (var festival in historyFestivals)
                    {
                        var photos = festManager.GetPhotosFromDatabase(festival);
                        festival.SetPictures(photos);
                        if (!festivalImages.ContainsKey(festival))
                        {
                            RandomFestivalImage = GetRandomImage();
                            festivalImages.Add(festival, RandomFestivalImage);
                        }
                    }
                    int pagesToShow = 9;
                    StartPage = Math.Max(CurrentPage - (pagesToShow / 2), 1);
                    EndPage = Math.Min(StartPage + pagesToShow - 1, TotalPages);
                }

            }
            catch (Exception ex)
            {
                ViewData["Error"] = ex.Message;
            }
        }
        private string GetRandomImage()
        {
            var picturesPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "pictures");

            var imageFiles = Directory.GetFiles(picturesPath);

            Random random = new Random();

            var randomImage = imageFiles[random.Next(imageFiles.Length)];

            return "/images/pictures/" + Path.GetFileName(randomImage);
        }
    }
}
