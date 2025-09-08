using System.Collections.Generic;
using System.Threading.Tasks;
using VAGallery_API.Models;

namespace VAGallery_API.Services
{
    public interface IVirtualArtGalleryService
    {
        // Artwork Management
        Task<bool> AddArtworkAsync(Artwork artwork);
        Task<bool> UpdateArtworkAsync(Artwork artwork);
        Task<bool> RemoveArtworkAsync(int artworkId);
        Task<Artwork> GetArtworkByIdAsync(int artworkId);
        Task<IEnumerable<Artwork>> SearchArtworksAsync(string keyword);

        // User Favorites Management
        Task<bool> AddArtworkToFavoriteAsync(int userId, int artworkId);
        Task<bool> RemoveArtworkFromFavoriteAsync(int userId, int artworkId);
        Task<IEnumerable<Artwork>> GetUserFavoriteArtworksAsync(int userId);
    }
}
