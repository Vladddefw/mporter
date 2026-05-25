using Application.ImportStrategies;
using Quartz;
using SharedLib.Dtos;

namespace ImportService.ImportJobs;

public class ProductImportJob(
    Importer<ProductImportDto> importer,
    IImportStrategy<ProductImportDto> importStrategy) 
    : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        await importer.ImportAsync(importStrategy);
    }
}