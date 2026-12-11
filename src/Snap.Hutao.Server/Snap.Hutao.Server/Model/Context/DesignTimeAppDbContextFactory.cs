// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.EntityFrameworkCore.Design;
using Snap.Hutao.Server.Core;

namespace Snap.Hutao.Server.Model.Context;

public sealed class DesignTimeAppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        DotEnvConfiguration.Load();

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        DbContextOptionsBuilder<AppDbContext> builder = new();
        string connectionString = configuration.GetConnectionString("PrimaryMysql8")!;
        builder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        return new AppDbContext(builder.Options);
    }
}
