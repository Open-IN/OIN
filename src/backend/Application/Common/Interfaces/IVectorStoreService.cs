namespace AiLearningPlatform.Application.Common.Interfaces;

public record VectorChunk(string Id, string Content, float Score);

public interface IVectorStoreService
{
    Task<IEnumerable<VectorChunk>> SearchCurriculumAsync(string query, int topK = 5, CancellationToken ct = default);
    Task<IEnumerable<VectorChunk>> SearchStudentMaterialsAsync(Guid studentId, string query, int topK = 5, CancellationToken ct = default);
    Task<string> UpsertAsync(string collectionName, string content, Dictionary<string, object> metadata, CancellationToken ct = default);
    Task DeleteAsync(string collectionName, string vectorId, CancellationToken ct = default);
}
