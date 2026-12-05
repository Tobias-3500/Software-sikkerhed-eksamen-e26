
using System.Text.Encodings.Web;

namespace WebGoatCore.Security
{
    // Denne klasse indeholder en metode til sikker HTML-encoding.
    // Formålet er at forhindre, at brugerinput bliver fortolket som aktiv HTML eller JavaScript.
    public static class HtmlEncoderHelper
    {
        // Modtager tekst fra brugeren og encoder HTML-specialtegn.
        // Eksempelvis bliver < til &lt; og > til &gt;.
        public static string Encode(string input)
        {
            return HtmlEncoder.Default.Encode(input);
        }
    }
}
