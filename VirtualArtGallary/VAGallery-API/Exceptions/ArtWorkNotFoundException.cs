using System;

namespace VAGallery_API.Exceptions
{
    public class ArtWorkNotFoundException : Exception
    {
        public ArtWorkNotFoundException() : base("Artwork not found with the specified ID.")
        {
        }

        public ArtWorkNotFoundException(string message) : base(message)
        {
        }

        public ArtWorkNotFoundException(string message, Exception inner) : base(message, inner)
        {
        }
    }
}
