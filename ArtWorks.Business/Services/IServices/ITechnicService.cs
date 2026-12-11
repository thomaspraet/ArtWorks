using ArtWorks.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtWorks.Business.Services.IServices
{
    public interface ITechnicService
    {
        Task<Technic?> GetTechnicByIdAsync(int id);
        Task<IEnumerable<Technic>> GetAllTechnicsAsync();
        Task<Technic> CreateTechnicAsync(Technic technic);
        Task EditTechnicAsync(Technic technic);
        Task DeleteTechnicAsync(int id);
    }
}
