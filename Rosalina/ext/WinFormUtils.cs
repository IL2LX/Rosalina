using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Rosalina.ext
{
    internal static class WinFormUtils
    {
        private static readonly object LogLock = new object();

        private static readonly Regex ColorTagRegex = new Regex("<color=(#[0-9a-fA-F]{6}|\\w+)>", RegexOptions.Compiled);

        public static RichTextBox TargetBox;

        public static void PrintLogColored(string input)
        {
            if (TargetBox == null)
                return;
            lock (LogLock)
            {
                if (TargetBox.InvokeRequired)
                {
                    TargetBox.Invoke(new Action(() => PrintLogColored(input)));
                    return;
                }
                int startIndex = 0;
                Color currentColor = TargetBox.ForeColor;
                MatchCollection matches = ColorTagRegex.Matches(input);
                if (matches.Count == 0)
                {
                    Append(input, currentColor);
                    NewLine();
                    return;
                }
                foreach (Match match in matches)
                {
                    if (startIndex < match.Index)
                    {
                        Append(input.Substring(startIndex, match.Index - startIndex), currentColor);
                    }
                    string colorCode = match.Groups[1].Value;
                    currentColor = ParseColor(colorCode, currentColor);
                    startIndex = match.Index + match.Length;
                }
                if (startIndex < input.Length)
                {
                    Append(input.Substring(startIndex), currentColor);
                }
                NewLine();
            }
        }

        private static void Append(string text, Color color)
        {
            TargetBox.SelectionStart = TargetBox.TextLength;
            TargetBox.SelectionColor = color;
            TargetBox.AppendText(text);
            TargetBox.SelectionColor = TargetBox.ForeColor;
        }

        private static void NewLine()
        {
            TargetBox.AppendText(Environment.NewLine);
            TargetBox.ScrollToCaret();
        }

        private static Color ParseColor(string value, Color fallback)
        {
            try
            {
                if (value.StartsWith("#"))
                    return ColorTranslator.FromHtml(value);
                Color named = Color.FromName(value);
                return named.IsKnownColor ? named : fallback;
            }
            catch
            {
                return fallback;
            }
        }
    }
}