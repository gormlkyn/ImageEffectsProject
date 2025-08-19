using System;
using PluginFramework.Interfaces;

namespace PluginFramework.Factory
{
    public static class PluginFactory
    {
        private static readonly Dictionary<string, Func<string, IImageEffect>> parameterizedPlugins
            = new(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, Func<IImageEffect>> parameterlessPlugins
            = new(StringComparer.OrdinalIgnoreCase);

        static PluginFactory()
        {
            RegisterPlugin("resize", param =>
            {
                if (int.TryParse(param, out int size))
                    return new Effects.Resize(size);
                throw new ArgumentException($"Invalid parameter for Resize: {param}.");
            });

            RegisterPlugin("blur", param =>
            {
                if (int.TryParse(param, out int intensity))
                    return new Effects.Blur(intensity);
                throw new ArgumentException($"Invalid parameter for Blur: {param}.");
            });

            RegisterPlugin("nightify", param =>
            {
                if (int.TryParse(param, out int brightness))
                    return new Effects.Nightify(brightness);
                throw new ArgumentException($"Invalid parameter for Nightify: {param}.");
            });

            RegisterPlugin("blacknwhite", () => new Effects.BlackNWhite());
        }

        
        public static void RegisterPlugin(string name, Func<string, IImageEffect> factory)
        {
            parameterizedPlugins[name] = factory;
        }

        
        public static void RegisterPlugin(string name, Func<IImageEffect> factory)
        {
            parameterlessPlugins[name] = factory;
        }

        public static IImageEffect CreateEffect(string name, string param = null)
        {
            if (!string.IsNullOrEmpty(param) && parameterizedPlugins.ContainsKey(name))
                return parameterizedPlugins[name](param);

            if (parameterlessPlugins.ContainsKey(name))
                return parameterlessPlugins[name]();

            throw new Exception($"Effect '{name}' not found in plugin registry.");
        }
    }
}
