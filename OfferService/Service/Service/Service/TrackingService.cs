using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Interface.DTOs;
using Interface.Interface;
using Microsoft.EntityFrameworkCore;
using Service.Context;

namespace Service.Services
{
    // Click tracking (/c) and advertiser postbacks (/p).
    public class TrackingService : ITracking
    {
        private readonly OfferCategoryDbContext _context;

        // every ISO 4217 code the runtime knows (valid postback currencies)
        private static readonly HashSet<string> IsoCurrencies = CultureInfo
            .GetCultures(CultureTypes.SpecificCultures)
            .Select(culture => { try { return new RegionInfo(culture.Name).ISOCurrencySymbol; } catch { return null; } })
            .Where(code => !string.IsNullOrEmpty(code))
            .Select(code => code!.ToUpperInvariant())
            .ToHashSet();

        public TrackingService(OfferCategoryDbContext context)
        {
            _context = context;
        }

        public async Task<TrackingInfoDTO> GetInfoAsync()
        {
            var settings = await _context.NetworkSettings.OrderBy(x => x.Id).FirstOrDefaultAsync();
            var domain = FirstNonEmpty(settings?.CustomTrackingDomain, settings?.TrackingDomain, settings?.DefaultTrackingDomain);
            return new TrackingInfoDTO
            {
                Uid = (settings?.Id ?? 1).ToString(CultureInfo.InvariantCulture),
                TrackingDomain = domain,
                DefaultCurrency = string.IsNullOrWhiteSpace(settings?.Currency) ? "USD" : settings!.Currency!.Trim().ToUpperInvariant(),
            };
        }

        // ---------------------------------------------------------------- click

        public async Task<ClickResultDTO> RecordClickAsync(ClickRequestDTO request)
        {
            var info = await GetInfoAsync();
            if (!string.IsNullOrWhiteSpace(request.Uid) && request.Uid.Trim() != info.Uid)
                return new ClickResultDTO { Error = "Unknown uid." };
            if (request.Oid is null)
                return new ClickResultDTO { Error = "Missing offer id (oid)." };

            var offer = await _context.Offer.FirstOrDefaultAsync(x => x.Id == request.Oid.Value && x.IsActive);
            if (offer is null)
                return new ClickResultDTO { Error = "Offer not found." };
            if (string.IsNullOrWhiteSpace(offer.OfferUrl))
                return new ClickResultDTO { Error = "The offer has no advertiser URL." };

            var (os, osVersion) = ParseOs(request.UserAgent);
            var click = new TrackingClick
            {
                ClickId = NewClickId(),
                Uid = info.Uid,
                OfferId = offer.Id,
                AdvertiserId = offer.AdvertiserId,
                AffiliateId = request.AffId,
                SubAffId = Trim(request.SubAffId),
                AffClickId = Trim(request.AffClickId),
                AffSub1 = Sub(request.AffSubs, 1),
                AffSub2 = Sub(request.AffSubs, 2),
                AffSub3 = Sub(request.AffSubs, 3),
                AffSub4 = Sub(request.AffSubs, 4),
                AffSub5 = Sub(request.AffSubs, 5),
                AffSub6 = Sub(request.AffSubs, 6),
                AffSub7 = Sub(request.AffSubs, 7),
                AffSub8 = Sub(request.AffSubs, 8),
                AffSub9 = Sub(request.AffSubs, 9),
                AffSub10 = Sub(request.AffSubs, 10),
                DeepLink = Trim(request.DeepLink),
                CreativeId = Trim(request.CreativeId),
                DeviceId = Trim(request.DeviceId),
                Source = Trim(request.Source),
                GaidId = Trim(request.GaidId),
                AoId = Trim(request.AoId),
                IosId = Trim(request.IosId),
                Ip = Trim(request.Ip),
                UserAgent = Trim(request.UserAgent),
                Country = Trim(request.Country),
                Os = os,
                OsVersion = osVersion,
                Referrer = Trim(request.Referrer),
                CreatedOn = DateTime.UtcNow,
            };

            click.RedirectUrl = FillTokens(offer.OfferUrl!, click, offer);
            _context.TrackingClicks.Add(click);
            await _context.SaveChangesAsync();

            return new ClickResultDTO { Ok = true, ClickId = click.ClickId, RedirectUrl = click.RedirectUrl };
        }

