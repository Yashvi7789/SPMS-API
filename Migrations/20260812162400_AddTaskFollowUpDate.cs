using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMSAPI.Migrations
{
    public partial class AddTaskFollowUpDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FollowUpDate",
                table: "SPM_Task",
                type: "datetime2",
                nullable: true
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "FollowUpDate", table: "SPM_Task");
        }
    }
}
