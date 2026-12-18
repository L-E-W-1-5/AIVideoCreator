using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Models;
using AIVideoCreator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AIVideoCreator.Core.Abstractions;
using AIVideoCreator.Infrastructure.Generation;

namespace AIVideoCreator.Infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString
            )
        {

            services.AddDbContext<GenerationDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IGenerationJobRepository, GenerationJobRepository>();

            services.AddScoped<IVideoProjectRepository, VideoProjectRepository>(); 

            services.AddSingleton<IGenerationJobQueue, InMemoryGenerationJobQueue>();

            services.AddHostedService<GenerationBackgroundWorker>();

            return services;
        }
    }
}
