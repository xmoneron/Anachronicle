using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anachronicle.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTodoOrderIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderIndex",
                table: "TodoItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderIndex",
                table: "TodoItems",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
