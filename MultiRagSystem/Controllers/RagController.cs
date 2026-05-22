using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MultiRagSystem.Services;

namespace MultiRagSystem.Controllers
{
    [Route("api/rag")]
    [ApiController]
    public class RagController : ControllerBase
    {
        private readonly EmbeddingService _embeddingService;
        private readonly DocumentService _documentService;
        private readonly OpenAiService _openAiService;
        public RagController(EmbeddingService embeddingService,DocumentService documentService,OpenAiService openAiService)
        {
            _embeddingService = embeddingService;
            _documentService = documentService;
            _openAiService = openAiService;
        }
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] string question)
        {
            var questionEmbedding = await _embeddingService.GetEmbedding(question);
            var topChunks = await _documentService.GetTopMatches(questionEmbedding);
            var context = string.Join("\n", topChunks);
            var answer = await _openAiService.GetAnswer(question, context);
            return Ok(new{Question = question,Answer = answer,ContextUsed = topChunks});
        }
    }
}
