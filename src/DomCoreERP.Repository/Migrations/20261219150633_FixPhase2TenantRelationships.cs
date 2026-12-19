using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DomCoreERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class FixPhase2TenantRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryMovements_Products_ProductId",
                table: "InventoryMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceItems_Products_ProductId",
                table: "InvoiceItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Customers_CustomerId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Invoices_InvoiceId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_CustomerId",
                table: "Invoices");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Customers_CompanyId_Id",
                table: "Customers",
                columns: new[] { "CompanyId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CompanyId_InvoiceId",
                table: "Payments",
                columns: new[] { "CompanyId", "InvoiceId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMovements_CompanyId_ProductId",
                table: "InventoryMovements",
                columns: new[] { "CompanyId", "ProductId" });

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryMovements_Products_CompanyId_ProductId",
                table: "InventoryMovements",
                columns: new[] { "CompanyId", "ProductId" },
                principalTable: "Products",
                principalColumns: new[] { "CompanyId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Customers_CompanyId_CustomerId",
                table: "Invoices",
                columns: new[] { "CompanyId", "CustomerId" },
                principalTable: "Customers",
                principalColumns: new[] { "CompanyId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Invoices_CompanyId_InvoiceId",
                table: "Payments",
                columns: new[] { "CompanyId", "InvoiceId" },
                principalTable: "Invoices",
                principalColumns: new[] { "CompanyId", "Id" },
                onDelete: ReferentialAction.Restrict);
            
            migrationBuilder.Sql(@"
    UPDATE ""InvoiceItems"" ii
    SET ""CompanyId"" = i.""CompanyId""
    FROM ""Invoices"" i
    WHERE ii.""InvoiceId"" = i.""Id""
      AND ii.""CompanyId"" = '00000000-0000-0000-0000-000000000000';");

            migrationBuilder.Sql(@"
    DO $$
    DECLARE
        orphans INT;
        mismatched INT;
        zero_rows INT;
    BEGIN
        SELECT COUNT(*) INTO orphans
        FROM ""InvoiceItems"" ii
        LEFT JOIN ""Invoices"" i ON i.""Id"" = ii.""InvoiceId""
        WHERE i.""Id"" IS NULL;
        IF orphans > 0 THEN
            RAISE EXCEPTION 'InvoiceItems without parent Invoice: %', orphans;
        END IF;

        SELECT COUNT(*) INTO mismatched
        FROM ""InvoiceItems"" ii
        JOIN ""Invoices"" i ON i.""Id"" = ii.""InvoiceId""
        WHERE ii.""CompanyId"" <> i.""CompanyId"";
        IF mismatched > 0 THEN
            RAISE EXCEPTION 'InvoiceItems CompanyId differs from parent Invoice: %', mismatched;
        END IF;

        SELECT COUNT(*) INTO zero_rows
        FROM ""InvoiceItems""
        WHERE ""CompanyId"" = '00000000-0000-0000-0000-000000000000';
        IF zero_rows > 0 THEN
            RAISE EXCEPTION 'InvoiceItems still have zero-GUID CompanyId: %', zero_rows;
        END IF;
    END $$;");

            migrationBuilder.Sql(@"
    ALTER TABLE ""InvoiceItems"" ALTER COLUMN ""CompanyId"" DROP DEFAULT;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryMovements_Products_CompanyId_ProductId",
                table: "InventoryMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Customers_CompanyId_CustomerId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Invoices_CompanyId_InvoiceId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_CompanyId_InvoiceId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_InventoryMovements_CompanyId_ProductId",
                table: "InventoryMovements");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Customers_CompanyId_Id",
                table: "Customers");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_CustomerId",
                table: "Invoices",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryMovements_Products_ProductId",
                table: "InventoryMovements",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceItems_Products_ProductId",
                table: "InvoiceItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Customers_CustomerId",
                table: "Invoices",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Invoices_InvoiceId",
                table: "Payments",
                column: "InvoiceId",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
            
            migrationBuilder.Sql(@"
    ALTER TABLE ""InvoiceItems"" ALTER COLUMN ""CompanyId""
    SET DEFAULT '00000000-0000-0000-0000-000000000000';");
        }
    }
}
