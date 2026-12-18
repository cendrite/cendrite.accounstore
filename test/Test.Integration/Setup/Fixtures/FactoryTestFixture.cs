using Infrastructure.Persistence.Context;

namespace Test.Integration.Setup.Fixtures;

[CollectionDefinition("AccountStoreApplication")]
public class FactoryTestFixture : ICollectionFixture<IntegrationTestFactory<Program, AccountStoreDbContext>>
{
}
