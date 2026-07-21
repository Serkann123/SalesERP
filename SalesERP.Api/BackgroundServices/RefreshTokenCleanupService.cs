using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;

namespace SalesERP.Api.BackgroundServices;

public sealed class RefreshTokenCleanupService
    : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RefreshTokenCleanupService> _logger;

    public RefreshTokenCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<RefreshTokenCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        await DeleteOldTokensAsync(stoppingToken);

        using var timer =
            new PeriodicTimer(TimeSpan.FromDays(1));

        try
        {
            while (await timer.WaitForNextTickAsync(
                       stoppingToken))
            {
                await DeleteOldTokensAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            // Uygulama normal şekilde kapanıyor.
        }
    }

    private async Task DeleteOldTokensAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();

            var context =
                scope.ServiceProvider.GetRequiredService<SalesERPContext>();

            var threshold = DateTime.UtcNow.AddDays(-30);

            var deletedCount = await context.RefreshTokens
                    .Where(x =>
                        x.ExpiresAtUtc < threshold ||
                        (x.RevokedAtUtc != null &&
                         x.RevokedAtUtc < threshold))
                    .ExecuteDeleteAsync(
                        cancellationToken);

            _logger.LogInformation(
                "{DeletedCount} eski refresh token silindi.",
                deletedCount);
        }
        catch (Exception exception)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                exception,
                "Refresh token temizliği sırasında hata oluştu.");
        }
    }
}