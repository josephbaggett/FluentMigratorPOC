using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Text;

namespace DatabaseMigrations.SeedData.CI
{
    [Profile("Development")]
    public class DEVSeedData : Migration
    {
        public override void Up()
        {
            Execute.EmbeddedScript("DEVSeedData.sql");
        }

        public override void Down()
        {
            //empty, not using
        }
    }
}
