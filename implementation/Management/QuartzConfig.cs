using System;
using Microsoft.Extensions.Configuration;
using Quartz;

namespace Management
{
    /// <summary>
    /// The <c>QuartzConfig</c> Class.
    /// Contains the configuration of the Quartz.NET cron scheduler
    /// Source for this has been queried from https://andrewlock.net/using-quartz-net-with-asp-net-core-and-worker-services/
    /// </summary>
    public static class QuartzConfig
    {
        public static void AddJob<T>(
            this IServiceCollectionQuartzConfigurator quartz,
            IConfiguration config)
            where T : IJob
        {
            string jobName = typeof(T).Name;    // job name as class
            var configKey = $"Quartz:{jobName}";
            var cronSchedule = config[configKey];   //load schedule from config

            // Some minor validation
            if (string.IsNullOrEmpty(cronSchedule))
            {
                throw new Exception($"No Quartz.NET Cron schedule found for job in configuration at {configKey}");
            }

            // register the job
            var jobKey = new JobKey(jobName);
            quartz.AddJob<T>(opts => opts.WithIdentity(jobKey));

            quartz.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity(jobName + "-trigger")
                .WithCronSchedule(cronSchedule));
        }
    }
}