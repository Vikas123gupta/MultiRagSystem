using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiRagSystem.Services;
using System.Threading.Tasks;

namespace MultiRagSystem.Controllers
{
    [Route("api/upload")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly PdfService _pdfService;
        private readonly ImageService _imageService;
        private readonly TextChunkService _chunkService;
        private readonly EmbeddingService _embeddingService;
        private readonly DocumentService _documentService;

        public UploadController(PdfService pdfService,ImageService imageService,TextChunkService chunkService,EmbeddingService embeddingService,DocumentService documentService)
        {
            _pdfService = pdfService;
            _imageService = imageService;
            _chunkService = chunkService;
            _embeddingService = embeddingService;
            _documentService = documentService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file uploaded");
                }
                var filePath = Path.Combine("Uploads", file.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                string text = "";
                if (file.FileName.EndsWith(".pdf"))
                {
                    text = _pdfService.ExtractTextFormPdf(filePath);
                }
                else
                {
                    text = _imageService.ExtractTextFromImage(filePath);
                }
                var chunks = _chunkService.ChunkText(text);
                foreach (var chunk in chunks)
                {
                    var embedding = await _embeddingService.GetEmbedding(chunk);
                    await _documentService.SaveChunkAsync(chunk, embedding);
                }

            }
            catch
            {
                return BadRequest("Some Error Found!..");
            }
                return Ok("File processed successfully!..");
        }
    }
}
