using System;
using PluginFramework.Interfaces;
using static System.Net.Mime.MediaTypeNames;

namespace PluginFramework.Models
{
    public class Image
    {
        public string Name { get; }
        public List<IImageEffect> Effects { get; } = new List<IImageEffect>();

        public Image(string name)
        {
            Name = name;
        }

        public void AddEffect(IImageEffect effect)
        {
            if (effect != null)
            {
                Effects.Add(effect);
            }
            else
            {
                Console.WriteLine("Invalid effect. Please provide a valid effect.");
            }
        }

        public void ApplyEffects()
        {
            if (Effects.Any())
            {
                Console.WriteLine($"Applying effects to {Name}:");
                foreach (var effect in Effects)
                    effect.Apply(this);
            }
            else
            {
                Console.WriteLine($"There are no registered changes to {Name}.");
            }
        }

        public void RevertToOriginal()
        {
            if (Effects.Any())
            {
                Effects.Clear();
                Console.WriteLine($"Reverting {Name} to original.");
            }
            else
            {
                Console.WriteLine($"There are no changes made to {Name}.");
            }

        }
    }
}
