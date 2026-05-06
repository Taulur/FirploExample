using Beauty_Salon.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Beauty_Salon.Services
{
    public class ServiceService
    {
        private BeautySalonContext _dbContext;

        public ServiceService()
        {
            _dbContext = new BeautySalonContext();
        }

        public List<Service> GetAll()
        {
            return _dbContext.Services.Include(s => s.ServiceClients).Include(s => s.Picture).ToList();
        }

        public void Update(Service service)
        {
            var existingService = _dbContext.Services.FirstOrDefault(s => s.Id == service.Id);
            if (existingService != null)
            {
                _dbContext.Entry(existingService).CurrentValues.SetValues(service);
                _dbContext.SaveChanges();
            }
        }
        public void Add(Service service)
        {
            _dbContext.Add(service);
            _dbContext.SaveChanges();
        }
        public void Delete(int id)
        {
            var existingService = _dbContext.Services.FirstOrDefault(s => s.Id == id);
            if (existingService != null)
            {
                _dbContext.Remove(existingService);
                _dbContext.SaveChangesAsync();
            }
        }

    }
}
