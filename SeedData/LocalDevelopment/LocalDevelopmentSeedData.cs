using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseMigrations.SeedData.LocalDevelopment
{
    [Profile("LocalDevelopment")]
    public class LocalDevelopmentSeedData : Migration
    {
        public override void Up()
        {
            Execute.EmbeddedScript("LocalDevelopmentSeedData.sql");
        }

        public override void Down()
        {
            //empty, not using
        }
    }
}
