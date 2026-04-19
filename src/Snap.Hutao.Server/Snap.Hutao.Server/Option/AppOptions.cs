// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Server.Option;

public sealed class AppOptions
{
    public GachaWebExportOptions GachaWebExport { get; set; } = new();

    public ClientUserAgentAdminOptions ClientUserAgentAdmin { get; set; } = new();

    public TurnstileOptions Turnstile { get; set; } = new();

    public bool IsGachaWebExportAvailable => GachaWebExport.Enabled && GetTurnstileOptions().IsAvailable;

    public string JwtRaw { get; set; } = default!;

    public string MailerSecret { get; set; } = default!;

    public string RedisAddress { get; set; } = default!;

    public string RSAPrivateKey { get; set; } = default!;

    public string CdnEndpoint { get; set; } = default!;

    public string CdnToken { get; set; } = default!;

    public byte[] OAuthStateEncryptKey { get; set; } = default!;

    public AfdianOptions Afdian { get; set; } = default!;

    public Afdian2Options Afdian2 { get; set; } = default!;

    public DiscordOptions Discord { get; set; } = default!;

    public GenshinPizzaHelperOptions GenshinPizzaHelper { get; set; } = default!;

    public FufuOptions FufuOptions { get; set; } = default!;

    public SmtpOptions Smtp { get; set; } = default!;

    public GithubOptions Github { get; set; } = default!;
}
