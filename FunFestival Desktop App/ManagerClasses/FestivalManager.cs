using Classes;
using Interfaces;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagerClasses
{
    public class FestivalManager
    {
        private IDBFestival _festival;

        public FestivalManager(IDBFestival festival)
        {
            this._festival = festival;
        }
        public List<Festival> GetUpComingFestivals()
        {
            return _festival.GetUpComingFestivals();
        }

        public bool CreateFestival(Festival festival)
        {
            return _festival.CreateFestival(festival);
        }

        public List<Festival> GetFestivals(int pageNumber, int offset)
        {
            return _festival.GetActiveFestivalsByPages(pageNumber, offset);
        }
        public List<Festival> GetFestivalsByNumberPerPage(int numberPerPage, int pageNumber)
        {
            throw new NotImplementedException();
        }
        public List<Festival> SearchFestivalByName(string name)
        {
            return _festival.SearchFestivalByName(name);
        }

        public List<byte[]> GetPhotosFromDatabase(Festival festival)
        {
            return _festival.GetPhotosFromDatabase(festival);
        }
        public int GetFestivalsNumber()
        {
            return _festival.GetFestivalsNumber();
        }
        //public Festival GetFestivalByID(Guid id)
        //{
        //    return _festival.GetFestivalByID(id);
        //}

        //public Festival UpdateFestival(Festival festival)
        //{
        //    return _festival.UpdateFestival(festival);
        //}
        public Image BytesToImage(byte[] imageByte)
        {
            using (var ms = new MemoryStream(imageByte))
            {
                return Image.FromStream(ms);
            }
        }
    }
}