        // advertiser URL tokens / macros (Create Offer > Offer URL)
        private static string FillTokens(string url, TrackingClick click, Offer offer)
        {
            string enc(string? value) => Uri.EscapeDataString(value ?? string.Empty);
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["cid"] = enc(click.ClickId),
                ["tid"] = enc(click.ClickId),
                ["affid"] = enc(click.AffiliateId?.ToString(CultureInfo.InvariantCulture)),
                ["aff_id"] = enc(click.AffiliateId?.ToString(CultureInfo.InvariantCulture)),
                ["pid"] = enc(click.AffiliateId?.ToString(CultureInfo.InvariantCulture)),
                ["advid"] = enc(click.AdvertiserId?.ToString(CultureInfo.InvariantCulture)),
                ["sub_affid"] = enc(click.SubAffId),
                ["sub_aff_id"] = enc(click.SubAffId),
                ["aff_click_id"] = enc(click.AffClickId),
                ["deep_link"] = enc(click.DeepLink),
                ["creativeid"] = enc(click.CreativeId),
                ["ip"] = enc(click.Ip),
                ["oid"] = enc(offer.Id.ToString(CultureInfo.InvariantCulture)),
                ["offername"] = enc(offer.OfferName),
                ["useragent"] = enc(click.UserAgent),
                ["rawuseragent"] = click.UserAgent ?? string.Empty,
                ["country"] = enc(click.Country),
                ["timestamp"] = enc(click.CreatedOn.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                ["deviceid"] = enc(click.DeviceId),
                ["source"] = enc(click.Source),
                ["gaidid"] = enc(click.GaidId),
                ["aoid"] = enc(click.AoId),
                ["iosid"] = enc(click.IosId),
                ["os"] = enc(click.Os),
                ["osver"] = enc(click.OsVersion),
            };
            var subs = new[] { click.AffSub1, click.AffSub2, click.AffSub3, click.AffSub4, click.AffSub5, click.AffSub6, click.AffSub7, click.AffSub8, click.AffSub9, click.AffSub10 };
            for (var i = 0; i < subs.Length; i++)
            {
                values[$"affsub{i + 1}"] = enc(subs[i]);
                values[$"aff_sub{i + 1}"] = enc(subs[i]);
            }

            return Regex.Replace(url.Trim(), @"\{([a-zA-Z0-9_]+)\}", match =>
            {
                var token = match.Groups[1].Value.ToLowerInvariant();
                // random tokens differ on every click
                if (token == "random") return RandomString(11, "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789");
                if (token == "random1") return RandomString(5, "0123456789");
                if (token == "random2") return RandomString(5, "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ");
                return values.TryGetValue(token, out var value) ? value : match.Value;
            });
        }

        // ------------------------------------------------------------- postback

