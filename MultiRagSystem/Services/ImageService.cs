using Tesseract;

namespace MultiRagSystem.Services
{
    public class ImageService
    {
        public string ExtractTextFromImage(string path)
        {
            string text = "";
            using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
            {
                using (var img = Pix.LoadFromFile(path))
                {
                    using (var page = engine.Process(img))
                    {
                        text = page.GetText();
                    }
                }
            }
            return text;
        }
    }
}
