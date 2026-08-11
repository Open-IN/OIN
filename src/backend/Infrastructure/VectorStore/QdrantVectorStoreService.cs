using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Infrastructure.VectorStore;

public class QdrantVectorStoreService : IVectorStoreService
{
    public Task<IEnumerable<VectorChunk>> SearchCurriculumAsync(string query, int topK = 5, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<IEnumerable<VectorChunk>> SearchStudentMaterialsAsync(Guid studentId, string query, int topK = 5, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<string> UpsertAsync(string collectionName, string content, Dictionary<string, object> metadata, CancellationToken ct = default) => throw new NotImplementedException();
    public Task DeleteAsync(string collectionName, string vectorId, CancellationToken ct = default) => throw new NotImplementedException();
}
