using System;
using PluginFramework.Models;
using PluginFramework.Factory;

namespace PluginFramework
{
    class Program
    {
        static void Main()
        {
            ImageManager manager = new ImageManager();

            Image image1 = new Image("Image1");
            image1.AddEffect(PluginFactory.CreateEffect("resize", "100"));
            image1.AddEffect(PluginFactory.CreateEffect("blur", "2"));
            manager.AddImage(image1);
            image1.ApplyEffects();  
            image1.RevertToOriginal();
            Console.WriteLine();

            Image image2 = new Image("Image2");
            image2.AddEffect(PluginFactory.CreateEffect("resize", "100"));
            //image2.AddEffect(PluginFactory.CreateEffect("forException", "100"));
            manager.AddImage(image2);
            Console.WriteLine();

            Image image3 = new Image("Image3");
            image3.AddEffect(PluginFactory.CreateEffect("resize", "150"));
            image3.AddEffect(PluginFactory.CreateEffect("blur", "5"));
            image3.AddEffect(PluginFactory.CreateEffect("nightify", "50"));
            image3.AddEffect(PluginFactory.CreateEffect("blacknwhite"));
            manager.AddImage(image3);

            manager.ApplyAllEffects();
            Console.WriteLine();

            manager.RevertAll();
        }
    }
}
