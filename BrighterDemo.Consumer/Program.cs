// See https://aka.ms/new-console-template for more information

using BrighterDemo.Consumer.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = new HostBuilder()
    .ConfigureServices((context, services) =>
    {
        services.AddLogging(builder => builder.AddConsole());
        services.ConfigureBrighter();
    })
    .Build();

await host.RunAsync();

