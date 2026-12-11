// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using DotNetEnv;

namespace Snap.Hutao.Server.Core;

/// <summary>
/// 从 .env 文件加载配置到进程环境变量。
/// </summary>
public static class DotEnvConfiguration
{
    private const string FileName = ".env";
    private const string FilePathEnvironmentVariable = "DOTNET_ENV_FILE";

    /// <summary>
    /// 查找并加载 .env 文件。真实环境变量优先于 .env 中的同名配置。
    /// </summary>
    public static void Load()
    {
        string? path = FindDotEnvFile();
        if (path is not null)
        {
            Env.NoClobber().Load(path);
        }
    }

    private static string? FindDotEnvFile()
    {
        string? explicitPath = Environment.GetEnvironmentVariable(FilePathEnvironmentVariable);
        if (!string.IsNullOrEmpty(explicitPath) && File.Exists(explicitPath))
        {
            return explicitPath;
        }

        return FindInAncestors(Directory.GetCurrentDirectory())
            ?? FindInAncestors(AppContext.BaseDirectory);
    }

    private static string? FindInAncestors(string? directory)
    {
        while (!string.IsNullOrEmpty(directory))
        {
            string candidate = Path.Combine(directory, FileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = Path.GetDirectoryName(directory);
        }

        return null;
    }
}
