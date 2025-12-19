namespace Skillton.Test.ConsoleNavigator
{
    internal class Formatter
    {
        public static string FormatNodeCaption(string text)
        {
            return text;
        }

        public static string FormatSelectionPrpmpt(string text, string prefix, string suffix)
        {
            return text.Replace("%", prefix).Replace("&", suffix);
        }
    }
}
