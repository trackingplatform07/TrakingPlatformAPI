using System;

namespace Interface.DTOs
{
    // One click on an affiliate tracking link (/c). ClickId is the platform transaction id
    // ({cid}) that the advertiser sends back on the postback (/p).
    public class TrackingClick
    {
        public long Id { get; set; }

        public string ClickId { get; set; } = string.Empty;
        public string? Uid { get; set; }

        public long? OfferId { get; set; }
        public long? AdvertiserId { get; set; }
        public long? AffiliateId { get; set; }

        public string? SubAffId { get; set; }
        public string? AffClickId { get; set; }
        public string? AffSub1 { get; set; }
        public string? AffSub2 { get; set; }
        public string? AffSub3 { get; set; }
        public string? AffSub4 { get; set; }
        public string? AffSub5 { get; set; }
        public string? AffSub6 { get; set; }
        public string? AffSub7 { get; set; }
        public string? AffSub8 { get; set; }
        public string? AffSub9 { get; set; }
        public string? AffSub10 { get; set; }

        public string? DeepLink { get; set; }
        public string? CreativeId { get; set; }
        public string? DeviceId { get; set; }
        public string? Source { get; set; }
        public string? GaidId { get; set; }
        public string? AoId { get; set; }
        public string? IosId { get; set; }

        public string? Ip { get; set; }
        public string? UserAgent { get; set; }
        public string? Country { get; set; }
        public string? Os { get; set; }
        public string? OsVersion { get; set; }
        public string? Referrer { get; set; }

        // advertiser URL after the tokens were filled in
        public string? RedirectUrl { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
