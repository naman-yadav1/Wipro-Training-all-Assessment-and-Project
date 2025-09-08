using System.Collections.Generic;

namespace VAGallery_API.Models
{
    public class Gallery
    {
        public int GalleryID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string OpeningHours { get; set; }
        public int CuratorArtistID { get; set; } // ArtistID who curates this gallery

        // Navigation property to curator
        public Artist Curator { get; set; }

        // Many-to-many with artworks can be modeled with join entities
        public ICollection<ArtworkGallery> Artworks { get; set; }
    }
}
