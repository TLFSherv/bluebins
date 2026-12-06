using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddAndRenameTableColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_profile_location_default_location_id",
                schema: "booking",
                table: "user_profile");

            migrationBuilder.DropForeignKey(
                name: "FK_user_profile_schedule_default_schedule_id",
                schema: "booking",
                table: "user_profile");

            // migrationBuilder.DropPrimaryKey(
            //     name: "recycling_item_pkey",
            //     schema: "booking",
            //     table: "recycling");

            migrationBuilder.RenameIndex(
                name: "recycling_item_pkey",
                schema: "booking",
                table: "recycling",
                newName: "recycling_pkey");

            migrationBuilder.DropColumn(
                name: "day_of_month",
                schema: "booking",
                table: "schedule");

            migrationBuilder.DropColumn(
                name: "day_of_week",
                schema: "booking",
                table: "schedule");

            migrationBuilder.DropColumn(
                name: "contamination_percent",
                schema: "booking",
                table: "recycling_item");

            migrationBuilder.DropColumn(
                name: "volume_litres",
                schema: "booking",
                table: "recycling_item");

            migrationBuilder.DropColumn(
                name: "weight_kg",
                schema: "booking",
                table: "recycling_item");

            migrationBuilder.DropColumn(
                name: "details",
                schema: "booking",
                table: "location");

            migrationBuilder.RenameColumn(
                name: "default_schedule_id",
                schema: "booking",
                table: "user_profile",
                newName: "schedule_id");

            migrationBuilder.RenameColumn(
                name: "default_location_id",
                schema: "booking",
                table: "user_profile",
                newName: "location_id");

            migrationBuilder.RenameIndex(
                name: "IX_user_profile_default_schedule_id",
                schema: "booking",
                table: "user_profile",
                newName: "IX_user_profile_schedule_id");

            migrationBuilder.RenameIndex(
                name: "IX_user_profile_default_location_id",
                schema: "booking",
                table: "user_profile",
                newName: "IX_user_profile_location_id");

            migrationBuilder.RenameColumn(
                name: "material_type",
                schema: "booking",
                table: "recycling_item",
                newName: "material");

            migrationBuilder.RenameColumn(
                name: "NumberOfBags",
                schema: "booking",
                table: "recycling",
                newName: "quantity");
            migrationBuilder.AddColumn<int>(
                name: "RecyclingId",
                schema: "booking",
                table: "user_profile",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "day",
                schema: "booking",
                table: "schedule",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "volume",
                schema: "booking",
                table: "recycling",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AlterColumn<string>(
                name: "parish",
                schema: "booking",
                table: "location",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<double>(
                name: "distance",
                schema: "booking",
                table: "location",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "date_created",
                schema: "booking",
                table: "booking",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "additional_information",
                schema: "booking",
                table: "booking",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_profile_RecyclingId",
                schema: "booking",
                table: "user_profile",
                column: "RecyclingId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_user_profile_location_location_id",
                schema: "booking",
                table: "user_profile",
                column: "location_id",
                principalSchema: "booking",
                principalTable: "location",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_user_profile_recycling_RecyclingId",
                schema: "booking",
                table: "user_profile",
                column: "RecyclingId",
                principalSchema: "booking",
                principalTable: "recycling",
                principalColumn: "booking_id");

            migrationBuilder.AddForeignKey(
                name: "FK_user_profile_schedule_schedule_id",
                schema: "booking",
                table: "user_profile",
                column: "schedule_id",
                principalSchema: "booking",
                principalTable: "schedule",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_user_profile_location_location_id",
                schema: "booking",
                table: "user_profile");

            migrationBuilder.DropForeignKey(
                name: "FK_user_profile_recycling_RecyclingId",
                schema: "booking",
                table: "user_profile");

            migrationBuilder.DropForeignKey(
                name: "FK_user_profile_schedule_schedule_id",
                schema: "booking",
                table: "user_profile");

            migrationBuilder.DropIndex(
                name: "IX_user_profile_RecyclingId",
                schema: "booking",
                table: "user_profile");

            // migrationBuilder.DropPrimaryKey(
            //     name: "recycling_pkey",
            //     schema: "booking",
            //     table: "recycling");

            migrationBuilder.RenameIndex(
               name: "recycling_pkey",
               schema: "booking",
               table: "recycling",
               newName: "recycling_item_pkey");

            migrationBuilder.DropColumn(
                name: "RecyclingId",
                schema: "booking",
                table: "user_profile");

            migrationBuilder.DropColumn(
                name: "day",
                schema: "booking",
                table: "schedule");

            migrationBuilder.DropColumn(
                name: "volume",
                schema: "booking",
                table: "recycling");

            migrationBuilder.DropColumn(
                name: "distance",
                schema: "booking",
                table: "location");

            migrationBuilder.DropColumn(
                name: "additional_information",
                schema: "booking",
                table: "booking");

            migrationBuilder.RenameColumn(
                name: "schedule_id",
                schema: "booking",
                table: "user_profile",
                newName: "default_schedule_id");

            migrationBuilder.RenameColumn(
                name: "location_id",
                schema: "booking",
                table: "user_profile",
                newName: "default_location_id");

            migrationBuilder.RenameIndex(
                name: "IX_user_profile_schedule_id",
                schema: "booking",
                table: "user_profile",
                newName: "IX_user_profile_default_schedule_id");

            migrationBuilder.RenameIndex(
                name: "IX_user_profile_location_id",
                schema: "booking",
                table: "user_profile",
                newName: "IX_user_profile_default_location_id");

            migrationBuilder.RenameColumn(
                name: "material",
                schema: "booking",
                table: "recycling_item",
                newName: "material_type");

            migrationBuilder.RenameColumn(
                name: "quantity",
                schema: "booking",
                table: "recycling",
                newName: "NumberOfBags");

            migrationBuilder.AddColumn<int>(
                name: "day_of_month",
                schema: "booking",
                table: "schedule",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "day_of_week",
                schema: "booking",
                table: "schedule",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "contamination_percent",
                schema: "booking",
                table: "recycling_item",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "volume_litres",
                schema: "booking",
                table: "recycling_item",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "weight_kg",
                schema: "booking",
                table: "recycling_item",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "parish",
                schema: "booking",
                table: "location",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "details",
                schema: "booking",
                table: "location",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "date_created",
                schema: "booking",
                table: "booking",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            // migrationBuilder.AddPrimaryKey(
            //     name: "recycling_item_pkey",
            //     schema: "booking",
            //     table: "recycling",
            //     column: "booking_id");

            migrationBuilder.AddForeignKey(
                name: "FK_user_profile_location_default_location_id",
                schema: "booking",
                table: "user_profile",
                column: "default_location_id",
                principalSchema: "booking",
                principalTable: "location",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_user_profile_schedule_default_schedule_id",
                schema: "booking",
                table: "user_profile",
                column: "default_schedule_id",
                principalSchema: "booking",
                principalTable: "schedule",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
