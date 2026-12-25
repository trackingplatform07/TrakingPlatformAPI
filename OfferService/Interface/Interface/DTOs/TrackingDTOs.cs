using System;
using System.Collections.Generic;

namespace Interface.DTOs
{
    public class TrackingInfoDTO
    {
        public string Uid { get; set; } = "1";
        public string? TrackingDomain { get; set; }
        public string DefaultCurrency { get; set; } = "USD";
    }

    // query parameters of the affiliate click link /c
    public class ClickRequestDTO
    {
        public string? Uid { get; set; }
        public long? Oid { get; set; }
        public long? AffId { get; set; }
        public string? SubAffId { get; set; }
        public string? AffClickId { get; set; }
        public Dictionary<int, string?> AffSubs { get; set; } = new();
        public string? DeepLink { get; set; }
        public string? CreativeId { get; set; }
        public string? DeviceId { get; set; }
        public string? Source { get; set; }
        public string? GaidId { get; set; }
        public string? AoId { get; set; }
        public string? IosId { get; set; }

        // from the request itself
        public string? Ip { get; set; }
        public string? UserAgent { get; set; }
        public string? Country { get; set; }
        public string? Referrer { get; set; }
    }

    public class ClickResultDTO
    {
        public bool Ok { get; set; }
        public string? Error { get; set; }
        public string? ClickId { get; set; }
        public string? RedirectUrl { get; set; }
    }

    // query parameters of the advertiser postback /p
    public class PostbackRequestDTO
    {
        public string? Uid { get; set; }
        public long? Oid { get; set; }
        public string? Cid { get; set; }
        public Dictionary<int, string?> AdvSubs { get; set; } = new();
        public string? Sale { get; set; }
        public string? Payout { get; set; }
        public string? Currency { get; set; }
        public string? Event { get; set; }

        // "s2s" (default), "pixel" or "iframe"
        public string? Type { get; set; }
        public string? Ip { get; set; }
        public string? UserAgent { get; set; }
    }

    public class PostbackResultDTO
    {
        public bool Ok { get; set; }
        public string Message { get; set; } = string.Empty;
        public long? ConversionId { get; set; }
    }

    // clicks / conversions / money per offer and affiliate (Reports)
    public class TrackingStatDTO
    {
        public long? OfferId { get; set; }
        public long? AffiliateId { get; set; }
        public int Clicks { get; set; }
        public int UniqueClicks { get; set; }
        public int Conversions { get; set; }
        public decimal Revenue { get; set; }
        public decimal Payout { get; set; }
        public decimal Sale { get; set; }
    }
}

namespace Interface.DTOs
{
    // a conversion with the details of the click it came from (Conversion Logs)
    public class ConversionLogDTO
    {
        public TrackingConversion Conversion { get; set; } = new();
        public string? ClickIp { get; set; }
        public DateTime? ClickTime { get; set; }
        public string? SubAffId { get; set; }
        public string? AffClickId { get; set; }
        public string?[] AffSubs { get; set; } = new string?[10];
        public string? Source { get; set; }
        public string? DeviceId { get; set; }
        public string? GaidId { get; set; }
        public string? AoId { get; set; }
        public string? IosId { get; set; }
        public string? CreativeId { get; set; }
        public string? Country { get; set; }
        public string? Os { get; set; }
    }
}
