using PluginFramework.Models;

namespace PluginFramework
{
    public class ImageManager
    {
        private readonly List<Image> images = new List<Image>();

        public void AddImage(Image image)
        {
            if (image != null)
            {
                images.Add(image);
            }
            else
            {
                Console.WriteLine("Please provide a valid image.");
            }
        }

        public void ApplyAllEffects()
        {
            Console.WriteLine("Applying all effects");
            foreach (var image in images)
                image.ApplyEffects();
        }

        public void RevertAll()
        {
            Console.WriteLine("Reverting all effects");
            foreach (var image in images)
                image.RevertToOriginal();
        }

        public IEnumerable<Image> GetAllImages() => images;
    }
}
