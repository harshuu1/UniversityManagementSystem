using Serilog;

namespace SerilogConfig.EmailLoggingMiddleware
{
    public static class EmailLoggingMiddleware
    {
        // Begin email scope and log start
        public static ILogger Begin(int userId, string email, string subject)
        {
            // Create context logger
            var logger = Log.ForContext("LogCategory", "Email")
                            .ForContext("UserId", userId)
                            .ForContext("Email", email)
                            .ForContext("EmailSubject", subject);

            logger.Information("Email sending started | UserId: {UserId} | Email: {Email} | Subject: {EmailSubject}",userId,email,subject);

            return logger;
        }

        // Success: include duration
        public static void Success(ILogger logger,int userId,string email,string subject,double durationMs)
        {
            logger.Information("Email sent successfully | UserId: {UserId} | Email: {Email} | Subject: {EmailSubject} | Duration: {Duration}ms",
                userId, email, subject, durationMs);
        }

        // Failure: include exception
        public static void Fail(ILogger logger,Exception ex,int userId,string email,string subject)
        {
            logger.Error(ex,"Email sending failed | UserId: {UserId} | Email: {Email} | Subject: {EmailSubject}",userId, email, subject);
        }
    }
}
