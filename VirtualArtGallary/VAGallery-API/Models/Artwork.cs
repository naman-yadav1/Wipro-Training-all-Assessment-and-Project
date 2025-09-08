using System;

namespace VAGallery_API.Models
{
    public class Artwork
    {
        public int ArtworkID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? CreationDate { get; set; }
        public string Medium { get; set; }
        public string ImageURL { get; set; }

        // Foreign key to Artist
        public int ArtistID { get; set; }
        public Artist Artist { get; set; }

        // Navigation properties to many-to-many relations can be set up with join entities if needed
    }
}
