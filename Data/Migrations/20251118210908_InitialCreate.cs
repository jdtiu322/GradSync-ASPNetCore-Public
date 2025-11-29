using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApplicationStatusType",
                columns: table => new
                {
                    ApplicationStatusTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationStatusType", x => x.ApplicationStatusTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Avatar",
                columns: table => new
                {
                    AvatarId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UploadedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avatar", x => x.AvatarId);
                });

            migrationBuilder.CreateTable(
                name: "College",
                columns: table => new
                {
                    CollegeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_College", x => x.CollegeId);
                });

            migrationBuilder.CreateTable(
                name: "CompanyLogo",
                columns: table => new
                {
                    CompanyLogoId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UploadedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyLogo", x => x.CompanyLogoId);
                });

            migrationBuilder.CreateTable(
                name: "EmploymentType",
                columns: table => new
                {
                    EmploymentTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploymentType", x => x.EmploymentTypeId);
                });

            migrationBuilder.CreateTable(
                name: "MemorandumOfAgreement",
                columns: table => new
                {
                    MemorandumOfAgreementId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UploadedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    ValidityStart = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    ValidityEnd = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemorandumOfAgreement", x => x.MemorandumOfAgreementId);
                });

            migrationBuilder.CreateTable(
                name: "MessageThread",
                columns: table => new
                {
                    MessageThreadId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageThread", x => x.MessageThreadId);
                });

            migrationBuilder.CreateTable(
                name: "Resume",
                columns: table => new
                {
                    ResumeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FileContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ExtractedText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resume", x => x.ResumeId);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "SetupType",
                columns: table => new
                {
                    SetupTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetupType", x => x.SetupTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Skill",
                columns: table => new
                {
                    SkillId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skill", x => x.SkillId);
                });

            migrationBuilder.CreateTable(
                name: "StatusType",
                columns: table => new
                {
                    StatusTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusType", x => x.StatusTypeId);
                });

            migrationBuilder.CreateTable(
                name: "YearLevel",
                columns: table => new
                {
                    YearLevelId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YearLevel", x => x.YearLevelId);
                });

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    DepartmentId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CollegeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.DepartmentId);
                    table.ForeignKey(
                        name: "FK_Department_College",
                        column: x => x.CollegeId,
                        principalTable: "College",
                        principalColumn: "CollegeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Company",
                columns: table => new
                {
                    CompanyId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CompanyLogoId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MemorandumOfAgreementId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Company", x => x.CompanyId);
                    table.ForeignKey(
                        name: "FK_Company_CompanyLogo",
                        column: x => x.CompanyLogoId,
                        principalTable: "CompanyLogo",
                        principalColumn: "CompanyLogoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Company_MOA",
                        column: x => x.MemorandumOfAgreementId,
                        principalTable: "MemorandumOfAgreement",
                        principalColumn: "MemorandumOfAgreementId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Suffix = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AvatarId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    JoinDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    LastLoginDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    FromSignUp = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TokenExpiry = table.Column<DateTime>(type: "datetime", nullable: true),
                    Preferences = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_User_Avatar",
                        column: x => x.AvatarId,
                        principalTable: "Avatar",
                        principalColumn: "AvatarId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_User_Role",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "Program",
                columns: table => new
                {
                    ProgramId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DepartmentId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Program", x => x.ProgramId);
                    table.ForeignKey(
                        name: "FK_Program_Department",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "DepartmentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsSuper = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Admin_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Message",
                columns: table => new
                {
                    MessageId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MessageThreadId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Message", x => x.MessageId);
                    table.ForeignKey(
                        name: "FK_Message_MessageThread",
                        column: x => x.MessageThreadId,
                        principalTable: "MessageThread",
                        principalColumn: "MessageThreadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Message_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MessageParticipant",
                columns: table => new
                {
                    MessageParticipantId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MessageThreadId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageParticipant", x => x.MessageParticipantId);
                    table.ForeignKey(
                        name: "FK_MessageParticipant_MessageThread",
                        column: x => x.MessageThreadId,
                        principalTable: "MessageThread",
                        principalColumn: "MessageThreadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MessageParticipant_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Recruiter",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CompanyId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recruiter", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Recruiter_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Recruiter_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EducationalDetail",
                columns: table => new
                {
                    EducationalDetailId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IdNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProgramId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DepartmentId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CollegeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    YearLevelId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsGraduate = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationalDetail", x => x.EducationalDetailId);
                    table.ForeignKey(
                        name: "FK_EducationalDetail_College",
                        column: x => x.CollegeId,
                        principalTable: "College",
                        principalColumn: "CollegeId");
                    table.ForeignKey(
                        name: "FK_EducationalDetail_Department",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "DepartmentId");
                    table.ForeignKey(
                        name: "FK_EducationalDetail_Program",
                        column: x => x.ProgramId,
                        principalTable: "Program",
                        principalColumn: "ProgramId");
                    table.ForeignKey(
                        name: "FK_EducationalDetail_YearLevel",
                        column: x => x.YearLevelId,
                        principalTable: "YearLevel",
                        principalColumn: "YearLevelId");
                });

            migrationBuilder.CreateTable(
                name: "Job",
                columns: table => new
                {
                    JobId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    YearLevelId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SetupTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EmploymentTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    StatusTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    AvailableSlots = table.Column<int>(type: "int", nullable: false),
                    SalaryLower = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SalaryUpper = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Schedule = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PostedById = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CompanyId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false),
                    EmbeddingJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SkillWeights = table.Column<decimal>(type: "decimal(2,1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Job", x => x.JobId);
                    table.ForeignKey(
                        name: "FK_Job_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Job_EmploymentType",
                        column: x => x.EmploymentTypeId,
                        principalTable: "EmploymentType",
                        principalColumn: "EmploymentTypeId");
                    table.ForeignKey(
                        name: "FK_Job_Recruiter",
                        column: x => x.PostedById,
                        principalTable: "Recruiter",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_Job_SetupType",
                        column: x => x.SetupTypeId,
                        principalTable: "SetupType",
                        principalColumn: "SetupTypeId");
                    table.ForeignKey(
                        name: "FK_Job_StatusType",
                        column: x => x.StatusTypeId,
                        principalTable: "StatusType",
                        principalColumn: "StatusTypeId");
                    table.ForeignKey(
                        name: "FK_Job_YearLevel",
                        column: x => x.YearLevelId,
                        principalTable: "YearLevel",
                        principalColumn: "YearLevelId");
                });

            migrationBuilder.CreateTable(
                name: "Applicant",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ResumeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    EducationalDetailId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    JobPreferences = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EmbeddingJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicant", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Applicant_EducationalDetail",
                        column: x => x.EducationalDetailId,
                        principalTable: "EducationalDetail",
                        principalColumn: "EducationalDetailId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Applicant_Resume",
                        column: x => x.ResumeId,
                        principalTable: "Resume",
                        principalColumn: "ResumeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Applicant_User",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobProgram",
                columns: table => new
                {
                    JobProgramId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    JobId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProgramId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobProgram", x => x.JobProgramId);
                    table.ForeignKey(
                        name: "FK_JobProgram_Job",
                        column: x => x.JobId,
                        principalTable: "Job",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobProgram_Program",
                        column: x => x.ProgramId,
                        principalTable: "Program",
                        principalColumn: "ProgramId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobSkill",
                columns: table => new
                {
                    JobSkillId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    JobId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SkillId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobSkill", x => x.JobSkillId);
                    table.ForeignKey(
                        name: "FK_JobSkill_Job",
                        column: x => x.JobId,
                        principalTable: "Job",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobSkill_Skill",
                        column: x => x.SkillId,
                        principalTable: "Skill",
                        principalColumn: "SkillId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantSkill",
                columns: table => new
                {
                    ApplicantSkillId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SkillId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantSkill", x => x.ApplicantSkillId);
                    table.ForeignKey(
                        name: "FK_ApplicantSkill_Applicant",
                        column: x => x.UserId,
                        principalTable: "Applicant",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApplicantSkill_Skill",
                        column: x => x.SkillId,
                        principalTable: "Skill",
                        principalColumn: "SkillId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Application",
                columns: table => new
                {
                    ApplicationId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ApplicationStatusTypeId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    JobId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application", x => x.ApplicationId);
                    table.ForeignKey(
                        name: "FK_Application_ApplicationStatusType",
                        column: x => x.ApplicationStatusTypeId,
                        principalTable: "ApplicationStatusType",
                        principalColumn: "ApplicationStatusTypeId");
                    table.ForeignKey(
                        name: "FK_Application_Job",
                        column: x => x.JobId,
                        principalTable: "Job",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Application_User",
                        column: x => x.UserId,
                        principalTable: "Applicant",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "JobApplicantMatch",
                columns: table => new
                {
                    JobApplicantMatchId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    JobId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MatchPercentage = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplicantMatch", x => x.JobApplicantMatchId);
                    table.ForeignKey(
                        name: "FK_JobApplicantMatch_Applicant",
                        column: x => x.UserId,
                        principalTable: "Applicant",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_JobApplicantMatch_Job",
                        column: x => x.JobId,
                        principalTable: "Job",
                        principalColumn: "JobId");
                });

            migrationBuilder.CreateTable(
                name: "SavedJob",
                columns: table => new
                {
                    SavedJobId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SaveDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UserId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    JobId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedJob", x => x.SavedJobId);
                    table.ForeignKey(
                        name: "FK_SavedJob_Job",
                        column: x => x.JobId,
                        principalTable: "Job",
                        principalColumn: "JobId");
                    table.ForeignKey(
                        name: "FK_SavedJob_User",
                        column: x => x.UserId,
                        principalTable: "Applicant",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applicant_EducationalDetailId",
                table: "Applicant",
                column: "EducationalDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicant_ResumeId",
                table: "Applicant",
                column: "ResumeId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantSkill_SkillId",
                table: "ApplicantSkill",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantSkill_Type",
                table: "ApplicantSkill",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantSkill_UserId",
                table: "ApplicantSkill",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Application_ApplicationStatusTypeId",
                table: "Application",
                column: "ApplicationStatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Application_IsArchived",
                table: "Application",
                column: "IsArchived");

            migrationBuilder.CreateIndex(
                name: "IX_Application_JobId",
                table: "Application",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Application_UserId",
                table: "Application",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Application_ApplicationStatusTypeId",
                table: "ApplicationStatusType",
                column: "ApplicationStatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_College_IsDeleted",
                table: "College",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_College_Name",
                table: "College",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_College_ShortName",
                table: "College",
                column: "ShortName");

            migrationBuilder.CreateIndex(
                name: "IX_Company_CompanyLogoId",
                table: "Company",
                column: "CompanyLogoId");

            migrationBuilder.CreateIndex(
                name: "IX_Company_IsArchived",
                table: "Company",
                column: "IsArchived");

            migrationBuilder.CreateIndex(
                name: "IX_Company_IsVerified",
                table: "Company",
                column: "IsVerified");

            migrationBuilder.CreateIndex(
                name: "IX_Company_MOAId",
                table: "Company",
                column: "MemorandumOfAgreementId");

            migrationBuilder.CreateIndex(
                name: "IX_Department_CollegeId",
                table: "Department",
                column: "CollegeId");

            migrationBuilder.CreateIndex(
                name: "IX_Department_IsDeleted",
                table: "Department",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Department_Name",
                table: "Department",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Department_ShortName",
                table: "Department",
                column: "ShortName");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalDetail_CollegeId",
                table: "EducationalDetail",
                column: "CollegeId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalDetail_DepartmentId",
                table: "EducationalDetail",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalDetail_IdNumber",
                table: "EducationalDetail",
                column: "IdNumber");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalDetail_IsGraduate",
                table: "EducationalDetail",
                column: "IsGraduate");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalDetail_ProgramId",
                table: "EducationalDetail",
                column: "ProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalDetail_YearLevelId",
                table: "EducationalDetail",
                column: "YearLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_CompanyId",
                table: "Job",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_EmploymentTypeId",
                table: "Job",
                column: "EmploymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_IsArchived",
                table: "Job",
                column: "IsArchived");

            migrationBuilder.CreateIndex(
                name: "IX_Job_Location",
                table: "Job",
                column: "Location");

            migrationBuilder.CreateIndex(
                name: "IX_Job_PostedById",
                table: "Job",
                column: "PostedById");

            migrationBuilder.CreateIndex(
                name: "IX_Job_SalaryLower",
                table: "Job",
                column: "SalaryLower");

            migrationBuilder.CreateIndex(
                name: "IX_Job_SalaryUpper",
                table: "Job",
                column: "SalaryUpper");

            migrationBuilder.CreateIndex(
                name: "IX_Job_Schedule",
                table: "Job",
                column: "Schedule");

            migrationBuilder.CreateIndex(
                name: "IX_Job_SetupTypeId",
                table: "Job",
                column: "SetupTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_StatusTypeId",
                table: "Job",
                column: "StatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Job_Title",
                table: "Job",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_Job_YearLevelId",
                table: "Job",
                column: "YearLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicantMatch_JobId",
                table: "JobApplicantMatch",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicantMatch_MatchPercentage",
                table: "JobApplicantMatch",
                column: "MatchPercentage");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplicantMatch_UserId",
                table: "JobApplicantMatch",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobProgram_JobId",
                table: "JobProgram",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobProgram_ProgramId",
                table: "JobProgram",
                column: "ProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_JobSkill_JobId",
                table: "JobSkill",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobSkill_SkillId",
                table: "JobSkill",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_JobSkill_Type",
                table: "JobSkill",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_MOA_ValidityEnd",
                table: "MemorandumOfAgreement",
                column: "ValidityEnd");

            migrationBuilder.CreateIndex(
                name: "IX_MOA_ValidityStart",
                table: "MemorandumOfAgreement",
                column: "ValidityStart");

            migrationBuilder.CreateIndex(
                name: "IX_Message_MessageThreadId",
                table: "Message",
                column: "MessageThreadId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_SenderId",
                table: "Message",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageParticipant_MessageThreadId",
                table: "MessageParticipant",
                column: "MessageThreadId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageParticipant_UserId",
                table: "MessageParticipant",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Program_CollegeId",
                table: "Program",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Program_IsDeleted",
                table: "Program",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Program_Name",
                table: "Program",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Program_ShortName",
                table: "Program",
                column: "ShortName");

            migrationBuilder.CreateIndex(
                name: "IX_Recruiter_CompanyId",
                table: "Recruiter",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Resume_UploadedDate",
                table: "Resume",
                column: "UploadedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Role_Name",
                table: "Role",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_SavedJob_JobId",
                table: "SavedJob",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_SavedJob_UserId",
                table: "SavedJob",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Skill_Name",
                table: "Skill",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Skill_Type",
                table: "Skill",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_User_AvatarId",
                table: "User",
                column: "AvatarId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_User_FirstName",
                table: "User",
                column: "FirstName");

            migrationBuilder.CreateIndex(
                name: "IX_User_IsDeleted",
                table: "User",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_User_IsVerified",
                table: "User",
                column: "IsVerified");

            migrationBuilder.CreateIndex(
                name: "IX_User_LastName",
                table: "User",
                column: "LastName");

            migrationBuilder.CreateIndex(
                name: "IX_User_RoleId",
                table: "User",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Token",
                table: "User",
                column: "Token");

            migrationBuilder.CreateIndex(
                name: "IX_YearLevel_Name",
                table: "YearLevel",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_YearLevel_Year",
                table: "YearLevel",
                column: "Year");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "ApplicantSkill");

            migrationBuilder.DropTable(
                name: "Application");

            migrationBuilder.DropTable(
                name: "JobApplicantMatch");

            migrationBuilder.DropTable(
                name: "JobProgram");

            migrationBuilder.DropTable(
                name: "JobSkill");

            migrationBuilder.DropTable(
                name: "Message");

            migrationBuilder.DropTable(
                name: "MessageParticipant");

            migrationBuilder.DropTable(
                name: "SavedJob");

            migrationBuilder.DropTable(
                name: "ApplicationStatusType");

            migrationBuilder.DropTable(
                name: "Skill");

            migrationBuilder.DropTable(
                name: "MessageThread");

            migrationBuilder.DropTable(
                name: "Job");

            migrationBuilder.DropTable(
                name: "Applicant");

            migrationBuilder.DropTable(
                name: "EmploymentType");

            migrationBuilder.DropTable(
                name: "Recruiter");

            migrationBuilder.DropTable(
                name: "SetupType");

            migrationBuilder.DropTable(
                name: "StatusType");

            migrationBuilder.DropTable(
                name: "EducationalDetail");

            migrationBuilder.DropTable(
                name: "Resume");

            migrationBuilder.DropTable(
                name: "Company");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Program");

            migrationBuilder.DropTable(
                name: "YearLevel");

            migrationBuilder.DropTable(
                name: "CompanyLogo");

            migrationBuilder.DropTable(
                name: "MemorandumOfAgreement");

            migrationBuilder.DropTable(
                name: "Avatar");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "Department");

            migrationBuilder.DropTable(
                name: "College");
        }
    }
}
