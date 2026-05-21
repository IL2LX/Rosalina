using Rosalina.ext;
using System.Collections.Generic;
using System.IO;

namespace Rosalina
{
    internal class ConfManager
    {
        private static readonly string ConfigPath = $"Settings.db";

        public static bool CustomLoadingMusic = false;
        public static bool Destination_Logs = false;
        public static bool Entering_Room_Logs = false;
        public static bool OSC_Logs = false;
        public static bool OnPlayerJoined_Logs = false;
        public static bool OnPlayerJoined_Logs_OSC = false;
        public static bool OnPlayerLeft_Logs = false;
        public static bool OnPlayerLeft_Logs_OSC = false;
        public static bool Video_PlayBack_Logs = false;
        public static bool Video_PlayBack_Logs_OSC = false;
        public static bool UdonDownloads_Logs = false;
        public static bool VRCCamera_Logs = false;
        public static bool VRCItem_Logs = false;
        public static bool VRCItem_Logs_OSC = false;
        public static bool Discord_Logs = false;
        public static bool AvatarManager_Logs = false;
        public static bool AvatarManager_Logs_OSC = false;

        public static void LoadConfig()
        {
            if (!File.Exists(ConfigPath))
            {
                CLog.Log("<color=#34e5eb>Config", "Creating config file...");
                SaveConfig();
            }
            var lines = File.ReadAllLines(ConfigPath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || !line.Contains("="))
                    continue;
                var split = line.Split(new[] { '=' }, 2);
                if (split.Length != 2)
                    continue;
                string key = split[0].Trim();
                string value = split[1].Trim();
                bool boolVal = value.ToLower() == "true" || value == "1";
                switch (key)
                {
                    case "CustomLoadingMusic":
                        CustomLoadingMusic = boolVal;
                        break;
                    case "Destination_Logs":
                        Destination_Logs = boolVal;
                        break;
                    case "Entering_Room_Logs":
                        Entering_Room_Logs = boolVal;
                        break;
                    case "OSC_Logs":
                        OSC_Logs = boolVal;
                        break;
                    case "OnPlayerJoined_Logs":
                        OnPlayerJoined_Logs = boolVal;
                        break;
                    case "OnPlayerJoined_Logs_OSC":
                        OnPlayerJoined_Logs_OSC = boolVal;
                        break;
                    case "OnPlayerLeft_Logs":
                        OnPlayerLeft_Logs = boolVal;
                        break;
                    case "OnPlayerLeft_Logs_OSC":
                        OnPlayerLeft_Logs_OSC = boolVal;
                        break;
                    case "Video_PlayBack_Logs":
                        Video_PlayBack_Logs = boolVal;
                        break;
                    case "UdonDownloads_Logs":
                        UdonDownloads_Logs = boolVal;
                        break;
                    case "VRCCamera_Logs":
                        VRCCamera_Logs = boolVal;
                        break;
                    case "VRCItem_Logs":
                        VRCItem_Logs = boolVal;
                        break;
                    case "VRCItem_Logs_OSC":
                        VRCItem_Logs_OSC = boolVal;
                        break;
                    case "Discord_Logs":
                        Discord_Logs = boolVal;
                        break;
                    case "AvatarManager_Logs":
                        AvatarManager_Logs = boolVal;
                        break;
                    case "AvatarManager_Logs_OSC":
                        AvatarManager_Logs_OSC = boolVal;
                        break;
                }
            }
            CLog.Log("<color=#34e5eb>Config", "Config loaded.");
        }

        public static void SaveConfig()
        {
            List<string> lines = new List<string>
            {
                $"Destination_Logs={Destination_Logs}",
                $"CustomLoadingMusic={CustomLoadingMusic}",
                $"Entering_Room_Logs={Entering_Room_Logs}",
                $"OSC_Logs={OSC_Logs}",
                $"OnPlayerJoined_Logs={OnPlayerJoined_Logs}",
                $"OnPlayerJoined_Logs_OSC={OnPlayerJoined_Logs_OSC}",
                $"OnPlayerLeft_Logs={OnPlayerLeft_Logs}",
                $"OnPlayerLeft_Logs_OSC={OnPlayerLeft_Logs_OSC}",
                $"Video_PlayBack_Logs={Video_PlayBack_Logs}",
                $"UdonDownloads_Logs={UdonDownloads_Logs}",
                $"VRCCamera_Logs={VRCCamera_Logs}",
                $"VRCItem_Logs={VRCItem_Logs}",
                $"VRCItem_Logs_OSC={VRCItem_Logs_OSC}",
                $"Discord_Logs={Discord_Logs}",
                $"AvatarManager_Logs={AvatarManager_Logs}",
                $"AvatarManager_Logs_OSC={AvatarManager_Logs_OSC}",
            };
            File.WriteAllLines(ConfigPath, lines);
            CLog.Log("<color=#34e5eb>Config", "Config saved.");
        }
    }
}
