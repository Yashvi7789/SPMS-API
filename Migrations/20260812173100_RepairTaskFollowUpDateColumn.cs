using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMSAPI.Migrations
{
    public partial class RepairTaskFollowUpDateColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[SPM_Task]', N'U') IS NOT NULL
                   AND COL_LENGTH(N'[SPM_Task]', N'FollowUpDate') IS NULL
                BEGIN
                    ALTER TABLE [SPM_Task] ADD [FollowUpDate] datetime2 NULL;
                END
                """
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[SPM_Task]', N'U') IS NOT NULL
                   AND COL_LENGTH(N'[SPM_Task]', N'FollowUpDate') IS NOT NULL
                BEGIN
                    ALTER TABLE [SPM_Task] DROP COLUMN [FollowUpDate];
                END
                """
            );
        }
    }
}
