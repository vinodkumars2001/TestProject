using FrediDirectPrint;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.WindowsServices;

var host = Host.CreateDefaultBuilder(args)
    .UseWindowsService(options => { options.ServiceName = "FrediDirectPrint"; }) // Sets the service name
    .ConfigureServices((hostContext, services) =>
    {
        services.AddHostedService<DirectPrintWorker>(); // Registers your Worker class as a hosted service
    })
    .Build();
host.Run();

