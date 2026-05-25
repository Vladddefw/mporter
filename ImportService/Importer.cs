using System.Security.Cryptography;
using System.Text;
using Application.ImportStrategies;
using EntityFramework.Models;
using EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using SharedLib.Dtos;

namespace ImportService;

public class Importer<TEntity>(
    HttpClient client,
    IRepository<ImportHash> importHashesRepository)
    where TEntity : ImportEntityDto
{
    public async Task ImportAsync(IImportStrategy<TEntity> strategy)
    {
        var json = await client.GetStringAsync(strategy.Url);

        var hash = CreateHash(json);

        var existingHash = await importHashesRepository.Table.FirstOrDefaultAsync(h => h.Name == strategy.Name);
        
        if (hash == existingHash?.Hash)
        {
            Console.WriteLine($"No changes detected for {strategy.Name}. Skipping import.");
            return;
        }

        var entities = strategy.DeseSerializeToDto(json);

        await strategy.SyncEntities(entities);

        if (existingHash == null)
        {
            existingHash = new ImportHash(name: strategy.Name, hash: hash);
            importHashesRepository.Table.Add(existingHash);
        }
        else
        {
            existingHash.UpdateHash(hash);
            importHashesRepository.Table.Update(existingHash);
        }

        await importHashesRepository.SaveChangesAsync();
    }

    private string CreateHash(string json)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(json);
        var hashBytes = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hashBytes);
    }
}