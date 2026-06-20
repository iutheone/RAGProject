using ImpactAnalysisRAG.Application.Common.Interfaces;
using ImpactAnalysisRAG.LLM.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ImpactAnalysisRAG.LLM;

public static class DependencyInjection
{
    public static IServiceCollection AddOllamaChat(this IServiceCollection services)
    {
        services.AddOptions<OllamaChatOptions>()
            .BindConfiguration(OllamaChatOptions.SectionName);

        services.AddHttpClient<IChatCompletionService, OllamaChatService>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OllamaChatOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromMinutes(10);
        });

        return services;
    }
}
