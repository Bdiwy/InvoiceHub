using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261211092028_SharedOwnerRolesAndSystemUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_RolePermissions_Tenant_RoleId_PermissionId",
            table: "RolePermissions");

        migrationBuilder.DropColumn(
            name: "TenantId",
            table: "RolePermissions");

        migrationBuilder.AddColumn<bool>(
            name: "IsSystemUser",
            table: "Users",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsShared",
            table: "Roles",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsSystemUser",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "IsShared",
            table: "Roles");

        migrationBuilder.AddColumn<Guid>(
            name: "TenantId",
            table: "RolePermissions",
            type: "char(36)",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
            collation: "ascii_general_ci");

        migrationBuilder.CreateIndex(
            name: "IX_RolePermissions_Tenant_RoleId_PermissionId",
            table: "RolePermissions",
            columns: new[] { "TenantId", "RoleId", "PermissionId" });
    }
}
