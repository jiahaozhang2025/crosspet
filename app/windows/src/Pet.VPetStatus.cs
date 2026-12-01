using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CrossPet
{
    sealed partial class Pet
    {
        // A previous VPet-Agent installation can supply aggregate status for sessions
        // already running, including SSH. CrossPet's own hook data takes priority.
        private readonly Dictionary<string, string> previousAgentPose = new Dictionary<string, string>();

        private void ReadVPetStatus()
        {
            if (!ready || Paused || (!Store.Flag("useVPetStatus") && previousAgentPose.Count == 0)) return;
            string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VPetChatWork");
            ReadVPetStatus("gpt", Path.Combine(root, "events", "online"));
            ReadVPetStatus("claude", Path.Combine(root, "Claude", "events", "online"));
        }

        private void ReadVPetStatus(string id, string path)
        {
            var now = DateTime.UtcNow;
            if (now - File.GetLastWriteTimeUtc(Path.Combine(Store.State, id + "-state.json")) < TimeSpan.FromMinutes(2))
            {
                previousAgentPose.Remove(id);
                return;
            }
            string pose = null;
            if (Store.Flag("useVPetStatus") && now - File.GetLastWriteTimeUtc(path) < TimeSpan.FromSeconds(20))
            {
                var activity = Store.ReadJson(path);
                if (activity != null && activity.TryGetValue("mode", out var mode) && mode as string == "agent" &&
                    activity.TryGetValue("activity", out var state))
                {
                    switch (state as string)
                    {
                        case "Awaiting": pose = "asking"; break;
                        case "Ready": pose = activity.TryGetValue("waiting_sessions", out var count) && Convert.ToInt32(count) > 0 ? "asking" : "idle"; break;
                        case "Coding": case "Reply": pose = "writing"; break;
                        case "Command": pose = "running"; break;
                        case "Tool": pose = "reading"; break;
                        case "Output": case "Thinking": pose = "thinking"; break;
                        case "Done": pose = "happy"; break;
                    }
                }
            }
            previousAgentPose.TryGetValue(id, out var previous);
            if (pose == null && previous == null || pose == previous) return;
            if (pose == null) previousAgentPose.Remove(id);
            else previousAgentPose[id] = pose;
            pose = pose ?? "idle";
            var stateJson = Store.Json.Serialize(new { pose, ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds(), @event = "VPetAgent" });
            Js($"applyCharState({Q(id)}, {stateJson})");
            charStates[id] = (stateJson, pose, now);
            if (CompanionsForwarding)
                foreach (var companion in companions.Values.Where(c => c.Character == id)) companion.ApplyState(stateJson, pose);
            if (pose != "idle") Store.Log($"VPet-Agent: {id} / {pose}");
        }
    }
}
