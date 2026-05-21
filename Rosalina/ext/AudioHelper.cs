using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Devices;
using System.Collections.Generic;
using System.IO;
using System.Media;

namespace Rosalina.ext
{
    internal class AudioHelper
    {
        public static List<Audio> activePlayers = new List<Audio>();
        public static List<SoundPlayer> activePlayersP = new List<SoundPlayer>();

        public static void Toggle(bool s)
        {
            if (s)
            {
                PlaySound(Rosalina.Properties.Resources.On);
            }
            else
            {
                PlaySound(Rosalina.Properties.Resources.Off);
            }
         }

        public static void PlaySound(UnmanagedMemoryStream sound)
        {
            Audio audio = new Audio();
            audio.Play(sound, AudioPlayMode.Background);
            activePlayers.Add(audio);
        }

        public static void PlayFromPath(string path, bool loop = false)
        {
            SoundPlayer player = new SoundPlayer(path);
            if (loop)
                player.PlayLooping();
            else
                player.Play();
            activePlayersP.Add(player);
        }

        public static void StopAllSounds()
        {
            foreach (var player in activePlayers)
                player.Stop();
            activePlayers.Clear();

            foreach (var player in activePlayersP)
                player.Stop();
            activePlayersP.Clear();
        }
    }
}
