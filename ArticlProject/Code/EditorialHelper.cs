using System;
using System.Linq;

namespace ArticlProject.Code
{
    public static class EditorialHelper
    {
        public static int ReadingMinutes(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 1;
            }
            var words = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            return Math.Max(1, (int)Math.Ceiling(words / 180.0));
        }

        public static string ReadingTimeLabel(string text)
        {
            var minutes = ReadingMinutes(text);
            if (minutes == 1) return "دقيقة قراءة";
            if (minutes == 2) return "دقيقتان قراءة";
            if (minutes <= 10) return minutes + " دقائق قراءة";
            return minutes + " دقيقة قراءة";
        }

        public static string Excerpt(string text, int max = 180)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "";
            }
            var clean = text.Trim();
            if (clean.Length <= max)
            {
                return clean;
            }
            return clean.Substring(0, max).Trim() + "…";
        }
    }
}
