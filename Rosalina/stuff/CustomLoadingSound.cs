using Rosalina.ext;

namespace Rosalina.stuff
{
    internal class CustomLoadingSound
    {
        public static void Play()
        {
            if (ConfManager.CustomLoadingMusic)
            {
                AudioHelper.PlayFromPath("Sounds/LoadingMusic.wav", true);
            }
        }

        public static void stfu()
        {
            if (ConfManager.CustomLoadingMusic)
            {
                AudioHelper.StopAllSounds();
            }
        }
    }
}
