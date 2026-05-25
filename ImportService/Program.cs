using Application;
using EntityFramework;
using ImportService;
using ImportService.ImportJobs;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddEntityFrameworkServices(builder.Configuration);
builder.Services.AddApplicationServices();

builder.Services.AddHttpClient();
builder.Services.AddScoped(typeof(Importer<>));

builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("ProductImportJob");
    q.AddJob<ProductImportJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity(jobKey.ToString())
        .WithSimpleSchedule(x => x.WithIntervalInMinutes(1).RepeatForever()));
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var host = builder.Build();
host.Run();