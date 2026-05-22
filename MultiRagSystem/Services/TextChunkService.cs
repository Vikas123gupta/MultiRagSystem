namespace MultiRagSystem.Services
{
    public class TextChunkService
    {
        public List<string> ChunkText(string text,int chunkSize = 500)
        {
            var chunk=new List<string>();
            for(int i = 0; i < text.Length; i += chunkSize)
            {
                chunk.Add(text.Substring(i,Math.Min(chunkSize,text.Length-i)));
            }
            return chunk;
        }
    }
}
