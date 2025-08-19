using System;
using PluginFramework.Interfaces;
using PluginFramework.Models;

namespace PluginFramework.Effects
{
    public class Nightify : IImageEffect
    {
        public int Brightness { get; }

        public Nightify(int brightness) => Brightness = brightness;

        public void Apply(Image image) => Console.WriteLine($"Adjusting Brightness {Brightness}%");
    }
}