        public async Task<PostbackResultDTO> RecordPostbackAsync(PostbackRequestDTO request)
        {
            var info = await GetInfoAsync();
            if (string.IsNullOrWhiteSpace(request.Cid) || request.Cid.Contains('{'))
                return new PostbackResultDTO { Message = "Missing click id (cid)." };
            if (!string.IsNullOrWhiteSpace(request.Uid) && request.Uid.Trim() != info.Uid)
                return new PostbackResultDTO { Message = "Unknown uid." };

            var cid = request.Cid.Trim();
            var click = await _context.TrackingClicks.FirstOrDefaultAsync(x => x.ClickId == cid);
            if (click is null)
                return new PostbackResultDTO { Message = "Unknown click id (cid)." };

            // offer-based postback: the offer must be the click's offer
            if (request.Oid is not null && request.Oid != click.OfferId)
                return new PostbackResultDTO { Message = "The offer id (oid) does not match the click." };

            var eventName = Trim(request.Event);
            var duplicate = await _context.TrackingConversions.AnyAsync(x => x.ClickId == cid && x.Event == eventName && x.Status != "Rejected");
            if (duplicate)
                return new PostbackResultDTO { Message = eventName is null ? "This click already converted." : $"Event '{eventName}' already recorded for this click." };

            var offer = await _context.Offer.FirstOrDefaultAsync(x => x.Id == click.OfferId);
            var sale = ParseMoney(request.Sale);
            var payoutParam = ParseMoney(request.Payout);

            // revenue: % of the sale for revenue-share (CPS) offers, else the offer's advertiser price
            var advertiserPrice = offer?.AdvertiserPrice ?? 0m;
            var revenue = IsRevenueShare(offer?.AdvertiserModel) && sale is not null ? Math.Round(sale.Value * advertiserPrice / 100m, 4) : advertiserPrice;
            // payout: dynamic payout when sent, else % of the sale (CPS) or the offer's affiliate price
            var affiliatePrice = offer?.AffiliatePrice ?? 0m;
            var payout = payoutParam ?? (IsRevenueShare(offer?.AffiliateModel) && sale is not null ? Math.Round(sale.Value * affiliatePrice / 100m, 4) : affiliatePrice);

            // currency: a valid 3-letter code, otherwise the offer / network default
            var currency = (request.Currency ?? string.Empty).Trim().ToUpperInvariant();
            string? note = null;
            if (!IsoCurrencies.Contains(currency))
            {
                if (!string.IsNullOrEmpty(currency)) note = $"Invalid currency '{request.Currency}', default used.";
                currency = FirstNonEmpty(offer?.AdvertiserCurrency, info.DefaultCurrency)!.ToUpperInvariant();
                if (!IsoCurrencies.Contains(currency)) currency = "USD";
            }

            var type = (request.Type ?? "s2s").Trim().ToLowerInvariant();
            if (type != "pixel" && type != "iframe") type = "s2s";

            var conversion = new TrackingConversion
            {
                ClickId = cid,
                Uid = info.Uid,
                OfferId = click.OfferId,
                AdvertiserId = click.AdvertiserId,
                AffiliateId = click.AffiliateId,
                AdvSub1 = Sub(request.AdvSubs, 1),
                AdvSub2 = Sub(request.AdvSubs, 2),
                AdvSub3 = Sub(request.AdvSubs, 3),
                AdvSub4 = Sub(request.AdvSubs, 4),
                AdvSub5 = Sub(request.AdvSubs, 5),
                AdvSub6 = Sub(request.AdvSubs, 6),
                AdvSub7 = Sub(request.AdvSubs, 7),
                AdvSub8 = Sub(request.AdvSubs, 8),
                AdvSub9 = Sub(request.AdvSubs, 9),
                AdvSub10 = Sub(request.AdvSubs, 10),
                Sale = sale,
                Revenue = revenue,
                Payout = payout,
                Currency = currency,
                Event = eventName,
                PostbackScope = request.Oid is null ? "Global" : "Offer",
                PostbackType = type,
                Status = "Approved",
                Note = note,
                Ip = Trim(request.Ip),
                UserAgent = Trim(request.UserAgent),
                CreatedOn = DateTime.UtcNow,
            };

            _context.TrackingConversions.Add(conversion);
            await _context.SaveChangesAsync();
            return new PostbackResultDTO { Ok = true, Message = "Conversion recorded.", ConversionId = conversion.Id };
        }

        // ----------------------------------------------------------------- data

