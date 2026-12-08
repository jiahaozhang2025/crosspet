using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace CrossPet
{
    static class DesktopApps
    {
        internal static List<string> Candidates(string character, string client, Dictionary<string, object> map, Func<string, string> hostCharacter)
        {
            var entries = (map ?? new Dictionary<string, object>())
                .Where(p => p.Value is string value && !string.IsNullOrWhiteSpace(value)
                    && p.Key.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && p.Key.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
                .Select(p => new { Exe = p.Key.ToLowerInvariant(), Host = (string)p.Value })
                .OrderByDescending(p => p.Exe == "chatgpt.exe").ToList();

            // A model running in Cursor belongs to Cursor even when its own desktop app is also open.
            if (client == "claude-cli") client = "claude-desktop";
            var bound = entries.Where(p => RunningClient.Of(p.Exe, p.Host, true) == client).Select(p => p.Exe).ToList();
            if (bound.Count > 0) return bound;

            // Some integrations have a desktop app with the same name and no entry in windows-apps.json.
            bool CanTryName(string id)
            {
                return !string.IsNullOrWhiteSpace(id) && id.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_')
                    && (map == null || !map.Keys.Contains(id + ".exe", StringComparer.OrdinalIgnoreCase));
            }
            if (client != character && CanTryName(client)) return new List<string> { client.ToLowerInvariant() + ".exe" };
            var result = entries.Where(p => p.Host == character).Select(p => p.Exe).ToList();
            if (CanTryName(character)) result.Add(character.ToLowerInvariant() + ".exe");
            result.AddRange(entries.Where(p => p.Host != character && hostCharacter(p.Host) == character).Select(p => p.Exe));
            return result.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        internal static string FindInstalled(List<string> candidates)
        {
            // AppsFolder covers both Store apps and ordinary Start menu shortcuts.
            // Match whole names and launch the registered entry so Windows handles installation paths and updates.
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application", true));
            dynamic folder = shell.NameSpace("shell:AppsFolder");
            string match = null;
            int best = int.MaxValue;
            foreach (dynamic item in folder.Items())
            {
                try
                {
                    string label = item.Name;
                    int rank = candidates.IndexOf((label ?? "").ToLowerInvariant() + ".exe");
                    int score = rank < 0 ? int.MaxValue : rank * 2;
                    if (score != 0)
                    {
                        string target = item.ExtendedProperty("System.Link.TargetParsingPath") as string;
                        int exeRank = string.IsNullOrEmpty(target) || target.IndexOfAny(Path.GetInvalidPathChars()) >= 0
                            ? -1 : candidates.IndexOf(Path.GetFileName(target).ToLowerInvariant());
                        if (exeRank >= 0 && string.IsNullOrEmpty(item.ExtendedProperty("System.Link.Arguments") as string))
                            score = Math.Min(score, exeRank * 2 + 1);
                    }
                    if (score >= best) continue;
                    string path = item.Path;
                    if (string.IsNullOrEmpty(path)) continue;
                    match = Path.IsPathRooted(path) ? path : @"shell:AppsFolder\" + path;
                    best = score;
                    if (best == 0) break;
                }
                catch (COMException) { } // An uninstalled or inaccessible shortcut may remain in the list.
            }
            return match;
        }
    }
}
