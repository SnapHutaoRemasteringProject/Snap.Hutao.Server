// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Server.Model.Response;

/// <summary>
/// 仅包含 retcode、message 与 data 的响应封套，用于不需要 code / l10nKey 兼容字段的接口。
/// data 为 null 时不会输出该字段。
/// </summary>
/// <typeparam name="T">data 字段的类型。</typeparam>
public class SimpleResponse<T>
{
    public SimpleResponse(ReturnCode code, string message, T? data)
    {
        RetCode = code;
        Message = message;
        Data = data;
    }

    [JsonPropertyName("retcode")]
    public ReturnCode RetCode { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("data")]
    public T? Data { get; set; }

    public static IActionResult Fail(ReturnCode code, string msg)
    {
        return new JsonResult(new SimpleResponse<T>(code, msg, default));
    }

    public static IActionResult Success(string msg, T data)
    {
        return new JsonResult(new SimpleResponse<T>(ReturnCode.Success, msg, data));
    }
}
