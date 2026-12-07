using Entities.Models.AppUser;
using Entities.Models.Services;
using Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RazorLight;
using Services;
using System.Text.Json;

namespace Infrastructure.Services;

public sealed class EmailBackgroundWorker(IServiceScopeFactory scopeFactory, IWebHostEnvironment env, ILogger<EmailBackgroundWorker> logger) : BackgroundService
{
    private IRazorLightEngine? _engine;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("EmailBackgroundWorker started.");

        // Razor engine can be built once (singleton-safe)
        var templatePath = Path.Combine(env.ContentRootPath, "EmailTemplates");

        if (!Directory.Exists(templatePath))
        {
            logger.LogError("Email template folder not found: {Path}", templatePath);
            return;
        }

        _engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(templatePath)
            .UseMemoryCachingProvider()
            .Build();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                //  Create scope for scoped services
                using var scope = scopeFactory.CreateScope();

                var outboxRepo = scope.ServiceProvider.GetRequiredService<IEmailOutbox>();
                var mailService = scope.ServiceProvider.GetRequiredService<MailService>();

                var batch = await outboxRepo.ClaimDueAsync(10);

                if (batch.Count == 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                foreach (var item in batch)
                {
                    await ProcessOne(outboxRepo, mailService, item, stoppingToken);
                    await Task.Delay(200, stoppingToken); // small SMTP pacing
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // normal shutdown
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Email worker error");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        logger.LogInformation("EmailBackgroundWorker stopped.");
    }

    private async Task ProcessOne(IEmailOutbox outboxRepo, MailService mailService, Entities.Models.EmailOutbox.EmailOutboxItem item, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        try
        {
            var model = JsonSerializer.Deserialize<UserCreationEmailModel>(item.PayloadJson)
                        ?? throw new InvalidOperationException("PayloadJson deserialize failed.");

            var body = await _engine!.CompileRenderAsync("UserCreationEmail.cshtml", model);

            await mailService.SendSMTPEmailAsync(new MailModel
            {
                emailRecipient1 = new EmailRecipient(item.Email),
                Subject = item.Subject,
                Body = body
            }, item.UserId);

            await outboxRepo.MarkSentAsync(item.Id);
        }
        catch (Exception ex)
        {
            var attempt = item.AttemptCount; // already incremented in ClaimDueAsync
            var seconds = Math.Min(10 * Math.Pow(2, attempt), 3600);
            var nextAttempt = DateTime.UtcNow.AddSeconds(seconds);

            if (attempt >= 10)
            {
                await outboxRepo.MarkFailedAsync(item.Id, ex.Message);
            }
            else
            {
                await outboxRepo.MarkRetryAsync(item.Id, attempt, nextAttempt, ex.Message);
            }            

            logger.LogError(ex, "Email send failed for OutboxId {Id}", item.Id);
        }
    }
}