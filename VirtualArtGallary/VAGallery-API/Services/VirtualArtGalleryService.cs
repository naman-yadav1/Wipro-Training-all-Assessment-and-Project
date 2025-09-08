using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using VirtualArtGalleryAPI.Data;
using VAGallery_API.Models;
using VAGallery_API.Exceptions;

namespace VAGallery_API.Services
{
    public class VirtualArtGalleryService : IVirtualArtGalleryService
    {
        private readonly VirtualArtGalleryContext _context;

        public VirtualArtGalleryService(VirtualArtGalleryContext context)
        {
            _context = context;
        }

        // Add new artwork to DB
        public async Task<bool> AddArtworkAsync(Artwork artwork)
        {
            await _context.Artwork.AddAsync(artwork);
            return await _context.SaveChangesAsync() > 0;
        }

        // Update existing artwork details
        public async Task<bool> UpdateArtworkAsync(Artwork artwork)
        {
            var existingArtwork = await _context.Artwork.FindAsync(artwork.ArtworkID);
            if (existingArtwork == null)
            {
                throw new ArtWorkNotFoundException($"Artwork with ID {artwork.ArtworkID} not found.");
            }

            // Update fields (you can also consider using _context.Artworks.Update(artwork))
            existingArtwork.Title = artwork.Title;
            existingArtwork.Description = artwork.Description;
            existingArtwork.Medium = artwork.Medium;
            existingArtwork.CreationDate = artwork.CreationDate;
            // Update other fields if any

            return await _context.SaveChangesAsync() > 0;
        }

        // Remove artwork by ID
        public async Task<bool> RemoveArtworkAsync(int artworkId)
        {
            var artwork = await _context.Artwork.FindAsync(artworkId);
            if (artwork == null)
                throw new ArtWorkNotFoundException($"Artwork with ID {artworkId} not found.");

            _context.Artwork.Remove(artwork);
            return await _context.SaveChangesAsync() > 0;
        }

        // Get artwork details by ID including Artist details
        public async Task<Artwork> GetArtworkByIdAsync(int artworkId)
        {
            var artwork = await _context.Artwork
                .Include(a => a.Artist)
                .FirstOrDefaultAsync(a => a.ArtworkID == artworkId);

            if (artwork == null)
                throw new ArtWorkNotFoundException($"Artwork with ID {artworkId} not found.");

            return artwork;
        }

        // Search artworks by keyword in Title or Description
        public async Task<IEnumerable<Artwork>> SearchArtworksAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                // Return all artworks if keyword is empty or null
                return await _context.Artwork
                    .Include(a => a.Artist)
                    .ToListAsync();
            }

            return await _context.Artwork
                .Where(a =>
                    a.Title.Contains(keyword) ||
                    a.Description.Contains(keyword))
                .Include(a => a.Artist)
                .ToListAsync();
        }

        // Add an artwork to user's favorite list
        public async Task<bool> AddArtworkToFavoriteAsync(int userId, int artworkId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new UserNotFoundException($"User with ID {userId} not found.");

            var artwork = await _context.Artwork.FindAsync(artworkId);
            if (artwork == null)
                throw new ArtWorkNotFoundException($"Artwork with ID {artworkId} not found.");

            var existingFav = await _context.UserFavoriteArtworks
                .FindAsync(userId, artworkId);

            if (existingFav != null)
                return false; // Already favorite

            _context.UserFavoriteArtworks.Add(new UserFavoriteArtwork
            {
                UserID = userId,
                ArtworkID = artworkId
            });

            return await _context.SaveChangesAsync() > 0;
        }

        // Remove an artwork from user's favorite list
        public async Task<bool> RemoveArtworkFromFavoriteAsync(int userId, int artworkId)
        {
            var fav = await _context.UserFavoriteArtworks.FindAsync(userId, artworkId);
            if (fav == null)
                throw new ArtWorkNotFoundException($"Favorite relationship for UserID {userId} and ArtworkID {artworkId} not found.");

            _context.UserFavoriteArtworks.Remove(fav);
            return await _context.SaveChangesAsync() > 0;
        }

        // Get list of favorite artworks for a user including artist info
        public async Task<IEnumerable<Artwork>> GetUserFavoriteArtworksAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new UserNotFoundException($"User with ID {userId} not found.");

            return await _context.UserFavoriteArtworks
                .Where(fav => fav.UserID == userId)
                .Select(fav => fav.Artwork)
                .Include(a => a.Artist)
                .ToListAsync();
        }
    }
}
