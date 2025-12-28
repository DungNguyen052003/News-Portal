using Microsoft.AspNetCore.Html;
using System.Text;
using System.Text.Encodings.Web;

namespace FE_News_Project.Helpers
{
    public static class StringHelper
    {
        /// <summary>
        /// Converts text content to HTML safe format with line breaks preserved
        /// </summary>
        public static HtmlString ToSafeHtmlWithLineBreaks(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return new HtmlString(string.Empty);

            // HTML encode the text to prevent XSS using .NET Core encoder
            var encoded = HtmlEncoder.Default.Encode(text);
            
            // Convert line breaks to HTML br tags
            var withBreaks = encoded
                .Replace("\r\n", "<br />")
                .Replace("\n", "<br />")
                .Replace("\r", "<br />");

            return new HtmlString(withBreaks);
        }

        /// <summary>
        /// Formats content for display with proper encoding and line breaks
        /// </summary>
        public static HtmlString FormatContent(this string content)
        {
            return content.ToSafeHtmlWithLineBreaks();
        }
    }
}