        public async Task<IEnumerable<ConversionLogDTO>> GetConversionsAsync(DateTime? from, DateTime? to, long? offerId, long? affiliateId, long? advertiserId)
        {
            var query = _context.TrackingConversions.AsNoTracking().AsQueryable();
            if (from.HasValue) { var f = ToUtc(from.Value); query = query.Where(x => x.CreatedOn >= f); }
            if (to.HasValue) { var t = ToUtc(to.Value); query = query.Where(x => x.CreatedOn <= t); }
            if (offerId.HasValue) query = query.Where(x => x.OfferId == offerId);
            if (affiliateId.HasValue) query = query.Where(x => x.AffiliateId == affiliateId);
            if (advertiserId.HasValue) query = query.Where(x => x.AdvertiserId == advertiserId);
            var conversions = await query.OrderByDescending(x => x.CreatedOn).Take(5000).ToListAsync();

            // the clicks these conversions came from
            var clickIds = conversions.Select(x => x.ClickId).Distinct().ToList();
            var clicks = await _context.TrackingClicks.AsNoTracking().Where(x => clickIds.Contains(x.ClickId)).ToDictionaryAsync(x => x.ClickId);

            return conversions.Select(conversion =>
            {
                clicks.TryGetValue(conversion.ClickId, out var click);
                return new ConversionLogDTO
                {
                    Conversion = conversion,
                    ClickIp = click?.Ip,
                    ClickTime = click?.CreatedOn,
                    SubAffId = click?.SubAffId,
                    AffClickId = click?.AffClickId,
                    AffSubs = click is null ? new string?[10] : new[] { click.AffSub1, click.AffSub2, click.AffSub3, click.AffSub4, click.AffSub5, click.AffSub6, click.AffSub7, click.AffSub8, click.AffSub9, click.AffSub10 },
                    Source = click?.Source,
                    DeviceId = click?.DeviceId,
                    GaidId = click?.GaidId,
                    AoId = click?.AoId,
                    IosId = click?.IosId,
                    CreativeId = click?.CreativeId,
                    Country = click?.Country,
                    Os = click?.Os,
                };
            }).ToList();
        }

        public async Task<IEnumerable<TrackingStatDTO>> GetStatsAsync(DateTime? from, DateTime? to)
        {
            var clicks = _context.TrackingClicks.AsNoTracking().AsQueryable();
            var conversions = _context.TrackingConversions.AsNoTracking().Where(x => x.Status != "Rejected");
            if (from.HasValue) { var f = ToUtc(from.Value); clicks = clicks.Where(x => x.CreatedOn >= f); conversions = conversions.Where(x => x.CreatedOn >= f); }
            if (to.HasValue) { var t = ToUtc(to.Value); clicks = clicks.Where(x => x.CreatedOn <= t); conversions = conversions.Where(x => x.CreatedOn <= t); }

            var clickStats = await clicks
                .GroupBy(x => new { x.OfferId, x.AffiliateId })
                .Select(g => new { g.Key.OfferId, g.Key.AffiliateId, Clicks = g.Count(), Unique = g.Select(x => x.Ip).Distinct().Count() })
                .ToListAsync();
            var conversionStats = await conversions
                .GroupBy(x => new { x.OfferId, x.AffiliateId })
                .Select(g => new { g.Key.OfferId, g.Key.AffiliateId, Conversions = g.Count(), Revenue = g.Sum(x => x.Revenue), Payout = g.Sum(x => x.Payout), Sale = g.Sum(x => x.Sale ?? 0m) })
                .ToListAsync();

            var keys = clickStats.Select(x => (x.OfferId, x.AffiliateId))
                .Union(conversionStats.Select(x => (x.OfferId, x.AffiliateId)))
                .Distinct();
            return keys.Select(key =>
            {
                var c = clickStats.FirstOrDefault(x => x.OfferId == key.OfferId && x.AffiliateId == key.AffiliateId);
                var v = conversionStats.FirstOrDefault(x => x.OfferId == key.OfferId && x.AffiliateId == key.AffiliateId);
                return new TrackingStatDTO
                {
                    OfferId = key.OfferId,
                    AffiliateId = key.AffiliateId,
                    Clicks = c?.Clicks ?? 0,
                    UniqueClicks = c?.Unique ?? 0,
                    Conversions = v?.Conversions ?? 0,
                    Revenue = v?.Revenue ?? 0m,
                    Payout = v?.Payout ?? 0m,
                    Sale = v?.Sale ?? 0m,
                };
            }).ToList();
        }

