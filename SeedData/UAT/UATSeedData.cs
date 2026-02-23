using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseMigrations.SeedData.Test
{
    [Profile("UAT")]
    public class UATSeedData : Migration
    {
        public override void Up()
        {
            Execute.EmbeddedScript("UATSeedData.sql");
        }

        public override void Down()
        {
            //empty, not using
        }
    }
}
