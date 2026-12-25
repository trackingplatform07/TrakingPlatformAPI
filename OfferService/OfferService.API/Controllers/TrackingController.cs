using Interface.DTOs;
using Interface.Interface;
using Microsoft.AspNetCore.Mvc;

namespace OfferService.API.Controllers
{
    // Public tracking links:
    //   /c — affiliate click: records the click and redirects to the advertiser URL (tokens filled in)
    //   /p — advertiser postback (S2S, image pixel or iframe): records the conversion for {cid}
    [ApiController]
    public class TrackingController : ControllerBase
    {
        // 1x1 transparent GIF returned to image-pixel postbacks
        private static readonly byte[] TransparentGif = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7");

        private readonly ITracking _service;

        public TrackingController(ITracking service)
        {
            _service = service;
        }

        [HttpGet("c")]
        public async Task<IActionResult> Click()
        {
            var q = Request.Query;
            var request = new ClickRequestDTO
            {
                Uid = q["uid"],
                Oid = ParseLong(q["oid"]),
                AffId = ParseLong(FirstOf(q["affid"], q["aff_id"], q["a"])),
                SubAffId = FirstOf(q["sub_affid"], q["sub_aff_id"]),
                AffClickId = q["aff_click_id"],
                DeepLink = q["deep_link"],
                CreativeId = q["creativeid"],
                DeviceId = q["deviceid"],
                Source = q["source"],
                GaidId = q["gaidid"],
                AoId = q["aoid"],
                IosId = q["iosid"],
                Ip = ClientIp(),
                UserAgent = Request.Headers.UserAgent.ToString(),
                Country = FirstOf(Request.Headers["CF-IPCountry"], Request.Headers["X-Country-Code"]),
                Referrer = Request.Headers.Referer.ToString(),
            };
            for (var i = 1; i <= 10; i++) request.AffSubs[i] = FirstOf(q[$"affsub{i}"], q[$"aff_sub{i}"]);

            var result = await _service.RecordClickAsync(request);
            if (!result.Ok || string.IsNullOrWhiteSpace(result.RedirectUrl))
                return NotFound(result.Error ?? "Unable to track this click.");

            return Redirect(result.RedirectUrl);
        }

        [HttpGet("p")]
        public async Task<IActionResult> Postback()
        {
            var q = Request.Query;
            var request = new PostbackRequestDTO
            {
                Uid = q["uid"],
                Oid = ParseLong(q["oid"]),
                Cid = FirstOf(q["cid"], q["tid"]),
                Sale = q["sale"],
                Payout = q["payout"],
                Currency = q["currency"],
                Event = q["event"],
                Type = q["t"],
                Ip = ClientIp(),
                UserAgent = Request.Headers.UserAgent.ToString(),
            };
            for (var i = 1; i <= 10; i++) request.AdvSubs[i] = FirstOf(q[$"advsub{i}"], q[$"adv_sub{i}"]);

            var result = await _service.RecordPostbackAsync(request);

            // pixel and iframe postbacks always get something the page can display
            var type = (request.Type ?? string.Empty).ToLowerInvariant();
            if (type == "pixel") return File(TransparentGif, "image/gif");
            if (type == "iframe") return Content("<!doctype html><html><body></body></html>", "text/html");

            return result.Ok ? Ok(result.Message) : BadRequest(result.Message);
        }

        // the visitor's IP behind the Apache reverse proxy
        private string? ClientIp()
        {
            var forwarded = Request.Headers["X-Forwarded-For"].ToString();
            if (!string.IsNullOrWhiteSpace(forwarded)) return forwarded.Split(',')[0].Trim();
            var ip = HttpContext.Connection.RemoteIpAddress;
            if (ip is null) return null;
            return ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4().ToString() : ip.ToString();
        }

        private static string? FirstOf(params string?[] values) => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));

        private static long? ParseLong(string? value) => long.TryParse(value, out var number) ? number : null;
    }
}
