using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace be.kip.Migrations
{
    /// <inheritdoc />
    public partial class AddedCourtFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CourtFiles",
                schema: "File",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FileType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DecisionNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CourtDate = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourtFiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FileCourtFiles",
                schema: "File",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileId = table.Column<Guid>(type: "uuid", nullable: false),
                    CourtId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileCourtFiles", x => new { x.Id, x.FileId, x.CourtId });
                    table.ForeignKey(
                        name: "FK_FileCourtFiles_CourtFiles_CourtId",
                        column: x => x.CourtId,
                        principalSchema: "File",
                        principalTable: "CourtFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FileCourtFiles_DecisionFiles_FileId",
                        column: x => x.FileId,
                        principalSchema: "File",
                        principalTable: "DecisionFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("7eec7605-6bf0-4759-abd4-5c03abadd9d7"),
                column: "ConcurrencyStamp",
                value: "407555fc-a5f8-4dac-bdcc-0f6cbc593259");

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("fa1c88f0-e61c-4ccf-8df9-6f4dd4c5d1cc"),
                column: "ConcurrencyStamp",
                value: "54b6cd6a-9a99-4f39-b0ea-5608f1050e84");

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("01adef3e-c240-47a8-b5fd-1c0b713e0d9a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0211d5d4-95ee-4968-a9f1-3a87cb6a3fc1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0c0e64b4-b86b-4e03-bf8b-cb53d2ff87b7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0cd0f520-7281-44e7-8a09-d2b25fdc84d7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0e3a8147-cf29-4491-879f-37b32b387fd7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0e76119e-4d77-4d6b-b1b4-0c52b497e144"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0f127e06-8cc1-4cb5-8c48-5206f893eff3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("19d67a6f-f6e0-4956-a91a-509020452295"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("1b354ee3-bd63-4907-9375-cfd6d87150cb"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("1e14b0cb-7722-4e0b-a410-83a3d9a2326c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("215f3461-b6e2-4520-9c14-00926c20f63d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("2434acff-580d-4cf3-b5c0-2bb3e48e16fc"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("2b1c93e3-8cc2-44d2-ae7a-b08dd40ebc58"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("2f7b9a84-3bb0-40c3-9e1c-7aaf84dd850e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("31f2549d-0461-4c1c-b3d9-633ae0134b5d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3769f918-b9d8-4950-b35f-f1b9fa3cdd24"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3a60dcf4-7c70-404e-a5c7-c23874db30a6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3e42227e-b2a7-4d5a-a248-0464c6d1fcb6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3e4f5a62-8e49-4e42-8f3d-5df60b7c5e8e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("416f1ed7-9c13-4dc1-85aa-bc345fc55990"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("42a3aa4e-b1e3-4e06-a508-2ffbd008d64d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4783e529-5804-4d14-a75e-88de9a1e18c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("490ac430-8e8c-44ad-aedb-c2b70b8f4f3f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4b6a3ae9-cd98-4f02-8773-48db378fcbe9"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4b74e94a-3bf8-43a7-be2c-c8bf2b3f5369"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4c7e23a0-76b1-47c3-a123-9b7903fc1d79"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4f52c7c7-6c66-4687-94f3-6c1a16e880d6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("63531e07-0b9f-49ae-bba9-d7012fe8be14"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("64dc4df3-6bd5-442e-9a46-631256f2d84d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("65d37788-4f92-41f9-b754-44dc2ec3393f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("66d02915-8828-46ae-9a4e-fbd5ae76a9ae"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("69db5c31-14c1-4f85-bc72-5291e244938f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("6a5a92a0-0a6f-4c42-96f1-65bb1e2faace"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("6b5cf099-f648-43ff-9d6c-3364b3bbd48a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("73929829-3e65-46d4-b7d2-7b1df28eb4c0"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("73c0e236-fd6c-4a0c-b62e-5a6c9f3d79b9"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("76e0d1b5-4fb1-4dc2-84c3-b3139b35c4ad"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("78bbcb80-2999-4b9c-9356-f80a11851a9c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("7a59d36e-d28d-4f7d-b2e2-b705f54ec498"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("81f1f4bc-4b7a-43a5-950a-23b70c7fc42b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("857a4461-748e-4994-b7b1-dc23289194de"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("89e52c34-3f43-4d89-9706-b8ab1f0fc55f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8a089e7a-4c23-46d8-aeb1-1c01e25a7c3c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8a1c2556-426b-4e92-9b7e-91bfb992e7ee"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8a4d1983-3e12-407e-8736-c51a6e23960d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8c09a6c7-b9b0-4748-b3b0-1a9a2f9e3771"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8c3520f4-efdc-426a-82f7-3bd155e3dbd6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8fa2f754-91b4-44d5-8bfa-c14e3b1c21cd"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8fa6f60e-7343-4afa-a388-f5db6c7403ac"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("96fbe72f-b579-40de-b556-34d1e4bdf0d5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("9ae7c8a7-8cc6-4fc5-9a11-b18ce41370d2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("9c89b1a6-c279-4f62-83f9-c740771bd165"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("9d498f8a-b2c9-4e6b-a709-fb8dc1b0db23"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("a038c942-0003-4d0e-9696-a88e6eeac8b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("a0dfb4b6-40e8-4306-a1f6-e995b3b56110"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("a531165f-c1e9-49b5-a712-2970ac3cf378"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b0a86927-1304-4c73-8751-3a5b8c6d6129"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b11b3997-1161-44d7-bd3b-301f32a98abf"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b3edc1e9-569f-4385-a54a-f3b0736e8231"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b574451e-73e3-44f4-a6e7-3c003cb7db43"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b5a6d1a2-e73e-4c9c-8c1f-1a6d9d7d3b01"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b858cf62-4d37-4717-9c89-8a58f3b86f7a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("bf3e3938-01ab-4a43-a1b2-d72b4792f370"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c3ef5ea7-7b93-4aa6-b50e-3a1f9cd44f8d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c5e0d226-b0f1-4e4a-8f92-c3883e31c250"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c916bc41-5ee3-4a6d-b032-0b30f517ebc8"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c94a39e2-346b-4602-8690-1e82a40bd264"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("ca67e31d-3c64-41c9-afb1-d44afae5b118"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("cfccf7ab-93cf-4a37-9dc6-0135cfb9649a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d0dc171f-dcbb-4645-a187-2be2a03e2049"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d0f190be-5294-4431-88a0-d83c7b40de61"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d2407c4f-5c9e-4d64-9564-b1bc55e1e7cd"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d2b79b67-3cb2-4a13-a17e-bc4df758a6aa"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d35eccd6-9dd7-4c79-a6e1-16f2c0909051"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d4ec5fcf-e69f-4c92-9bf3-a9bfb73d096a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d5aa80c9-71d5-4c1c-9ccf-77973d5a6674"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e0950bb6-2e1b-41c9-bc21-476124356f84"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e0e453bb-4f96-486c-9d3a-5f7a753377b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e3d002cb-d9d5-4078-8a68-3769b1ab8616"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e4631056-fc7e-4667-87c7-3e457a3765c7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e5312d0b-ccae-472c-b70a-5f7a1c6f4537"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e7d9e45e-d4fd-44b8-9d99-09bfb61e8d13"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e9949938-b58f-4f64-bc95-30ec2f168de0"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("ec4a8f6e-8f1c-4ac7-8b6b-f6b07e72a5aa"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("ed3c9382-79f2-4adf-80dc-9240e09ec2f0"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f2b68e1b-c4cc-42be-bda4-7e3eb7a32b4f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f36044b6-2a14-4d90-8df0-54a14f7aeafd"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f4be5d7a-b944-4866-b49c-38ef9c858348"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f5dc473e-0c93-4e5a-a4b2-7cdd15b1a70c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("fa3aeb41-297e-4875-99e5-d5c46b6ad5a5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600), new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(600) });

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("8e445865-a24d-4543-a6c6-9443d048cdb9"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "1a3540a9-2a8e-48df-9c21-89125b026f9d", new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(700), "AQAAAAIAAYagAAAAEMAneZVDLOhGaZr8h2rErfa3CmpksqhJ7JcNvBH01qBI4oQCN0BGPyvn8JaJv1I7RQ==", "7d957446-3a83-4b17-a841-7ff43fdecb9c", new DateTime(2025, 7, 15, 18, 30, 41, 167, DateTimeKind.Utc).AddTicks(700) });

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cde8455b-89ab-4e9b-bfd0-8dfca25939aa"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "4b1b4ab3-40aa-4d72-9ed8-7f2686633ec4", new DateTime(2025, 7, 15, 18, 30, 41, 207, DateTimeKind.Utc).AddTicks(4370), "AQAAAAIAAYagAAAAEC4yVVG9oy5jGVV9XXI5963UyUaYVcKWElIFl2h77umZSY9tALBgmEQAq6eZS3FNvg==", "6ca98a19-a2f0-4a68-948d-3b9c8d18127b", new DateTime(2025, 7, 15, 18, 30, 41, 207, DateTimeKind.Utc).AddTicks(4370) });

            migrationBuilder.CreateIndex(
                name: "IX_FileCourtFiles_CourtId",
                schema: "File",
                table: "FileCourtFiles",
                column: "CourtId");

            migrationBuilder.CreateIndex(
                name: "IX_FileCourtFiles_FileId",
                schema: "File",
                table: "FileCourtFiles",
                column: "FileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FileCourtFiles",
                schema: "File");

            migrationBuilder.DropTable(
                name: "CourtFiles",
                schema: "File");

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("7eec7605-6bf0-4759-abd4-5c03abadd9d7"),
                column: "ConcurrencyStamp",
                value: "529dab71-d619-4b24-a8d5-a69f9ac6ef61");

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("fa1c88f0-e61c-4ccf-8df9-6f4dd4c5d1cc"),
                column: "ConcurrencyStamp",
                value: "b45a9506-9dd4-4d1b-b9ba-a3ebae4bfd9c");

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("01adef3e-c240-47a8-b5fd-1c0b713e0d9a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0211d5d4-95ee-4968-a9f1-3a87cb6a3fc1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0c0e64b4-b86b-4e03-bf8b-cb53d2ff87b7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0cd0f520-7281-44e7-8a09-d2b25fdc84d7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0e3a8147-cf29-4491-879f-37b32b387fd7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0e76119e-4d77-4d6b-b1b4-0c52b497e144"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("0f127e06-8cc1-4cb5-8c48-5206f893eff3"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("19d67a6f-f6e0-4956-a91a-509020452295"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("1b354ee3-bd63-4907-9375-cfd6d87150cb"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("1e14b0cb-7722-4e0b-a410-83a3d9a2326c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("215f3461-b6e2-4520-9c14-00926c20f63d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("2434acff-580d-4cf3-b5c0-2bb3e48e16fc"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("2b1c93e3-8cc2-44d2-ae7a-b08dd40ebc58"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("2f7b9a84-3bb0-40c3-9e1c-7aaf84dd850e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("31f2549d-0461-4c1c-b3d9-633ae0134b5d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3769f918-b9d8-4950-b35f-f1b9fa3cdd24"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3a60dcf4-7c70-404e-a5c7-c23874db30a6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3e42227e-b2a7-4d5a-a248-0464c6d1fcb6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("3e4f5a62-8e49-4e42-8f3d-5df60b7c5e8e"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("416f1ed7-9c13-4dc1-85aa-bc345fc55990"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("42a3aa4e-b1e3-4e06-a508-2ffbd008d64d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4783e529-5804-4d14-a75e-88de9a1e18c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("490ac430-8e8c-44ad-aedb-c2b70b8f4f3f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4b6a3ae9-cd98-4f02-8773-48db378fcbe9"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4b74e94a-3bf8-43a7-be2c-c8bf2b3f5369"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4c7e23a0-76b1-47c3-a123-9b7903fc1d79"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("4f52c7c7-6c66-4687-94f3-6c1a16e880d6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("63531e07-0b9f-49ae-bba9-d7012fe8be14"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("64dc4df3-6bd5-442e-9a46-631256f2d84d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("65d37788-4f92-41f9-b754-44dc2ec3393f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("66d02915-8828-46ae-9a4e-fbd5ae76a9ae"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("69db5c31-14c1-4f85-bc72-5291e244938f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("6a5a92a0-0a6f-4c42-96f1-65bb1e2faace"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("6b5cf099-f648-43ff-9d6c-3364b3bbd48a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("73929829-3e65-46d4-b7d2-7b1df28eb4c0"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("73c0e236-fd6c-4a0c-b62e-5a6c9f3d79b9"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("76e0d1b5-4fb1-4dc2-84c3-b3139b35c4ad"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("78bbcb80-2999-4b9c-9356-f80a11851a9c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("7a59d36e-d28d-4f7d-b2e2-b705f54ec498"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("81f1f4bc-4b7a-43a5-950a-23b70c7fc42b"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("857a4461-748e-4994-b7b1-dc23289194de"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("89e52c34-3f43-4d89-9706-b8ab1f0fc55f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8a089e7a-4c23-46d8-aeb1-1c01e25a7c3c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8a1c2556-426b-4e92-9b7e-91bfb992e7ee"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8a4d1983-3e12-407e-8736-c51a6e23960d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8c09a6c7-b9b0-4748-b3b0-1a9a2f9e3771"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8c3520f4-efdc-426a-82f7-3bd155e3dbd6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8fa2f754-91b4-44d5-8bfa-c14e3b1c21cd"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("8fa6f60e-7343-4afa-a388-f5db6c7403ac"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("96fbe72f-b579-40de-b556-34d1e4bdf0d5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("9ae7c8a7-8cc6-4fc5-9a11-b18ce41370d2"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("9c89b1a6-c279-4f62-83f9-c740771bd165"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("9d498f8a-b2c9-4e6b-a709-fb8dc1b0db23"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("a038c942-0003-4d0e-9696-a88e6eeac8b5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("a0dfb4b6-40e8-4306-a1f6-e995b3b56110"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("a531165f-c1e9-49b5-a712-2970ac3cf378"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b0a86927-1304-4c73-8751-3a5b8c6d6129"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b11b3997-1161-44d7-bd3b-301f32a98abf"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b3edc1e9-569f-4385-a54a-f3b0736e8231"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b574451e-73e3-44f4-a6e7-3c003cb7db43"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b5a6d1a2-e73e-4c9c-8c1f-1a6d9d7d3b01"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("b858cf62-4d37-4717-9c89-8a58f3b86f7a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("bf3e3938-01ab-4a43-a1b2-d72b4792f370"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c3ef5ea7-7b93-4aa6-b50e-3a1f9cd44f8d"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c5e0d226-b0f1-4e4a-8f92-c3883e31c250"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c916bc41-5ee3-4a6d-b032-0b30f517ebc8"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("c94a39e2-346b-4602-8690-1e82a40bd264"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("ca67e31d-3c64-41c9-afb1-d44afae5b118"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("cfccf7ab-93cf-4a37-9dc6-0135cfb9649a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d0dc171f-dcbb-4645-a187-2be2a03e2049"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d0f190be-5294-4431-88a0-d83c7b40de61"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d2407c4f-5c9e-4d64-9564-b1bc55e1e7cd"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d2b79b67-3cb2-4a13-a17e-bc4df758a6aa"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d35eccd6-9dd7-4c79-a6e1-16f2c0909051"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d4ec5fcf-e69f-4c92-9bf3-a9bfb73d096a"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("d5aa80c9-71d5-4c1c-9ccf-77973d5a6674"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e0950bb6-2e1b-41c9-bc21-476124356f84"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e0e453bb-4f96-486c-9d3a-5f7a753377b1"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e3d002cb-d9d5-4078-8a68-3769b1ab8616"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e4631056-fc7e-4667-87c7-3e457a3765c7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e5312d0b-ccae-472c-b70a-5f7a1c6f4537"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e7d9e45e-d4fd-44b8-9d99-09bfb61e8d13"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("e9949938-b58f-4f64-bc95-30ec2f168de0"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("ec4a8f6e-8f1c-4ac7-8b6b-f6b07e72a5aa"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("ed3c9382-79f2-4adf-80dc-9240e09ec2f0"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f2b68e1b-c4cc-42be-bda4-7e3eb7a32b4f"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f36044b6-2a14-4d90-8df0-54a14f7aeafd"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f4be5d7a-b944-4866-b49c-38ef9c858348"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("f5dc473e-0c93-4e5a-a4b2-7cdd15b1a70c"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "File",
                table: "Tags",
                keyColumn: "Id",
                keyValue: new Guid("fa3aeb41-297e-4875-99e5-d5c46b6ad5a5"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270), new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1270) });

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("8e445865-a24d-4543-a6c6-9443d048cdb9"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "5968d99d-ed36-4618-9849-d88b0633fd57", new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1370), "AQAAAAIAAYagAAAAEJvzuMjOW1iOCQulwB1jrjKVlFQ5RKAW4pgQJ3GRbAYWLjlxs2qm12R83tcLK+NMGQ==", "18724542-7326-4dec-82b5-6a5c0643faec", new DateTime(2025, 7, 12, 20, 52, 24, 989, DateTimeKind.Utc).AddTicks(1370) });

            migrationBuilder.UpdateData(
                schema: "Identity",
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("cde8455b-89ab-4e9b-bfd0-8dfca25939aa"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "e65a33e5-0b18-4a5c-bd10-6c73169e2015", new DateTime(2025, 7, 12, 20, 52, 25, 28, DateTimeKind.Utc).AddTicks(6860), "AQAAAAIAAYagAAAAEKMfNSiuP4Upys64eChQ/UjL8YyycO4Jz1o+VU1jupGpEXUamFTXPKbAUrjCbbEjLA==", "056c1e02-2057-4867-a57e-822b190db43a", new DateTime(2025, 7, 12, 20, 52, 25, 28, DateTimeKind.Utc).AddTicks(6860) });
        }
    }
}
