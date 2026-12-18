using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaCore.AI.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnumsAsNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_context_folders_parent_id_name",
                table: "context_folders");

            migrationBuilder.DropIndex(
                name: "ix_context_files_folder_id_name",
                table: "context_files");

            // Rewrite stored names as numbers, then cast; the provider cannot cast text to integer on its own
            migrationBuilder.Sql(@"
                UPDATE context_folders SET status = CASE status WHEN 'Pending' THEN '1' WHEN 'Active' THEN '2' WHEN 'Deleted' THEN '3' ELSE status END;
                UPDATE context_files SET status = CASE status WHEN 'Pending' THEN '1' WHEN 'Active' THEN '2' WHEN 'Deleted' THEN '3' ELSE status END;
                UPDATE context_file_versions SET status = CASE status WHEN 'Pending' THEN '1' WHEN 'Committed' THEN '2' WHEN 'Failed' THEN '3' ELSE status END;
                UPDATE function_model_overrides SET
                    credential_source = CASE credential_source WHEN 'Platform' THEN '1' WHEN 'Tenant' THEN '2' ELSE credential_source END,
                    tier = CASE tier WHEN 'Economy' THEN '1' WHEN 'Standard' THEN '2' WHEN 'Advanced' THEN '3' WHEN 'Premium' THEN '4' ELSE tier END;
                UPDATE tenant_model_settings SET
                    default_credential_source = CASE default_credential_source WHEN 'Platform' THEN '1' WHEN 'Tenant' THEN '2' ELSE default_credential_source END,
                    default_tier = CASE default_tier WHEN 'Economy' THEN '1' WHEN 'Standard' THEN '2' WHEN 'Advanced' THEN '3' WHEN 'Premium' THEN '4' ELSE default_tier END;
                UPDATE context_configurations c SET selectors = COALESCE((
                    SELECT jsonb_agg(jsonb_set(e, '{Kind}', to_jsonb(CASE e->>'Kind' WHEN 'Folder' THEN 1 WHEN 'File' THEN 2 WHEN 'Category' THEN 3 WHEN 'Tag' THEN 4 ELSE 0 END)) ORDER BY o)
                    FROM jsonb_array_elements(c.selectors) WITH ORDINALITY AS t(e, o)), '[]'::jsonb)
                WHERE jsonb_typeof(c.selectors) = 'array';
                ALTER TABLE context_folders ALTER COLUMN status TYPE integer USING status::integer;
                ALTER TABLE context_files ALTER COLUMN status TYPE integer USING status::integer;
                ALTER TABLE context_file_versions ALTER COLUMN status TYPE integer USING status::integer;
                ALTER TABLE function_model_overrides
                    ALTER COLUMN credential_source TYPE integer USING credential_source::integer,
                    ALTER COLUMN tier TYPE integer USING tier::integer;
                ALTER TABLE tenant_model_settings
                    ALTER COLUMN default_credential_source TYPE integer USING default_credential_source::integer,
                    ALTER COLUMN default_tier TYPE integer USING default_tier::integer;
            ");

            migrationBuilder.CreateIndex(
                name: "ix_context_folders_parent_id_name",
                table: "context_folders",
                columns: new[] { "parent_id", "name" },
                unique: true,
                filter: "status <> 3")
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_context_files_folder_id_name",
                table: "context_files",
                columns: new[] { "folder_id", "name" },
                unique: true,
                filter: "status <> 3")
                .Annotation("Npgsql:NullsDistinct", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_context_folders_parent_id_name",
                table: "context_folders");

            migrationBuilder.DropIndex(
                name: "ix_context_files_folder_id_name",
                table: "context_files");

            migrationBuilder.AlterColumn<string>(
                name: "default_tier",
                table: "tenant_model_settings",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "default_credential_source",
                table: "tenant_model_settings",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "tier",
                table: "function_model_overrides",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "credential_source",
                table: "function_model_overrides",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "context_folders",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "context_files",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "context_file_versions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "ix_context_folders_parent_id_name",
                table: "context_folders",
                columns: new[] { "parent_id", "name" },
                unique: true,
                filter: "status <> 'Deleted'")
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_context_files_folder_id_name",
                table: "context_files",
                columns: new[] { "folder_id", "name" },
                unique: true,
                filter: "status <> 'Deleted'")
                .Annotation("Npgsql:NullsDistinct", false);
        }
    }
}
