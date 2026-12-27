var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("api", "../MVFC.Mediator.Playground.Api/MVFC.Mediator.Playground.Api.csproj");

await builder.Build().RunAsync().ConfigureAwait(false);
