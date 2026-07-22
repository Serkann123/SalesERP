namespace SalesERP.UI.E2ETests.Infrastructure;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class UiE2ECollection : ICollectionFixture<UiE2EFixture>
{
    public const string Name = "SalesERP UI E2E";
}
