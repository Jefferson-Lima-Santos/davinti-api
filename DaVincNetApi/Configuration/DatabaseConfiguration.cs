using DaVincNetApi.Contacts.Repositories;

namespace DaVincNetApi.Configuration
{
    public static class DatabaseConfiguration
    {
        public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            //var url = configuration["Supabase:Url"];
            //var key = configuration["Supabase:Key"];
            var url = "https://velehcgyhojsvhmxpgvb.supabase.co";
            var key = "sb_secret_-9KJwHqKTeXZm-VkRAOhuw_FeM3Uknd";

            
            var options = new Supabase.SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true
            };

            services.AddSingleton(provider => new Supabase.Client(url, key, options));
            services.AddScoped<IContactRepository, SupabaseContactRepository>();

            return services;
        }

        public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider serviceProvider)
        {
            var supabaseClient = serviceProvider.GetRequiredService<Supabase.Client>();
            var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger("DatabaseConfiguration");
            
            try
            {
                await supabaseClient.From<DaVincNetApi.Contacts.Entities.Contact>().Limit(1).Get();
                logger.LogInformation("Conexão com Supabase realizada com sucesso");
            }
            catch (Exception ex)
            {
                logger.LogWarning("Teste de conexão com Supabase falhou: {Message}", ex.Message);
                logger.LogInformation("Certifique-se de que as tabelas existem na base de dados Supabase");
            }
        }

        public static void EnsureDatabaseCreated(this IServiceProvider serviceProvider)
        {
            try
            {
                var task = serviceProvider.EnsureDatabaseCreatedAsync();
                task.Wait();
            }
            catch (Exception ex)
            {
                var loggerFactory = serviceProvider.GetService<ILoggerFactory>();
                var logger = loggerFactory?.CreateLogger("DatabaseConfiguration");
                logger?.LogWarning("Falha na inicialização do banco de dados: {Message}", ex.Message);
            }
        }
    }
}
