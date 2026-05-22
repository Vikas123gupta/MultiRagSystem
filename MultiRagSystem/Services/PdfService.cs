using UglyToad.PdfPig;

namespace MultiRagSystem.Services
{
    public class PdfService
    {
        public string ExtractTextFormPdf(string path)
        {
            string text = "";
            using (var doucment = PdfDocument.Open(path)) 
            {
                foreach(var page in doucment.GetPages())
                {
                    text += page.Text;
                }
            }
            return text;
        }
    }
}
