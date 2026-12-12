
namespace ChitFundManagementSystem.Migrations
{
    using System.Data.Entity.Migrations;

    internal sealed class Configuration :
        DbMigrationsConfiguration<ChitFundManagementSystem.Data.SchitpayDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(
            ChitFundManagementSystem.Data.SchitpayDbContext context)
        {
            // Add initial seed data here later if required.
        }
    }
}
