using SharedLib.Dtos;

namespace Application.ImportStrategies;

public interface IImportStrategy<TEntity> where TEntity : ImportEntityDto
{
    string Name { get; }
    string Url { get; }

    List<TEntity> DeseSerializeToDto(string json);
    
    Task SyncEntities(List<TEntity> entities);
}