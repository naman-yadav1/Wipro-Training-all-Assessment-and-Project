using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VAGallery_API.Services;
using VAGallery_API.Models;

namespace VAGallery_API.MainApp
{
    public class MainModule
    {
        private readonly IVirtualArtGalleryService _service;

        public MainModule(IVirtualArtGalleryService service)
        {
            _service = service;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Virtual Art Gallery Menu ===");
                Console.WriteLine("1. Add Artwork");
                Console.WriteLine("2. Update Artwork");
                Console.WriteLine("3. Remove Artwork");
                Console.WriteLine("4. Search Artworks");
                Console.WriteLine("5. Manage User Favorites");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice: ");

                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await AddArtworkAsync();
                            break;
                        case "2":
                            await UpdateArtworkAsync();
                            break;
                        case "3":
                            await RemoveArtworkAsync();
                            break;
                        case "4":
                            await SearchArtworksAsync();
                            break;
                        case "5":
                            await UserFavoritesMenuAsync();
                            break;
                        case "6":
                            Console.WriteLine("Exiting...");
                            return;
                        default:
                            Console.WriteLine("Invalid option. Press any key...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private async Task AddArtworkAsync()
        {
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Description: ");
            string description = Console.ReadLine();

            Console.Write("Enter Medium: ");
            string medium = Console.ReadLine();

            var artwork = new Artwork
            {
                Title = title,
                Description = description,
                Medium = medium,
                CreationDate = DateTime.Now
                // TODO: Set other properties like ArtistID if required
            };

            bool success = await _service.AddArtworkAsync(artwork);
            Console.WriteLine(success ? "Artwork added successfully." : "Failed to add artwork.");
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private async Task UpdateArtworkAsync()
        {
            Console.Write("Enter Artwork ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int artworkId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var artwork = await _service.GetArtworkByIdAsync(artworkId);
            if (artwork == null)
            {
                Console.WriteLine("Artwork not found. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Current Title: {artwork.Title}");
            Console.Write("Enter new Title (leave blank to keep current): ");
            string title = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(title))
                artwork.Title = title;

            Console.WriteLine($"Current Description: {artwork.Description}");
            Console.Write("Enter new Description (leave blank to keep current): ");
            string description = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(description))
                artwork.Description = description;

            Console.WriteLine($"Current Medium: {artwork.Medium}");
            Console.Write("Enter new Medium (leave blank to keep current): ");
            string medium = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(medium))
                artwork.Medium = medium;

            bool success = await _service.UpdateArtworkAsync(artwork);
            Console.WriteLine(success ? "Artwork updated successfully." : "Failed to update artwork.");
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private async Task RemoveArtworkAsync()
        {
            Console.Write("Enter Artwork ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int artworkId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            bool success = await _service.RemoveArtworkAsync(artworkId);
            Console.WriteLine(success ? "Artwork removed successfully." : "Failed to remove artwork.");
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private async Task SearchArtworksAsync()
        {
            Console.Write("Enter keyword to search artworks: ");
            string keyword = Console.ReadLine();

            IEnumerable<Artwork> results = await _service.SearchArtworksAsync(keyword ?? string.Empty);

            var artworkList = results == null ? new List<Artwork>() : new List<Artwork>(results);

            if (artworkList.Count == 0)
            {
                Console.WriteLine("No artworks found.");
            }
            else
            {
                Console.WriteLine($"Found {artworkList.Count} artworks:");
                foreach (var artwork in artworkList)
                {
                    Console.WriteLine($"ID: {artwork.ArtworkID}, Title: {artwork.Title}, Medium: {artwork.Medium}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private async Task UserFavoritesMenuAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== User Favorites Menu ===");
                Console.WriteLine("1. Add Artwork to Favorites");
                Console.WriteLine("2. Remove Artwork from Favorites");
                Console.WriteLine("3. List Favorite Artworks");
                Console.WriteLine("4. Back to Main Menu");
                Console.Write("Enter choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await AddArtworkToFavoritesAsync();
                        break;
                    case "2":
                        await RemoveArtworkFromFavoritesAsync();
                        break;
                    case "3":
                        await ListFavoriteArtworksAsync();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private async Task AddArtworkToFavoritesAsync()
        {
            Console.Write("Enter User ID: ");
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine("Invalid User ID. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Artwork ID to add to favorites: ");
            if (!int.TryParse(Console.ReadLine(), out int artworkId))
            {
                Console.WriteLine("Invalid Artwork ID. Press any key...");
                Console.ReadKey();
                return;
            }

            bool success = await _service.AddArtworkToFavoriteAsync(userId, artworkId);
            Console.WriteLine(success ? "Added to favorites." : "Failed to add to favorites or already a favorite.");
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private async Task RemoveArtworkFromFavoritesAsync()
        {
            Console.Write("Enter User ID: ");
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine("Invalid User ID. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter Artwork ID to remove from favorites: ");
            if (!int.TryParse(Console.ReadLine(), out int artworkId))
            {
                Console.WriteLine("Invalid Artwork ID. Press any key...");
                Console.ReadKey();
                return;
            }

            bool success = await _service.RemoveArtworkFromFavoriteAsync(userId, artworkId);
            Console.WriteLine(success ? "Removed from favorites." : "Failed to remove from favorites.");
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }

        private async Task ListFavoriteArtworksAsync()
        {
            Console.Write("Enter User ID to list favorite artworks: ");
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine("Invalid User ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var favorites = await _service.GetUserFavoriteArtworksAsync(userId);

            var favoriteList = favorites == null ? new List<Artwork>() : new List<Artwork>(favorites);

            if (favoriteList.Count == 0)
            {
                Console.WriteLine("No favorite artworks found for this user.");
            }
            else
            {
                Console.WriteLine("Favorite Artworks:");
                foreach (var artwork in favoriteList)
                {
                    Console.WriteLine($"ID: {artwork.ArtworkID}, Title: {artwork.Title}, Medium: {artwork.Medium}");
                }
            }
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
    }
}
