using Interface.DTOs;
using Interface.Interface;
using Microsoft.AspNetCore.Mvc;

namespace OfferService.API.Controllers
{
    // Tracking data for the UI: link settings, conversion log, report totals, offer assignments.
    [Route("api/Tracking")]
    [ApiController]
    public class TrackingDataController : ControllerBase
    {
        private readonly ITracking _service;

        public TrackingDataController(ITracking service)
        {
            _service = service;
        }

        [HttpGet("info")]
        public async Task<IActionResult> Info() => Ok(await _service.GetInfoAsync());

        [HttpGet("conversions")]
        public async Task<IActionResult> Conversions([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] long? offerId, [FromQuery] long? affiliateId, [FromQuery] long? advertiserId)
            => Ok(await _service.GetConversionsAsync(from, to, offerId, affiliateId, advertiserId));

        [HttpGet("stats")]
        public async Task<IActionResult> Stats([FromQuery] DateTime? from, [FromQuery] DateTime? to)
            => Ok(await _service.GetStatsAsync(from, to));

        [HttpGet("offer-affiliates")]
        public async Task<IActionResult> OfferAffiliates([FromQuery] long? offerId)
            => Ok(await _service.GetOfferAffiliatesAsync(offerId));

        [HttpPost("offer-affiliates")]
        public async Task<IActionResult> SetOfferAffiliate([FromBody] OfferAffiliateRequestDTO request)
        {
            if (request is null || request.OfferId <= 0 || request.AffiliateId <= 0)
                return BadRequest("Offer id and affiliate id are required.");
            return Ok(await _service.SetOfferAffiliateAsync(request));
        }
    }
}
