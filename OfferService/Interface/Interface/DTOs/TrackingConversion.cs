using System;

namespace Interface.DTOs
{
    // One conversion reported by an advertiser postback (/p), matched to its click by ClickId ({cid}).
    public class TrackingConversion
    {
        public long Id { get; set; }

        public string ClickId { get; set; } = string.Empty;
        public string? Uid { get; set; }

        public long? OfferId { get; set; }
        public long? AdvertiserId { get; set; }
        public long? AffiliateId { get; set; }

        public string? AdvSub1 { get; set; }
        public string? AdvSub2 { get; set; }
        public string? AdvSub3 { get; set; }
        public string? AdvSub4 { get; set; }
        public string? AdvSub5 { get; set; }
        public string? AdvSub6 { get; set; }
        public string? AdvSub7 { get; set; }
        public string? AdvSub8 { get; set; }
        public string? AdvSub9 { get; set; }
        public string? AdvSub10 { get; set; }

        // sale amount sent by the advertiser (revenue share), revenue / payout worked out on receipt
        public decimal? Sale { get; set; }
        public decimal Revenue { get; set; }
        public decimal Payout { get; set; }
        public string Currency { get; set; } = "USD";
        public string? Event { get; set; }

        // "Global" (no oid) or "Offer"; and how it arrived: "s2s", "pixel" or "iframe"
        public string PostbackScope { get; set; } = "Global";
        public string PostbackType { get; set; } = "s2s";

        public string Status { get; set; } = "Approved";
        public string? Note { get; set; }

        public string? Ip { get; set; }
        public string? UserAgent { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
