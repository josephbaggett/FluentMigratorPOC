using FluentMigrator.Runner;
using Microsoft.Data.SqlClient;
using DatabaseMigrations.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseMigrations.Managers
{
    internal class MigrationManager
    {
        /// <summary>
        /// Configure the dependency injection services
        /// </summary>
        public static IServiceProvider CreateServices(EnvironmentVariables environmentVariables)
        {
            return new ServiceCollection()
             // Add common FluentMigrator services
             .AddFluentMigratorCore()
             .Configure<RunnerOptions>(cfg =>
             {
                 cfg.Profile = String.IsNullOrEmpty(environmentVariables.Profile) ? string.Empty : environmentVariables.Profile;
             })
             .ConfigureRunner(rb => rb
                 // Add MySql support to FluentMigrator
                 .AddSqlServer2016()
                 // Set the connection string
                 .WithGlobalConnectionString(environmentVariables.ConnectionString)
                 // Define the assembly containing the migrations
                 .ScanIn(typeof(EmptyDatabaseMigration).Assembly).For.Migrations())

             // Enable logging to console in the FluentMigrator way
             .AddLogging(lb => lb.AddFluentMigratorConsole())
             // Add AssemblySourceItem to run VersionTableInfo updates
             .AddSingleton<IAssemblySourceItem>(new AssemblySourceItem(Assembly.GetAssembly(typeof(EmptyDatabaseMigration))))
             .AddOptions().ConfigureRunner(mrb =>
             {
                 mrb.WithGlobalCommandTimeout(new TimeSpan(0));
             })
             // Build the service provider
             .BuildServiceProvider(false);
        }

        /// <summary>
        /// Update the database
        /// </summary>
        public static void UpdateDatabase(EnvironmentVariables environmentVariables, IServiceProvider serviceProvider)
        {
            // Instantiate the runner
            var runner = serviceProvider.GetRequiredService<IMigrationRunner>();

            //#if DEBUG
            // will create testdata
            // migrationManager.Migrate(runner => runner.MigrateDown(0));
            if (environmentVariables.AllowDatabaseToBeRebuilt)
            {
                runner.MigrateDown(0);
            }
            //#endif

            if (environmentVariables.MigrationRollbackNumber.HasValue)
            {
                runner.MigrateDown(environmentVariables.MigrationRollbackNumber.Value);
            }
            else
            {
                //CreateDatabaseIfNotExists(environmentVariables, runner);
                runner.MigrateUp();
            }
        }

//        private static void CreateDatabaseIfNotExists(EnvironmentVariables environmentVariables, IMigrationRunner runner)
//        {
//#if DEBUG
//            // Replace the connection string with the one pointing to the master database
//                var conn = new SqlConnection(environmentVariables.ConnectionString);
//                var builder = new SqlConnectionStringBuilder(environmentVariables.ConnectionString);
//            //var masterConnectionString = BuildConnectionString(conn.DataSource,
//            //                                                    "master",
//            //                                                    builder.UserID,
//            //                                                    builder.Password) + ";TrustServerCertificate=True;";
//            var masterConnectionString = BuildConnectionString(conn.DataSource,
//                                                                "master") + ";TrustServerCertificate=True;";

//            Console.WriteLine("Attempting to create the database here: " + masterConnectionString);
//                using (var connection = new SqlConnection(masterConnectionString))
//                {
//                    //connection. = "master";
//                    connection.Open();
//                    using (var command = connection.CreateCommand())
//                    {
//                        command.CommandText = "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = '" + builder.InitialCatalog + "') CREATE DATABASE [" + builder.InitialCatalog + "]";
//                        command.ExecuteNonQuery();
//                    }
//                }
//#endif
//        }

        private static string BuildConnectionString(string server, string database, string user, string password)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                UserID = user,
                Password = password,
                IntegratedSecurity = false
            };

            return builder.ConnectionString;
        }

        private static string BuildConnectionString(string server, string database)
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                //UserID = user,
                //Password = password,
                IntegratedSecurity = true
            };

            return builder.ConnectionString;
        }

    }
}
