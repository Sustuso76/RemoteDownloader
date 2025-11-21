var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.RemoteDownloader_API>("remotedownloader-api");

builder.AddProject<Projects.RemoteDownloader_UI>("remotedownloader-ui");

builder.Build().Run();
