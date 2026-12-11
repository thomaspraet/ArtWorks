using ArtWorks.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtWorks.Business.Services.IServices
{
    public interface IArtistService
    {
        Task<Artist?> GetArtistByIdAsync(int id);
        Task<IEnumerable<Artist>> GetAllArtistsAsync();
        Task<Artist> CreateArtistAsync(Artist artist);
        Task EditArtistAsync(Artist artist);
        Task DeleteArtistAsync(int id);
    }
}
