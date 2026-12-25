using Interface.DTOs;

namespace Interface.Interface
{
    public interface ITracking
    {
        // network id (uid) and tracking domain used to build links
        Task<TrackingInfoDTO> GetInfoAsync();

        // /c — records the click and returns the advertiser URL to redirect to
        Task<ClickResultDTO> RecordClickAsync(ClickRequestDTO request);

        // /p — records the conversion for a click
        Task<PostbackResultDTO> RecordPostbackAsync(PostbackRequestDTO request);

        Task<IEnumerable<ConversionLogDTO>> GetConversionsAsync(DateTime? from, DateTime? to, long? offerId, long? affiliateId, long? advertiserId);

        Task<IEnumerable<TrackingStatDTO>> GetStatsAsync(DateTime? from, DateTime? to);

        Task<IEnumerable<OfferAffiliate>> GetOfferAffiliatesAsync(long? offerId);

        Task<OfferAffiliate> SetOfferAffiliateAsync(OfferAffiliateRequestDTO request);
    }
}
