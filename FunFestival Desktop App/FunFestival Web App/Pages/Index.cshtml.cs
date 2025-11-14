using ManagerClasses;
using Microsoft.AspNetCore.Mvc;
using Classes;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Hosting;

namespace FunFestival_Web_App.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private FestivalManager festManager;
        public List<Festival> UpComingFestivals;
        public Dictionary<Festival, string> festivalImages = new Dictionary<Festival, string>();

        public IndexModel(ILogger<IndexModel> logger, IWebHostEnvironment _webHostEnvironment)
        {
            _logger = logger;
            this._webHostEnvironment = _webHostEnvironment;
            this.festManager = new FestivalManager(new DBFestival());
        }

        public IActionResult OnGet()
        {
            UpComingFestivals = festManager.GetUpComingFestivals();
            UpComingFestivals.Sort((x, y) => x.StartDate.CompareTo(y.StartDate));
            UpComingFestivals = UpComingFestivals.Take(5).ToList();
            foreach (var festival in UpComingFestivals)
            {
                var photos = festManager.GetPhotosFromDatabase(festival);
                festival.SetPictures(photos);
            }
            return Page();
        }
    }
}