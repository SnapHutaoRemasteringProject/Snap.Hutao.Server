// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.EntityFrameworkCore.Design;
using Snap.Hutao.Server.Core;

namespace Snap.Hutao.Server.Model.Context;

public sealed class DesignTimeMetadataDbContextFactory : IDesignTimeDbContextFactory<MetadataDbContext>
{
    public MetadataDbContext CreateDbContext(string[] args)
    {
        DotEnvConfiguration.Load();

        string basePath = Path.GetDirectoryName(typeof(DesignTimeMetadataDbContextFactory).Assembly.Location)!;
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        DbContextOptionsBuilder<MetadataDbContext> builder = new();
        string connectionString = configuration.GetConnectionString("MetadataMysql8")!;
        builder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        return new MetadataDbContext(builder.Options);
    }
}
