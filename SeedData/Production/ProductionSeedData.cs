using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseMigrations.SeedData.Production
{
    [Profile("Production")]
    public class ProductionSeedData : Migration
    {
        public override void Up()
        {
            Execute.EmbeddedScript("ProductionSeedData.sql");
        }

        public override void Down()
        {
            //empty, not using
        }
    }
}
