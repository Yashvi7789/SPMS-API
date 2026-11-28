using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPMSAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SPM_Priority",
                columns: table => new
                {
                    PriorityID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PriorityName = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    PriorityCssClass = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_Priority", x => x.PriorityID);
                }
            );

            migrationBuilder.CreateTable(
                name: "SPM_Role",
                columns: table => new
                {
                    RoleID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(250)",
                        maxLength: 250,
                        nullable: true
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_Role", x => x.RoleID);
                }
            );

            migrationBuilder.CreateTable(
                name: "SPM_Status",
                columns: table => new
                {
                    StatusID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    StatusCssClass = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_Status", x => x.StatusID);
                }
            );

            migrationBuilder.CreateTable(
                name: "SPM_User",
                columns: table => new
                {
                    UserID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(
                        type: "nvarchar(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    UserCode = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true
                    ),
                    Email = table.Column<string>(
                        type: "nvarchar(150)",
                        maxLength: 150,
                        nullable: false
                    ),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(
                        type: "nvarchar(15)",
                        maxLength: 15,
                        nullable: false
                    ),
                    ProfilePicturePath = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_User", x => x.UserID);
                }
            );

            migrationBuilder.CreateTable(
                name: "SPM_Project",
                columns: table => new
                {
                    ProjectID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectTitle = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false
                    ),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    FacultyID = table.Column<int>(type: "int", nullable: false),
                    AssignedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProjectStatus = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalTasks = table.Column<int>(type: "int", nullable: false),
                    CompletedTasks = table.Column<int>(type: "int", nullable: false),
                    ProgressPercentage = table.Column<decimal>(
                        type: "decimal(5,2)",
                        precision: 5,
                        scale: 2,
                        nullable: false
                    ),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_Project", x => x.ProjectID);
                    table.ForeignKey(
                        name: "FK_SPM_Project_SPM_Status_ProjectStatus",
                        column: x => x.ProjectStatus,
                        principalTable: "SPM_Status",
                        principalColumn: "StatusID",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SPM_Project_SPM_User_FacultyID",
                        column: x => x.FacultyID,
                        principalTable: "SPM_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SPM_Project_SPM_User_StudentID",
                        column: x => x.StudentID,
                        principalTable: "SPM_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SPM_UserRole",
                columns: table => new
                {
                    UserRoleID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_UserRole", x => x.UserRoleID);
                    table.ForeignKey(
                        name: "FK_SPM_UserRole_SPM_Role_RoleID",
                        column: x => x.RoleID,
                        principalTable: "SPM_Role",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SPM_UserRole_SPM_User_UserID",
                        column: x => x.UserID,
                        principalTable: "SPM_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SPM_ProjectAllocation",
                columns: table => new
                {
                    AllocationID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectID = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    FacultyID = table.Column<int>(type: "int", nullable: false),
                    AllocatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_ProjectAllocation", x => x.AllocationID);
                    table.ForeignKey(
                        name: "FK_SPM_ProjectAllocation_SPM_Project_ProjectID",
                        column: x => x.ProjectID,
                        principalTable: "SPM_Project",
                        principalColumn: "ProjectID",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SPM_ProjectAllocation_SPM_User_FacultyID",
                        column: x => x.FacultyID,
                        principalTable: "SPM_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SPM_ProjectAllocation_SPM_User_StudentID",
                        column: x => x.StudentID,
                        principalTable: "SPM_User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "SPM_Task",
                columns: table => new
                {
                    TaskID = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AllocationID = table.Column<int>(type: "int", nullable: false),
                    TaskTitle = table.Column<string>(
                        type: "nvarchar(200)",
                        maxLength: 200,
                        nullable: false
                    ),
                    TaskDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaskStatus = table.Column<int>(type: "int", nullable: false),
                    PriorityID = table.Column<int>(type: "int", nullable: false),
                    AssignedScore = table.Column<decimal>(
                        type: "decimal(5,2)",
                        precision: 5,
                        scale: 2,
                        nullable: false
                    ),
                    EarnedScore = table.Column<decimal>(
                        type: "decimal(5,2)",
                        precision: 5,
                        scale: 2,
                        nullable: true
                    ),
                    ProgressPercentage = table.Column<decimal>(
                        type: "decimal(5,2)",
                        precision: 5,
                        scale: 2,
                        nullable: false
                    ),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FacultyRemarks = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    StudentRemarks = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true
                    ),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SPM_Task", x => x.TaskID);
                    table.ForeignKey(
                        name: "FK_SPM_Task_SPM_Priority_PriorityID",
                        column: x => x.PriorityID,
                        principalTable: "SPM_Priority",
                        principalColumn: "PriorityID",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SPM_Task_SPM_ProjectAllocation_AllocationID",
                        column: x => x.AllocationID,
                        principalTable: "SPM_ProjectAllocation",
                        principalColumn: "AllocationID",
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_SPM_Task_SPM_Status_TaskStatus",
                        column: x => x.TaskStatus,
                        principalTable: "SPM_Status",
                        principalColumn: "StatusID",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Priority_PriorityName",
                table: "SPM_Priority",
                column: "PriorityName",
                unique: true,
                filter: "[IsDeleted] = 0"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Project_FacultyID",
                table: "SPM_Project",
                column: "FacultyID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Project_ProjectStatus",
                table: "SPM_Project",
                column: "ProjectStatus"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Project_StudentID",
                table: "SPM_Project",
                column: "StudentID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_ProjectAllocation_FacultyID",
                table: "SPM_ProjectAllocation",
                column: "FacultyID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_ProjectAllocation_ProjectID",
                table: "SPM_ProjectAllocation",
                column: "ProjectID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_ProjectAllocation_StudentID",
                table: "SPM_ProjectAllocation",
                column: "StudentID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Role_RoleName",
                table: "SPM_Role",
                column: "RoleName",
                unique: true,
                filter: "[IsDeleted] = 0"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Status_StatusName",
                table: "SPM_Status",
                column: "StatusName",
                unique: true,
                filter: "[IsDeleted] = 0"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Task_AllocationID",
                table: "SPM_Task",
                column: "AllocationID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Task_PriorityID",
                table: "SPM_Task",
                column: "PriorityID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_Task_TaskStatus",
                table: "SPM_Task",
                column: "TaskStatus"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_User_Email",
                table: "SPM_User",
                column: "Email",
                unique: true,
                filter: "[IsDeleted] = 0"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_UserRole_RoleID",
                table: "SPM_UserRole",
                column: "RoleID"
            );

            migrationBuilder.CreateIndex(
                name: "IX_SPM_UserRole_UserID_RoleID",
                table: "SPM_UserRole",
                columns: new[] { "UserID", "RoleID" },
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "SPM_Task");

            migrationBuilder.DropTable(name: "SPM_UserRole");

            migrationBuilder.DropTable(name: "SPM_Priority");

            migrationBuilder.DropTable(name: "SPM_ProjectAllocation");

            migrationBuilder.DropTable(name: "SPM_Role");

            migrationBuilder.DropTable(name: "SPM_Project");

            migrationBuilder.DropTable(name: "SPM_Status");

            migrationBuilder.DropTable(name: "SPM_User");
        }
    }
}
