using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class ChangePKNameOfRecycledMaterialTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_recycling_item_recycling_RecyclingId",
                schema: "booking",
                table: "recycling_item");

            migrationBuilder.DropPrimaryKey(
                name: "PK_recycling_item",
                schema: "booking",
                table: "recycling_item");

            migrationBuilder.RenameTable(
                name: "recycling_item",
                schema: "booking",
                newName: "recycled_material",
                newSchema: "booking");

            migrationBuilder.AddPrimaryKey(
                name: "recycled_material_pkey",
                schema: "booking",
                table: "recycled_material",
                columns: new[] { "RecyclingId", "material" });

            migrationBuilder.AddForeignKey(
                name: "FK_recycled_material_recycling_RecyclingId",
                schema: "booking",
                table: "recycled_material",
                column: "RecyclingId",
                principalSchema: "booking",
                principalTable: "recycling",
                principalColumn: "booking_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_recycled_material_recycling_RecyclingId",
                schema: "booking",
                table: "recycled_material");

            migrationBuilder.DropPrimaryKey(
                name: "recycled_material_pkey",
                schema: "booking",
                table: "recycled_material");

            migrationBuilder.RenameTable(
                name: "recycled_material",
                schema: "booking",
                newName: "recycling_item",
                newSchema: "booking");

            migrationBuilder.AddPrimaryKey(
                name: "PK_recycling_item",
                schema: "booking",
                table: "recycling_item",
                columns: new[] { "RecyclingId", "material" });

            migrationBuilder.AddForeignKey(
                name: "FK_recycling_item_recycling_RecyclingId",
                schema: "booking",
                table: "recycling_item",
                column: "RecyclingId",
                principalSchema: "booking",
                principalTable: "recycling",
                principalColumn: "booking_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
