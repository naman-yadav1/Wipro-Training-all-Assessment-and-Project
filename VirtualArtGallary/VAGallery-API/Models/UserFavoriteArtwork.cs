namespace VAGallery_API.Models
{
    public class UserFavoriteArtwork
    {
        public int UserID { get; set; }
        public User User { get; set; }

        public int ArtworkID { get; set; }
        public Artwork Artwork { get; set; }
    }
}
