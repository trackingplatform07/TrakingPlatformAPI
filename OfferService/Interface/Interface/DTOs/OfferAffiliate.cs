using System;

namespace Interface.DTOs
{
    // An affiliate's access to an offer (Create / Edit Offer > Affiliates): "Assigned" or "Rejected".
    public class OfferAffiliate
    {
        public long Id { get; set; }

        public long OfferId { get; set; }
        public long AffiliateId { get; set; }

        public string Status { get; set; } = "Assigned";

        public DateTime CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
    }

    public class OfferAffiliateRequestDTO
    {
        public long OfferId { get; set; }
        public long AffiliateId { get; set; }
        public string Status { get; set; } = "Assigned";
        public string? ModifiedBy { get; set; }
    }
}
