using DotNetEnv;
using FluentMigrator;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Core;
using Serilog.Sinks.MSSqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DatabaseMigrations.Migrations
{
    public abstract class MigrationBase : Migration
    {
        protected Logger Logger { get; set; }
        protected string AspNetCoreEnvironment { get; private set; }
        protected string DatabaseAutomationConnectionString { get; private set; }
        protected string TableName { get; private set; }
        protected bool AllowDatabaseToBeRebuilt { get; private set; }
        protected int? MigrationRollbackNumber { get; private set; }
        protected string Profile { get; private set; }

        static MigrationBase()
        {
#if DEBUG
            // Load environment variables from .env file in Debug mode
            Env.Load();
#endif
        }

        public MigrationBase()
        { 
            InitializeEnvironmentVariables();
            InitializeKeyVaultVariables();
            SetupLogging();
        }

        private void SetupLogging()
        {
            var loggerConfig = new LoggerConfiguration()
                .WriteTo.MSSqlServer(
                    connectionString: DatabaseAutomationConnectionString,
                    sinkOptions: new MSSqlServerSinkOptions { TableName = "Log" }
                )
                //.WriteTo.ApplicationInsights(telemetryConfiguration, TelemetryConverter.Traces)
                //.WriteTo.Email(new EmailConnectionInfo
                //{
                //    FromEmail = "your-email@example.com",
                //    ToEmail = "recipient@example.com",
                //    MailServer = "smtp.example.com",
                //    NetworkCredentials = new System.Net.NetworkCredential("username", "password"),
                //    EmailSubject = "Error occurred in application",
                //    RestrictedToMinimumLevel = Serilog.Events.LogEventLevel.Error
                //})
                .CreateLogger();
            // return loggerConfig;
            Logger = loggerConfig;
        }

        private void InitializeKeyVaultVariables()
        {
            //TODO: set the connection string to a key vault value based upon environment variable secret key
        }

        private void InitializeEnvironmentVariables()
        {
            // Initialize environment variables and assign them to protected properties

            AspNetCoreEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                                      ?? throw new InvalidOperationException("ASPNETCORE_ENVIRONMENT is not set in the environment variables");

            //TODO: this needs to be set from KeyVault instead of an environment variable since it can be sensitive info
            DatabaseAutomationConnectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
                                     ?? throw new InvalidOperationException("CONNECTION_STRING is not set in the environment variables");

            TableName = Environment.GetEnvironmentVariable("TABLE_NAME")
                        ?? throw new InvalidOperationException("TABLE_NAME is not set in the environment variables");

            AllowDatabaseToBeRebuilt = bool.TryParse(Environment.GetEnvironmentVariable("ALLOW_DATABASE_TO_BE_REBUILT"), out bool allowDbRebuild)
                                        ? allowDbRebuild
                                        : throw new InvalidOperationException("ALLOW_DATABASE_TO_BE_REBUILT is not set correctly in the environment variables");

            MigrationRollbackNumber = int.TryParse(Environment.GetEnvironmentVariable("MIGRATION_ROLLBACK_NUMBER"), out int rollbackNumber)
                                        ? (int?)rollbackNumber
                                        : null;

            Profile = Environment.GetEnvironmentVariable("PROFILE")
                      ?? throw new InvalidOperationException("PROFILE is not set in the environment variables");

        }
    }
}
