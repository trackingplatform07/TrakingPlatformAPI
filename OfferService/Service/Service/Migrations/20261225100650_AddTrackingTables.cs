using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Service.Migrations
{
    /// <inheritdoc />
    public partial class AddTrackingTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OfferAffiliates",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OfferId = table.Column<long>(type: "bigint", nullable: false),
                    AffiliateId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferAffiliates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrackingClicks",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClickId = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Uid = table.Column<string>(type: "text", nullable: true),
                    OfferId = table.Column<long>(type: "bigint", nullable: true),
                    AdvertiserId = table.Column<long>(type: "bigint", nullable: true),
                    AffiliateId = table.Column<long>(type: "bigint", nullable: true),
                    SubAffId = table.Column<string>(type: "text", nullable: true),
                    AffClickId = table.Column<string>(type: "text", nullable: true),
                    AffSub1 = table.Column<string>(type: "text", nullable: true),
                    AffSub2 = table.Column<string>(type: "text", nullable: true),
                    AffSub3 = table.Column<string>(type: "text", nullable: true),
                    AffSub4 = table.Column<string>(type: "text", nullable: true),
                    AffSub5 = table.Column<string>(type: "text", nullable: true),
                    AffSub6 = table.Column<string>(type: "text", nullable: true),
                    AffSub7 = table.Column<string>(type: "text", nullable: true),
                    AffSub8 = table.Column<string>(type: "text", nullable: true),
                    AffSub9 = table.Column<string>(type: "text", nullable: true),
                    AffSub10 = table.Column<string>(type: "text", nullable: true),
                    DeepLink = table.Column<string>(type: "text", nullable: true),
                    CreativeId = table.Column<string>(type: "text", nullable: true),
                    DeviceId = table.Column<string>(type: "text", nullable: true),
                    Source = table.Column<string>(type: "text", nullable: true),
                    GaidId = table.Column<string>(type: "text", nullable: true),
                    AoId = table.Column<string>(type: "text", nullable: true),
                    IosId = table.Column<string>(type: "text", nullable: true),
                    Ip = table.Column<string>(type: "text", nullable: true),
                    UserAgent = table.Column<string>(type: "text", nullable: true),
                    Country = table.Column<string>(type: "text", nullable: true),
                    Os = table.Column<string>(type: "text", nullable: true),
                    OsVersion = table.Column<string>(type: "text", nullable: true),
                    Referrer = table.Column<string>(type: "text", nullable: true),
                    RedirectUrl = table.Column<string>(type: "text", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackingClicks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TrackingConversions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClickId = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Uid = table.Column<string>(type: "text", nullable: true),
                    OfferId = table.Column<long>(type: "bigint", nullable: true),
                    AdvertiserId = table.Column<long>(type: "bigint", nullable: true),
                    AffiliateId = table.Column<long>(type: "bigint", nullable: true),
                    AdvSub1 = table.Column<string>(type: "text", nullable: true),
                    AdvSub2 = table.Column<string>(type: "text", nullable: true),
                    AdvSub3 = table.Column<string>(type: "text", nullable: true),
                    AdvSub4 = table.Column<string>(type: "text", nullable: true),
                    AdvSub5 = table.Column<string>(type: "text", nullable: true),
                    AdvSub6 = table.Column<string>(type: "text", nullable: true),
                    AdvSub7 = table.Column<string>(type: "text", nullable: true),
                    AdvSub8 = table.Column<string>(type: "text", nullable: true),
                    AdvSub9 = table.Column<string>(type: "text", nullable: true),
                    AdvSub10 = table.Column<string>(type: "text", nullable: true),
                    Sale = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    Revenue = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Payout = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Event = table.Column<string>(type: "text", nullable: true),
                    PostbackScope = table.Column<string>(type: "text", nullable: false),
                    PostbackType = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: true),
                    Ip = table.Column<string>(type: "text", nullable: true),
                    UserAgent = table.Column<string>(type: "text", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackingConversions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OfferAffiliates_OfferId_AffiliateId",
                table: "OfferAffiliates",
                columns: new[] { "OfferId", "AffiliateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrackingClicks_ClickId",
                table: "TrackingClicks",
                column: "ClickId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrackingClicks_CreatedOn",
                table: "TrackingClicks",
                column: "CreatedOn");

            migrationBuilder.CreateIndex(
                name: "IX_TrackingClicks_OfferId_AffiliateId",
                table: "TrackingClicks",
                columns: new[] { "OfferId", "AffiliateId" });

            migrationBuilder.CreateIndex(
                name: "IX_TrackingConversions_ClickId",
                table: "TrackingConversions",
                column: "ClickId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackingConversions_CreatedOn",
                table: "TrackingConversions",
                column: "CreatedOn");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OfferAffiliates");

            migrationBuilder.DropTable(
                name: "TrackingClicks");

            migrationBuilder.DropTable(
                name: "TrackingConversions");
        }
    }
}
