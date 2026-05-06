using Beauty_Salon.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beauty_Salon.Services
{
    public class PictureService
    {
        private BeautySalonContext _dbContext;

        public PictureService()
        {
            _dbContext = new BeautySalonContext();
        }

        public List<Picture> GetAll()
        {
            return _dbContext.Pictures.ToList();
        }

    }
}
