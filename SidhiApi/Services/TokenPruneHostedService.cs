using SidhiApi.Services.Interfaces;

namespace SidhiApi.Services
{

    public class TokenPruneHostedService : BackgroundService
    {
        private readonly ILogger<TokenPruneHostedService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(10);

        public TokenPruneHostedService(ILogger<TokenPruneHostedService> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        // Periodically executes the token pruning operation.
        //  this code is for the background service that prunes expired or used password reset tokens from the database at regular intervals.
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("TokenPruneHostedService started; pruning every {Minutes} minutes.", _interval.TotalMinutes);
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var mongoService = scope.ServiceProvider.GetRequiredService<IMongoDbService>();
                        await mongoService.PruneExpiredPasswordResetTokensAsync(stoppingToken);
                    }

                    _logger.LogDebug("Pruned expired/used password reset tokens.");
                }
                catch (System.Exception ex)
                {
                    _logger.LogError(ex, "Error pruning password reset tokens");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }
    }
}