        public async Task<IEnumerable<OfferAffiliate>> GetOfferAffiliatesAsync(long? offerId)
        {
            var query = _context.OfferAffiliates.AsNoTracking().AsQueryable();
            if (offerId.HasValue) query = query.Where(x => x.OfferId == offerId);
            return await query.OrderBy(x => x.OfferId).ThenBy(x => x.AffiliateId).ToListAsync();
        }

        public async Task<OfferAffiliate> SetOfferAffiliateAsync(OfferAffiliateRequestDTO request)
        {
            var status = string.Equals(request.Status, "Rejected", StringComparison.OrdinalIgnoreCase) ? "Rejected" : "Assigned";
            var row = await _context.OfferAffiliates.FirstOrDefaultAsync(x => x.OfferId == request.OfferId && x.AffiliateId == request.AffiliateId);
            if (row is null)
            {
                row = new OfferAffiliate { OfferId = request.OfferId, AffiliateId = request.AffiliateId, CreatedOn = DateTime.UtcNow };
                _context.OfferAffiliates.Add(row);
            }
            row.Status = status;
            row.ModifiedOn = DateTime.UtcNow;
            row.ModifiedBy = Trim(request.ModifiedBy);
            await _context.SaveChangesAsync();
            return row;
        }

        // -------------------------------------------------------------- helpers

        private static string NewClickId() => Guid.NewGuid().ToString("N");

        private static string RandomString(int length, string alphabet)
        {
            var chars = new char[length];
            for (var i = 0; i < length; i++) chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
            return new string(chars);
        }

        private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static string? Sub(Dictionary<int, string?> values, int index) => values.TryGetValue(index, out var value) ? Trim(value) : null;

        private static string? FirstNonEmpty(params string?[] values) => values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();

        private static bool IsRevenueShare(string? model) => !string.IsNullOrWhiteSpace(model) && model.Trim().ToLowerInvariant() is "cps" or "revshare" or "rev-share";

        private static decimal? ParseMoney(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Contains('{')) return null;
            return decimal.TryParse(value.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) && amount >= 0 ? amount : null;
        }

        private static DateTime ToUtc(DateTime value) => value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        // operating system and version from the user agent
        private static (string? os, string? version) ParseOs(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent)) return (null, null);
            var ua = userAgent;
            Match m;
            if ((m = Regex.Match(ua, @"Android\s*([\d.]+)?", RegexOptions.IgnoreCase)).Success) return ("Android", NullIfEmpty(m.Groups[1].Value));
            if ((m = Regex.Match(ua, @"(?:iPhone|iPad|iPod).*?OS\s([\d_]+)", RegexOptions.IgnoreCase)).Success) return ("iOS", m.Groups[1].Value.Replace('_', '.'));
            if ((m = Regex.Match(ua, @"Windows NT\s([\d.]+)", RegexOptions.IgnoreCase)).Success) return ("Windows", m.Groups[1].Value);
            if ((m = Regex.Match(ua, @"Mac OS X\s([\d_.]+)", RegexOptions.IgnoreCase)).Success) return ("macOS", m.Groups[1].Value.Replace('_', '.'));
            if (Regex.IsMatch(ua, "CrOS", RegexOptions.IgnoreCase)) return ("Chrome OS", null);
            if (Regex.IsMatch(ua, "Linux", RegexOptions.IgnoreCase)) return ("Linux", null);
            return ("Other", null);
        }

        private static string? NullIfEmpty(string value) => string.IsNullOrEmpty(value) ? null : value;
    }
}
