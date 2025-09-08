using Microsoft.EntityFrameworkCore;
using VAGallery_API.Models;

namespace VirtualArtGalleryAPI.Data
{
    public class VirtualArtGalleryContext : DbContext
    {
        public VirtualArtGalleryContext(DbContextOptions<VirtualArtGalleryContext> options) 
            : base(options)
        {
        }

        public DbSet<Artwork> Artwork { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<UserFavoriteArtwork> UserFavoriteArtworks { get; set; }
        public DbSet<ArtworkGallery> ArtworkGalleries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set primary keys
            modelBuilder.Entity<Artwork>().HasKey(a => a.ArtworkID);
            modelBuilder.Entity<Artist>().HasKey(a => a.ArtistID);
            modelBuilder.Entity<User>().HasKey(u => u.UserID);
            modelBuilder.Entity<Gallery>().HasKey(g => g.GalleryID);

            // Configure UserFavoriteArtwork (Many-to-Many: User <-> Artwork)
            modelBuilder.Entity<UserFavoriteArtwork>()
                .HasKey(ufa => new { ufa.UserID, ufa.ArtworkID });
            modelBuilder.Entity<UserFavoriteArtwork>()
                .HasOne(ufa => ufa.User)
                .WithMany(u => u.FavoriteArtworks)
                .HasForeignKey(ufa => ufa.UserID);
            modelBuilder.Entity<UserFavoriteArtwork>()
                .HasOne(ufa => ufa.Artwork)
                .WithMany()
                .HasForeignKey(ufa => ufa.ArtworkID);

            // Configure ArtworkGallery (Many-to-Many: Artwork <-> Gallery)
            modelBuilder.Entity<ArtworkGallery>()
                .HasKey(ag => new { ag.ArtworkID, ag.GalleryID });
            modelBuilder.Entity<ArtworkGallery>()
                .HasOne(ag => ag.Artwork)
                .WithMany()
                .HasForeignKey(ag => ag.ArtworkID);
            modelBuilder.Entity<ArtworkGallery>()
                .HasOne(ag => ag.Gallery)
                .WithMany(g => g.Artworks)
                .HasForeignKey(ag => ag.GalleryID);

            // Configure one-to-many: Artwork -> Artist
            modelBuilder.Entity<Artwork>()
                .HasOne(a => a.Artist)
                .WithMany(ar => ar.Artworks)
                .HasForeignKey(a => a.ArtistID);

            // Configure one-to-many: Gallery -> Artist (Curator)
            modelBuilder.Entity<Gallery>()
                .HasOne(g => g.Curator) //navigation property Artist
                .WithMany(ar => ar.Galleries) //collection navigation property
                .HasForeignKey(g => g.CuratorArtistID)
                .OnDelete(DeleteBehavior.Restrict); // Avoid cascading delete

            // Additional configurations as needed (e.g., table names, constraints)
        }
    }
}
