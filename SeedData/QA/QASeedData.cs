using FluentMigrator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseMigrations.SeedData.Test
{
    [Profile("QA")]
    public class QASeedData : Migration
    {
        public override void Up()
        {
            Execute.EmbeddedScript("QASeedData.sql");
        }

        public override void Down()
        {
            //empty, not using
        }
    }
}
