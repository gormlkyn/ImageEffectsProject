using System;
using PluginFramework.Interfaces;
using PluginFramework.Models;

namespace PluginFramework.Effects
{
    public class Blur : IImageEffect
    {
        public int Intensity { get; }

        public Blur(int intensity) => Intensity = intensity;

        public void Apply(Image image) => Console.WriteLine($"Blur with intensity {Intensity}");
    }
}
