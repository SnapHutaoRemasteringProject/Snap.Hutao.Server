// Copyright (c) Snap.HutaoRemasteringProject. All rights reserved.
// Licensed under the MIT license.

using Quartz;
using Snap.Hutao.Server.Model.Context;
using Snap.Hutao.Server.Model.Entity.Unlocker;
using Snap.Hutao.Server.Model.Fufu;
using Snap.Hutao.Server.Option;

namespace Snap.Hutao.Server.Job;

public class FufuUidBanRefreshJob : IJob
{
    private readonly AppOptions appOptions;
    private readonly AppDbContext appDbContext;
    private readonly HttpClient httpClient;
    private readonly ILogger<FufuUidBanRefreshJob> logger;

    public FufuUidBanRefreshJob(AppOptions options, HttpClient httpClient, AppDbContext appDbContext, ILogger<FufuUidBanRefreshJob> logger)
    {
        this.appOptions = options;
        this.appDbContext = appDbContext;
        this.httpClient = httpClient;
        this.logger = logger;

        httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        FufuOptions fufuOptions = appOptions.Fufu;

        using HttpRequestMessage request = new(HttpMethod.Get, fufuOptions.UidBanQueryUri);
        using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        FufuUidBanQuery result = JsonSerializer.Deserialize<FufuUidBanQuery>(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false))!;

        int addedCount = 0;
        foreach (FufuUidBanItem ban in result.BannedList)
        {
            if (!appDbContext.UnlockerBanned.Any(b => b.Uid == ban.Uid.ToString()))
            {
                appDbContext.UnlockerBanned.Add(new()
                {
                    Uid = ban.Uid.ToString(),
                    Reason = ban.Reason,
                });

                logger.LogInformation("Added new ban: Uid={Uid}, Reason={Reason}", ban.Uid, ban.Reason);
                addedCount++;
            }
        }

        int syncedCount = 0;
        foreach (UnlockerBanned ban in appDbContext.UnlockerBanned)
        {
            if (!result.BannedList.Any(b => b.Uid.ToString() == ban.Uid))
            {
                FufuUidBanItem item = new()
                {
                    Uid = long.Parse(ban.Uid),
                    Reason = ban.Reason,
                };

                using HttpRequestMessage addRequest = new(HttpMethod.Post, fufuOptions.UidBanAddUri);
                addRequest.Headers.Add("x-api-token", $"{fufuOptions.ApiToken}");
                addRequest.Content = new StringContent(JsonSerializer.Serialize(item), Encoding.UTF8, "application/json");

                using HttpResponseMessage addResponse = await httpClient.SendAsync(addRequest, cancellationToken).ConfigureAwait(false);

                logger.LogInformation("Synced local ban to remote: Uid={Uid}, Reason={Reason}", ban.Uid, ban.Reason);
                syncedCount++;
            }
        }

        logger.LogInformation("FufuUidBan refresh completed: {Added} added from remote, {Synced} synced to remote, {Total} total local bans",
            addedCount, syncedCount, result.BannedList.Length);

        await appDbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
