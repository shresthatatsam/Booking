using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Api.Migrations
{
    /// <inheritdoc />
    public partial class IdasGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courts_Clubs_ClubId",
                table: "Courts");

            migrationBuilder.DropIndex(
                name: "IX_Courts_ClubId",
                table: "Courts");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "Courts",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<Guid>(
                name: "ClubId1",
                table: "Courts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "Clubs",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateIndex(
                name: "IX_Courts_ClubId1",
                table: "Courts",
                column: "ClubId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Courts_Clubs_ClubId1",
                table: "Courts",
                column: "ClubId1",
                principalTable: "Clubs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courts_Clubs_ClubId1",
                table: "Courts");

            migrationBuilder.DropIndex(
                name: "IX_Courts_ClubId1",
                table: "Courts");

            migrationBuilder.DropColumn(
                name: "ClubId1",
                table: "Courts");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Courts",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Clubs",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateIndex(
                name: "IX_Courts_ClubId",
                table: "Courts",
                column: "ClubId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courts_Clubs_ClubId",
                table: "Courts",
                column: "ClubId",
                principalTable: "Clubs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
