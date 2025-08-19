using System;
using PluginFramework.Interfaces;
using PluginFramework.Models;

namespace PluginFramework.Effects
{
    public class BlackNWhite : IImageEffect
    {
        public void Apply(Image image) => Console.WriteLine("Converting to Black and White");
    }
}
