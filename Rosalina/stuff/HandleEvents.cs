using Rosalina.ext;
using Rosalina.stuff;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Rosalina
{
    internal static class HandleEvents
    {
        private const string urlPattern = @"(https?://[^\s]+)";
        private static int oscPort = 9000;
        public static ChatBoxManager chatBox = new ChatBoxManager();
        private static readonly Dictionary<string, string> _dictionary = new Dictionary<string, string>();
        internal static void display(List<string> lines)
        {
            foreach (var line in lines)
            {
                if (line.Contains("Destination set: "))
                {
                    var msg = line.Split(new[] { "Destination set: " }, StringSplitOptions.None)[1];
                    if (ConfManager.Destination_Logs) { CLog.Log("<color=#03d3fc>InstanceManager", $"Instance Link:{msg}"); }
                    CustomLoadingSound.Play();
                }
                else if (line.Contains("OnPlayerJoined "))
                {
                    string after = line.Split(new[] { "OnPlayerJoined " }, StringSplitOptions.None)[1];
                    int openParen = after.LastIndexOf('(');
                    int closeParen = after.LastIndexOf(')');
                    if (openParen == -1 || closeParen == -1 || closeParen <= openParen)
                        return;
                    string userId = after.Substring(openParen + 1, closeParen - openParen - 1);
                    string userNamePart = after.Substring(0, openParen);
                    string userName = userNamePart.Trim().TrimStart('-').TrimEnd('-').Trim();
                    UserCache.CacheUser(userId, userName);
                    if (ConfManager.OnPlayerJoined_Logs) { CLog.Log("<color=#03fc03>OnPlayerJoined", $"{userName} ({userId})"); }
                    if (ConfManager.OnPlayerJoined_Logs_OSC) { chatBox.EnqueueMessage($"[P+]:{userName}\n({userId})"); }
                }
                else if (line.Contains("OnPlayerLeft "))
                {
                    string after = line.Split(new[] { "OnPlayerLeft " }, StringSplitOptions.None)[1];
                    int openParen = after.LastIndexOf('(');
                    int closeParen = after.LastIndexOf(')');
                    if (openParen == -1 || closeParen == -1 || closeParen <= openParen)
                        return;
                    string userId = after.Substring(openParen + 1, closeParen - openParen - 1);
                    string userNamePart = after.Substring(0, openParen);
                    string userName = userNamePart.Trim().TrimStart('-').TrimEnd('-').Trim();
                    UserCache.RemoveUser(userName);
                    if (ConfManager.OnPlayerLeft_Logs) { CLog.Log("<color=#fc1303>OnPlayerLeft", $"{userName} ({userId})"); }
                    if (ConfManager.OnPlayerLeft_Logs_OSC) { chatBox.EnqueueMessage($"[P-]:{userName}\n({userId})"); }
                }
                else if (line.Contains("Entering Room: "))
                {
                    var msg = line.Split(new[] { "Entering Room: " }, StringSplitOptions.None)[1];
                    if (ConfManager.Entering_Room_Logs) { CLog.Log("<color=#fc03f0>RoomManager", $"Joining World:{msg}"); }
                    CustomLoadingSound.stfu();
                }
                else if (line.Contains("VRChat Build: "))
                {
                    CLog.Log("<color=#ffa600>ApplicationManager", $"{line.Trim()}");
                }
                else if (line.Contains("Using network server version: "))
                {
                    var msg = line.Split(new[] { "Using network server version: " }, StringSplitOptions.None)[1];
                    CLog.Log("<color=#bfff00>NetworkManager", $"Network Ver:{msg}");
                }
                else if (line.Contains("User Authenticated: "))
                {
                    var msg = line.Split(new[] { "User Authenticated: " }, StringSplitOptions.None)[1];
                    CLog.Log("<color=#00b3ff>LoginManager", $"Logged in as:{msg}");
                }
                else if (line.Contains("Could not Start OSC: Address already in use"))
                {
                    CLog.Log("<color=#ff7b00>OSC", "Found VRChat child not properly killed for OSC port to be used, will try auto-killing the child. Make sure to disable & enable OSC in ActionMenu!");
                    Wrapper.killOSCChid(oscPort);
                }
                else if (line.Contains("OSC: "))
                {
                    var msg = line.Split(new[] { "OSC:: " }, StringSplitOptions.None)[1];
                    const string pattern = @"\b\d{4}\b";
                    var regex = new Regex(pattern);
                    var matches = regex.Matches(msg);

                    if (matches.Count > 0)
                    {
                        oscPort = int.Parse(matches[0].Value);
                    }
                    if (ConfManager.OSC_Logs) { CLog.Log("<color=#ff7b00>OSC", "OSC:" + msg); }
                }
                else if (line.Contains("Attempting to load String from URL "))
                {
                    var msg = line.Split(new[] { "Attempting to load String from URL " }, StringSplitOptions.None)[1];
                    if (ConfManager.UdonDownloads_Logs) { CLog.Log("<color=#8000ff>UdonDownload", "World is fetching string:" + msg); }
                }
                else if (line.Contains("Attempting to load image from URL "))
                {
                    var msg = line.Split(new[] { "Attempting to load image from URL " }, StringSplitOptions.None)[1];
                    if (ConfManager.UdonDownloads_Logs) { CLog.Log("<color=#8000ff>UdonDownload", "World is fetching image:" + msg); }
                }
                else if (line.Contains("[Video Playback] URL "))
                {
                    var regex = new Regex(urlPattern);
                    var matches = regex.Matches(line);
                    if (matches.Count > 0)
                    {
                        var url = matches[0].Groups[1].Value;
                        if (_dictionary.TryGetValue("lastVideoPlayMsg", out var lastVideoPlayMsg))
                        {
                            if (lastVideoPlayMsg != url)
                            {
                                if (ConfManager.Video_PlayBack_Logs) { CLog.Log("<color=#80fdff>VideoPlayer", "Playing video:" + url); }
                            }
                        }
                        else
                        {
                            if (ConfManager.Video_PlayBack_Logs) { CLog.Log("<color=#80fdff>VideoPlayer", "Playing video:" + url); }
                        }
                        _dictionary["lastVideoPlayMsg"] = url;
                    }
                }
                else if (line.Contains("[VRCItems]"))   
                {
                    string msg = line.Split(new[] { "[VRCItems]" }, StringSplitOptions.None)[1].Trim();
                    const string spawnedBy = "spawned by ";
                    if (msg.Contains(spawnedBy))
                    {
                        int idIndex = msg.LastIndexOf(spawnedBy) + spawnedBy.Length;
                        string userId = msg.Substring(idIndex).Trim();
                        if (UserCache.TryGetUserName(userId, out var userName))
                        {
                            msg = msg.Substring(0, idIndex) + userName;
                        }
                    }
                    if (ConfManager.VRCItem_Logs) { CLog.Log("<color=#32a8a6>Item", msg);}
                    if (ConfManager.VRCItem_Logs_OSC) { chatBox.EnqueueMessage($"[Prop]:{msg}");}
                }
                else if (line.Contains("[VRC Camera]"))
                {
                    var msg = line.Split(new[] { "[VRC Camera]" }, StringSplitOptions.None)[1].TrimStart();
                    if (ConfManager.VRCCamera_Logs) { CLog.Log("<color=#f5b642>Camera", msg); }
                }
                else if (line.Contains("Discord"))
                {
                    var msg = line.Split(new[] { "Discord" }, StringSplitOptions.None)[1].TrimStart();
                    if (ConfManager.Discord_Logs) { CLog.Log("<color=#f5b642>Discord", msg); }
                }
                else if (line.Contains("[Behaviour]") && line.Contains("Switching"))
                {
                    var msg = line.Split(new[] { "[Behaviour]" }, StringSplitOptions.None)[1].Trim();
                    if (ConfManager.AvatarManager_Logs) { CLog.Log("<color=#f59542>AvatarManager", msg); }
                    if (ConfManager.AvatarManager_Logs_OSC) { chatBox.EnqueueMessage($"{msg}"); }
                }
                else if (line.Contains("[VRCX]"))
                {
                    var msg1 = line.Split(new[] { "[VRCX] " }, StringSplitOptions.None)[1];
                    var msg = msg1.Split(new[] { "," }, StringSplitOptions.None);
                    string user, video;
                    if (msg.Last().Contains("720p") || msg.Last().Contains("1080p") || msg.Last().Contains("480p"))
                    {
                        if (string.IsNullOrEmpty(msg.ElementAt(msg.Length - 3)) ||
                            string.IsNullOrEmpty(msg.ElementAt(msg.Length - 2))) return;
                        user = msg.ElementAt(msg.Length - 3);
                        video = msg.ElementAt(msg.Length - 2);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(msg.Last()) ||
                            string.IsNullOrEmpty(msg.ElementAt(msg.Length - 2))) return;
                        user = msg.ElementAt(msg.Length - 2);
                        video = msg.Last();
                    }
                    if (float.TryParse(user, out var lul4) && float.TryParse(video, out var lul5)) continue;
                    if (_dictionary.TryGetValue("lastVRCXUserMsg", out var lastVRCXUserMsg) && _dictionary.TryGetValue("lastVRCXVideoMsg", out var lastVRCXVideoMsg))
                    {
                        if (lastVRCXVideoMsg != video)
                        {
                            CLog.Log("<color=#6639e3>VRCX", "VRCX Supported World: User (" + user + ") put on video (" + video + ")");
                        }
                        else
                        {
                            if (!float.TryParse(user, out var lul))
                            {
                                if (lastVRCXUserMsg != user)
                                {
                                    CLog.Log("<color=#6639e3>VRCX", "VRCX Supported World: User(" + user + ") put on video(" + video + ")");
                                }
                                else
                                {
                                    continue;
                                }
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                    else
                    {
                        CLog.Log("<color=#6639e3>VRCX", "VRCX Supported World: User (" + user + ") put on video (" + video + ")");
                    }
                    _dictionary["lastVRCXUserMsg"] = user;
                    _dictionary["lastVRCXVideoMsg"] = video;
                }
            }
        }
    }
}

