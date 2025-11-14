using Classes;
using Microsoft.AspNetCore.Mvc;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Classes.location;
using Microsoft.AspNetCore.Hosting;
using DataAnalyzer;
using System.IO;

namespace FunFestival_Web_App.Pages
{
    public class FestivalDetailModel : PageModel
    {
        public Festival Festival { get; set; }

        public List<byte[]> photos { get; set; }

        public List<CampingSpot> CampingSpots { get; set; }

        public List<Stand> Stands { get; set; }

        public List<LocationSpace> Locations { get; set; }

        public DBFestival DBFestival { get; set; }

        public DBLocationSpace DBLocationSpace { get; set; }

        public DBRestaurant DBRestaurant { get; set; }

        public List<string> ImageUrl { get; set; }

        private readonly IWebHostEnvironment _webHostEnvironment;

        public FestivalDetailModel(DBFestival DBFestival, DBLocationSpace dBLocationSpace, DBRestaurant dB, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            this.DBFestival = DBFestival;
            DBLocationSpace = dBLocationSpace;
            DBRestaurant = dB;
        }
        public void OnGet(Guid FestivalID)
        {
            Festival = DBFestival.GetFestivalByID(FestivalID);
            photos = DBFestival.GetPhotosFromDatabase(Festival);
            Locations = new List<LocationSpace>();
            CampingSpots = new List<CampingSpot>();
            Stands = new List<Stand>();
            SavePhotosToServer(photos, FestivalID);
            ImageUrl = GetAllImages ();
            foreach (Guid i in Festival.LocationIDs)
            {
                var ls = DBLocationSpace.GetLocationByID(i);
                Locations.Add(ls);
                var campingSpots = DBLocationSpace.GetCampingSpotsByLocationID(i);
                CampingSpots.AddRange(campingSpots);
                var Stands = DBLocationSpace.GetStandsByLocationID(i);
                this.Stands.AddRange(Stands);
            }
            //CleanTemporaryFiles();
        }

        private void SavePhotosToServer(List<byte[]> photos, Guid id)
        {
            string imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "temporary");

            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }

            for (int i = 0; i < photos.Count; i++)
            {
                var pictureBytes = photos[i];
                string fileName = $"photo_{i + 2}" + id + ".jpg";
                string filePath = Path.Combine(imagesFolder, fileName);

                System.IO.File.WriteAllBytes(filePath, pictureBytes);
            }
        }

        private List<string> GetAllImages()
        {
            var picturesPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "temporary");

            var imageFiles = Directory.GetFiles(picturesPath);

            List<string> imagePaths = new List<string>();

            foreach (var imageFile in imageFiles)
            {
                imagePaths.Add("/images/temporary/" + Path.GetFileName(imageFile));
            }

            return imagePaths;
        }

        private void CleanTemporaryFiles()
        {
            string imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "temporary");

            if (Directory.Exists(imagesFolder))
            {
                var files = Directory.GetFiles(imagesFolder);

                foreach (var file in files)
                {
                    System.IO.File.Delete(file);
                }
            }
        }
    }
}
