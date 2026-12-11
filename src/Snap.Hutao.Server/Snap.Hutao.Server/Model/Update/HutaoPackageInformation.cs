// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Server.Model.Update;

public sealed class HutaoPackageInformation
{
    [JsonPropertyName("version")]
    public Version Version { get; set; } = default!;

    [JsonPropertyName("validation")]
    public string Validation { get; set; } = default!;

    // UTC, yyyy-MM-ddTHH:mm:ss.ffffff
    [JsonPropertyName("cache_time")]
    public string CacheTime { get; set; } = default!;

    [JsonPropertyName("file_name")]
    public string FileName { get; set; } = default!;

    [JsonPropertyName("mirrors")]
    public List<HutaoPackageMirror> Mirrors { get; set; } = default!;

    [JsonPropertyName("urls")]
    public List<string> Urls { get; set; } = default!;

    [JsonPropertyName("sha256")]
    public string Sha256 { get; set; } = default!;
}
