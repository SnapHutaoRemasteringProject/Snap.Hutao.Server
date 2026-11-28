// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using System.Globalization;
using Snap.Hutao.Server.Model.Context;
using Snap.Hutao.Server.Model.Response;
using Snap.Hutao.Server.Model.Update;
using Swashbuckle.AspNetCore.Annotations;

namespace Snap.Hutao.Server.API.Controller;

[Route("[controller]")]
[ApiController]
public class PatchController : ControllerBase
{
    private const string SuccessMessage = "Global endpoint reached.";
    private const string CacheTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.ffffff";

    private readonly AppDbContext dbContext;

    public PatchController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet("hutao")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None, VaryByHeader = "User-Agent")]
    [SwaggerOperation(
        Summary = "Returns the information of the latest Hutao package",
        Description = """
            Returns the download information of the latest active Hutao package.

            Query fields:
            - type: pass installer for the EXE installer, or msix for the MSIX package.
              When omitted, Snap.Hutao.Remastered.Deployment receives the EXE installer.
              Other callers and unrecognized values receive the MSIX package.

            Response data fields:
            - version: the package version, for example 1.17.1.0.
            - validation: the package hash the client uses to validate the downloaded file.
            - cache_time: the UTC time the package was published, formatted as
              yyyy-MM-ddTHH:mm:ss.ffffff.
            - file_name: the file name taken from the preferred mirror URL, for example
              Snap.Hutao.1.17.1.msix.
            - mirrors: the download mirrors, each with url, mirror_name and mirror_type.
            - urls: all download URLs of the package, in mirror order.
            - sha256: the SHA-256 hash of the package; it always equals validation.

            Caller notes:
            - retcode and code report the same result.
            - mirror_type is lower case (direct, archive or browser) for general callers.
              The Snap.Hutao.Remastered.Deployment user agent receives Direct for legacy compatibility.
            - cache_time is the publish time of the package, not the time of this request, so
              it is safe to reuse the payload until a newer version is announced.
            - When no active package of the requested type is registered, retcode is non-zero,
              message explains the reason and data is omitted.
            """)]
    public async Task<IActionResult> GetPatchInfo([FromQuery] string? type = null)
    {
        bool legacyDeployment = string.Equals(Request.Headers.UserAgent.ToString(), "Snap.Hutao.Remastered.Deployment", StringComparison.OrdinalIgnoreCase);
        string packageType = type?.ToLowerInvariant() switch
        {
            "installer" => "Installer",
            null when legacyDeployment => "Installer",
            _ => "MSIX",
        };

        var packageInfos = await dbContext.HutaoPackageInformations
            .Where(x => x.IsActive && x.PackageType == packageType)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        if (!packageInfos.Any())
        {
            return Response<Model.Update.HutaoPackageInformation>.Fail(ReturnCode.InvalidRequestBody, "No package information found");
        }

        var groupedByVersion = packageInfos
            .GroupBy(x => x.Version)
            .OrderByDescending(g => Version.Parse(g.Key))
            .FirstOrDefault();

        if (groupedByVersion == null)
        {
            return Response<Model.Update.HutaoPackageInformation>.Fail(ReturnCode.InvalidRequestBody, "No valid package information found");
        }

        var versionRecords = groupedByVersion.ToList();

        var primaryRecord = versionRecords.FirstOrDefault(record => string.Equals(record.MirrorType, "direct", StringComparison.OrdinalIgnoreCase))
            ?? versionRecords.FirstOrDefault(record => string.Equals(record.MirrorType, "archive", StringComparison.OrdinalIgnoreCase))
            ?? versionRecords.First();

        var validation = primaryRecord.Validation;

        var cacheTime = versionRecords
            .Max(record => record.CreatedAt)
            .ToString(CacheTimeFormat, CultureInfo.InvariantCulture);

        var mirrors = versionRecords
            .Where(record => string.Equals(record.MirrorType, "browser", StringComparison.OrdinalIgnoreCase)
                || string.Equals(record.Validation, validation, StringComparison.OrdinalIgnoreCase))
            .Select(record =>
            {
                string mirrorType = record.MirrorType.ToLowerInvariant();
                return new HutaoPackageMirror(record.Url, record.MirrorName, legacyDeployment && mirrorType == "direct" ? "Direct" : mirrorType);
            })
            .ToList();

        var result = new Model.Update.HutaoPackageInformation
        {
            Version = Version.Parse(groupedByVersion.Key),
            Validation = validation,
            CacheTime = cacheTime,
            FileName = GetFileName(primaryRecord.Url),
            Mirrors = mirrors,
            Urls = mirrors.Select(mirror => mirror.Url).ToList(),
            Sha256 = validation,
        };

        return Response<Model.Update.HutaoPackageInformation>.Success(SuccessMessage, result);
    }

    private static string GetFileName(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return string.Empty;
        }

        if (Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
        {
            string segment = GetLastPathSegment(uri.AbsolutePath);
            if (!string.IsNullOrEmpty(segment))
            {
                return Uri.UnescapeDataString(segment);
            }
        }

        return GetLastPathSegment(url.Split('?', '#')[0]);
    }

    private static string GetLastPathSegment(string path)
    {
        string[] segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return segments.Length is 0 ? string.Empty : segments[^1];
    }
}
