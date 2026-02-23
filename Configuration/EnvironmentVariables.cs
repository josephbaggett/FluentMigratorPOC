using DotNetEnv;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseMigrations.Configuration
{
    public class EnvironmentVariables
    {
        public EnvironmentVariables()
        {
#if DEBUG
            Env.Load();
#endif
        }

        public string EnvironmentValue
        {
            get
            {
                return Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            }
        }

        public string ConnectionString
        {
            get
            {
                return Environment.GetEnvironmentVariable("CONNECTION_STRING");
            }
        }

        public string Profile
        {
            get
            {
                return Environment.GetEnvironmentVariable("PROFILE");
            }
        }

        public bool AllowDatabaseToBeRebuilt
        {
            get
            {
                return bool.Parse(Environment.GetEnvironmentVariable("ALLOW_DATABASE_TO_BE_REBUILT"));
            }
        }

        public long? MigrationRollbackNumber
        {
            get
            {
                if (String.IsNullOrEmpty(Environment.GetEnvironmentVariable("MIGRATION_ROLLBACK_NUMBER")))
                {
                    return (long?)null;
                }
                else
                {
                    return long.Parse(Environment.GetEnvironmentVariable("MIGRATION_ROLLBACK_NUMBER"));
                }
            }
        }
    }
}
