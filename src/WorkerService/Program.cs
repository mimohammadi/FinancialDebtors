using Application.Interfaces;
using Application.Services;
using Domain.Entities.Debtors;
using Domain.Entities.LastDebtors;
using Domain.Entities.Warnings;
using Infrastructure;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Quartz;
using WorkerService;
using WorkerService.Configurations;
using WorkerService.Interfaces;
using WorkerService.Services;

var builder = Host.CreateApplicationBuilder(args);

var warnDebtorsWorkerConfig = builder.Configuration.GetSection("WarnDebtorsWorkerConfig").Get<WarnDebtorsWorkerConfig>();
builder.Services.AddSingleton<WarnDebtorsWorkerConfig>(warnDebtorsWorkerConfig);

var connetctionString = builder.Configuration.GetConnectionString("DefaultConnectionString");
builder.Services.AddDbContext<DataBaseContext>(options =>
    options.UseSqlServer(connetctionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
        maxRetryCount: warnDebtorsWorkerConfig.MaxRetryCount,
        maxRetryDelay: TimeSpan.FromSeconds(warnDebtorsWorkerConfig.MaxRetryDelay),
        errorNumbersToAdd: null
    );
 }));

builder.Services.AddScoped<IWarningRepository, WarningRepository>();
builder.Services.AddScoped<IDebtorRepository, DebtorRepository>();
builder.Services.AddScoped<IWarningDomainService, WarningDomainService>();
builder.Services.AddScoped<ILastDebtorRepository, LastDebtorRepository>();
builder.Services.AddScoped<ILastDebtorService, LastDebtorService>();

builder.Services.AddScoped<IDebtorService, DebtorService>();
builder.Services.AddScoped<IWarningService, WarningService>();
builder.Services.AddScoped<IWarnDebrorsService, WarnDebtorsService>();

builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey(warnDebtorsWorkerConfig.JobKey);
    q.AddJob<WarnDebtorsWorker>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity(warnDebtorsWorkerConfig.TriggerKey)
        .WithCronSchedule(warnDebtorsWorkerConfig.CronSchedule)
    );
});
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var host = builder.Build();


host.Run();
