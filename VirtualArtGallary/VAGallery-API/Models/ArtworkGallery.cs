namespace VAGallery_API.Models
{
    public class ArtworkGallery
    {
        public int ArtworkID { get; set; }
        public Artwork Artwork { get; set; }

        public int GalleryID { get; set; }
        public Gallery Gallery { get; set; }
    }
}
