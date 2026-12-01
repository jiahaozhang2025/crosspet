using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace CrossPet
{
    internal static class English
    {
        private static readonly Dictionary<string, object> catalog =
            Store.ReadJson(Path.Combine(Store.Install, "web", "english.json")) ?? new Dictionary<string, object>();
        private static readonly Dictionary<char, string[]> fragments = catalog.Keys.Where(k => k.Length > 1)
            .GroupBy(k => k[0]).ToDictionary(g => g.Key, g => g.OrderByDescending(k => k.Length).ToArray());

        public static string Text(string value)
        {
            if (string.IsNullOrEmpty(value) || !value.Any(c => c >= '\u3400' && c <= '\u9fff')) return value;
            if (catalog.TryGetValue(value, out var result)) return result as string ?? value;
            var output = new StringBuilder();
            for (int i = 0; i < value.Length;)
            {
                var match = fragments.TryGetValue(value[i], out var keys) ? keys.FirstOrDefault(k =>
                    i + k.Length <= value.Length && string.CompareOrdinal(value, i, k, 0, k.Length) == 0) : null;
                if (match == null) { output.Append(value[i++]); continue; }
                output.Append(catalog[match]);
                i += match.Length;
            }
            return output.ToString();
        }

        public static MessageBoxResult Show(string text, string caption, MessageBoxButton buttons = MessageBoxButton.OK,
            MessageBoxImage icon = MessageBoxImage.None) => MessageBox.Show(Text(text), Text(caption), buttons, icon);
    }
}
