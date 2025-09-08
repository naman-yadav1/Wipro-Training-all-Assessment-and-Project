using System;
using System.Collections.Generic;

namespace VAGallery_API.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string ProfilePicture { get; set; }

        // Navigation property for favorite artworks (many-to-many)
        public ICollection<UserFavoriteArtwork> FavoriteArtworks { get; set; }
    }
}
