
using WebGoatCore.Security;
using Xunit;

namespace WebGoatCore.Tests
{
    // Denne klasse indeholder unit tests af vores HTML-encoding.
    public class HtmlEncoderHelperTests
    {
        // [Fact] fortæller xUnit, at dette er en test, der skal kunne køres.
        [Fact]
        public void Encode_ShouldPreventHtmlFromBeingInterpretedAsScript()
        {
            // ARRANGE:
            // Vi opretter et eksempel på ondsindet brugerinput.
            // Script-tagget forsøger at afvikle JavaScript i browseren.
            string input = "<script>alert('XSS')</script>";

            // ACT:
            // Vi sender brugerinputtet gennem vores HTML-encoder.
            string result = HtmlEncoderHelper.Encode(input);

            // ASSERT:
            // Vi kontrollerer, at script-tagget ikke længere findes som aktivt HTML.
            // I stedet skal det være blevet konverteret til almindelig tekst.
            Assert.DoesNotContain("<script>", result);
            Assert.Contains("&lt;script&gt;", result);
        }
    }
}
