EnvironmentVariables environmentVariables = new EnvironmentVariables();

var serviceProvider = MigrationManager.CreateServices(environmentVariables);

using (var scope = serviceProvider.CreateScope())
{
    MigrationManager.UpdateDatabase(environmentVariables, scope.ServiceProvider);
}