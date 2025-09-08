using System;
using System.Collections.Generic;

namespace VAGallery_API.Models
{
    public class Artist
    {
        public int ArtistID { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Nationality { get; set; }
        public string Website { get; set; }
        public string ContactInfo { get; set; }

        // Navigation property - One artist can create many artworks
        public ICollection<Artwork> Artworks { get; set; }
        
        // One artist can curate multiple galleries
        public ICollection<Gallery> Galleries { get; set; }
    }
}
