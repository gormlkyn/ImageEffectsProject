using System;
using PluginFramework.Interfaces;
using PluginFramework.Models;

namespace PluginFramework.Effects
{
    public class Resize : IImageEffect
    {
        public int Size { get; }

        public Resize(int size) => Size = size;

        public void Apply(Image image) => Console.WriteLine($"Resize to {Size} pixels");
    }
}
