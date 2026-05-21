using System;
using System.Drawing;

namespace Rosalina.ext
{
    internal static class CLog
    {
        public static string TimeColor = "#00ff00";
        public static string TimestartendColor = "#ffffff";
        public static void Log(string a, string b)
        {
            WinFormUtils.PrintLogColored($"<color={TimestartendColor}>[" +$"<color={TimeColor}>{DateTime.Now.ToShortTimeString()}" +$"<color={TimestartendColor}>]:[" +$"{a}<color={TimestartendColor}>]:{b}");
        }
        public static void LogG(string text)
        {
            if (WinFormUtils.TargetBox == null)
                return;
            var box = WinFormUtils.TargetBox;
            if (box.InvokeRequired)
            {
                box.Invoke(new Action(() => LogG(text)));
                return;
            }
            int length = text.Length;
            for (int i = 0; i < length; i++)
            {
                int red = 255;
                int green = 100 - (i * 80 / Math.Max(length - 1, 1));
                int blue = 180 - (i * 100 / Math.Max(length - 1, 1));
                red = Clamp(red, 0, 255);
                green = Clamp(green, 0, 255);
                blue = Clamp(blue, 0, 255);
                box.SelectionStart = box.TextLength;
                box.SelectionColor = Color.FromArgb(red, green, blue);
                box.AppendText(text[i].ToString());
            }
            box.AppendText(Environment.NewLine);
            box.SelectionColor = box.ForeColor;
            box.ScrollToCaret();
        }
        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
