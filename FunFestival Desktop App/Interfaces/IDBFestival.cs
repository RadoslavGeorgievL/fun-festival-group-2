using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IDBFestival
    {
        public int GetFestivalsNumber();
        public bool CreateFestival(Festival festival);
        public List<Festival> GetActiveFestivalsByPages(int pageNumber, int offset);
        public List<Festival> SearchFestivalByName(string name);
        public void SavePhotoToDatabase(Guid festivalID, List<byte[]> photoBinarys);

        public void RemovePhotoFromDatabase(Guid festivalID, byte[] photoBinary);

        public List<byte[]> GetPhotosFromDatabase(Festival festival);

        public List<Festival> GetUpComingFestivals();
    }
}
