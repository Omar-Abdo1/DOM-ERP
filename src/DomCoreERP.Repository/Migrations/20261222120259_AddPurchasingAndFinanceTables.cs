using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DomCoreERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchasingAndFinanceTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Payments_CompanyId_Id",
                table: "Payments",
                columns: new[] { "CompanyId", "Id" });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OpeningBalance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.UniqueConstraint("AK_Accounts_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.ForeignKey(
                        name: "FK_Accounts_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinanceCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Direction = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinanceCategories", x => x.Id);
                    table.UniqueConstraint("AK_FinanceCategories_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.ForeignKey(
                        name: "FK_FinanceCategories_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    TaxNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                    table.UniqueConstraint("AK_Suppliers_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.ForeignKey(
                        name: "FK_Suppliers_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: true),
                    SupplierId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OrderDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrders", x => x.Id);
                    table.UniqueConstraint("AK_PurchaseOrders_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.UniqueConstraint("AK_PurchaseOrders_CompanyId_Id_SupplierId", x => new { x.CompanyId, x.Id, x.SupplierId });
                    table.CheckConstraint("CK_PurchaseOrders_Total_NonNegative", "\"Total\" >= 0");
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_Branches_CompanyId_BranchId",
                        columns: x => new { x.CompanyId, x.BranchId },
                        principalTable: "Branches",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_Suppliers_CompanyId_SupplierId",
                        columns: x => new { x.CompanyId, x.SupplierId },
                        principalTable: "Suppliers",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderedQuantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ReceivedQuantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    LineTotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderItems", x => x.Id);
                    table.UniqueConstraint("AK_PurchaseOrderItems_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.UniqueConstraint("AK_PurchaseOrderItems_CompanyId_PurchaseOrderId_Id", x => new { x.CompanyId, x.PurchaseOrderId, x.Id });
                    table.CheckConstraint("CK_PurchaseOrderItems_LineTotal_NonNegative", "\"LineTotal\" >= 0");
                    table.CheckConstraint("CK_PurchaseOrderItems_OrderedQuantity_Positive", "\"OrderedQuantity\" > 0");
                    table.CheckConstraint("CK_PurchaseOrderItems_ReceivedQuantity_NonNegative", "\"ReceivedQuantity\" >= 0");
                    table.CheckConstraint("CK_PurchaseOrderItems_ReceivedQuantity_NotAboveOrdered", "\"ReceivedQuantity\" <= \"OrderedQuantity\"");
                    table.CheckConstraint("CK_PurchaseOrderItems_UnitPrice_NonNegative", "\"UnitPrice\" >= 0");
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_Products_CompanyId_ProductId",
                        columns: x => new { x.CompanyId, x.ProductId },
                        principalTable: "Products",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_PurchaseOrders_CompanyId_PurchaseOrderId",
                        columns: x => new { x.CompanyId, x.PurchaseOrderId },
                        principalTable: "PurchaseOrders",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseReceipts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReceivedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReceivedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseReceipts", x => x.Id);
                    table.UniqueConstraint("AK_PurchaseReceipts_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.UniqueConstraint("AK_PurchaseReceipts_CompanyId_Id_PurchaseOrderId", x => new { x.CompanyId, x.Id, x.PurchaseOrderId });
                    table.ForeignKey(
                        name: "FK_PurchaseReceipts_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReceipts_PurchaseOrders_CompanyId_PurchaseOrderId",
                        columns: x => new { x.CompanyId, x.PurchaseOrderId },
                        principalTable: "PurchaseOrders",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReceipts_Users_ReceivedBy",
                        column: x => x.ReceivedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReceipts_Warehouses_CompanyId_WarehouseId",
                        columns: x => new { x.CompanyId, x.WarehouseId },
                        principalTable: "Warehouses",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierInvoices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseOrderId = table.Column<Guid>(type: "uuid", nullable: true),
                    Number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PaidAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierInvoices", x => x.Id);
                    table.UniqueConstraint("AK_SupplierInvoices_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.CheckConstraint("CK_SupplierInvoices_PaidAmount_NonNegative", "\"PaidAmount\" >= 0");
                    table.CheckConstraint("CK_SupplierInvoices_PaidAmount_NotAboveTotal", "\"PaidAmount\" <= \"Total\"");
                    table.CheckConstraint("CK_SupplierInvoices_Total_NonNegative", "\"Total\" >= 0");
                    table.ForeignKey(
                        name: "FK_SupplierInvoices_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierInvoices_PurchaseOrders_CompanyId_PurchaseOrderId_S~",
                        columns: x => new { x.CompanyId, x.PurchaseOrderId, x.SupplierId },
                        principalTable: "PurchaseOrders",
                        principalColumns: new[] { "CompanyId", "Id", "SupplierId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierInvoices_Suppliers_CompanyId_SupplierId",
                        columns: x => new { x.CompanyId, x.SupplierId },
                        principalTable: "Suppliers",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierInvoices_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseReceiptItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseReceiptId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseOrderItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseReceiptItems", x => x.Id);
                    table.UniqueConstraint("AK_PurchaseReceiptItems_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.UniqueConstraint("AK_PurchaseReceiptItems_CompanyId_PurchaseReceiptId_Id", x => new { x.CompanyId, x.PurchaseReceiptId, x.Id });
                    table.CheckConstraint("CK_PurchaseReceiptItems_Quantity_Positive", "\"Quantity\" > 0");
                    table.ForeignKey(
                        name: "FK_PurchaseReceiptItems_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReceiptItems_PurchaseOrderItems_CompanyId_PurchaseO~",
                        columns: x => new { x.CompanyId, x.PurchaseOrderId, x.PurchaseOrderItemId },
                        principalTable: "PurchaseOrderItems",
                        principalColumns: new[] { "CompanyId", "PurchaseOrderId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReceiptItems_PurchaseReceipts_CompanyId_PurchaseRec~",
                        columns: x => new { x.CompanyId, x.PurchaseReceiptId, x.PurchaseOrderId },
                        principalTable: "PurchaseReceipts",
                        principalColumns: new[] { "CompanyId", "Id", "PurchaseOrderId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseReturns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseReceiptId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseReturns", x => x.Id);
                    table.UniqueConstraint("AK_PurchaseReturns_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.UniqueConstraint("AK_PurchaseReturns_CompanyId_Id_PurchaseReceiptId", x => new { x.CompanyId, x.Id, x.PurchaseReceiptId });
                    table.ForeignKey(
                        name: "FK_PurchaseReturns_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReturns_PurchaseReceipts_CompanyId_PurchaseReceiptId",
                        columns: x => new { x.CompanyId, x.PurchaseReceiptId },
                        principalTable: "PurchaseReceipts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReturns_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupplierPayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierInvoiceId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RequestHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierPayments", x => x.Id);
                    table.UniqueConstraint("AK_SupplierPayments_CompanyId_Id", x => new { x.CompanyId, x.Id });
                    table.CheckConstraint("CK_SupplierPayments_Amount_Positive", "\"Amount\" > 0");
                    table.ForeignKey(
                        name: "FK_SupplierPayments_Accounts_CompanyId_AccountId",
                        columns: x => new { x.CompanyId, x.AccountId },
                        principalTable: "Accounts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayments_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayments_SupplierInvoices_CompanyId_SupplierInvoice~",
                        columns: x => new { x.CompanyId, x.SupplierInvoiceId },
                        principalTable: "SupplierInvoices",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierPayments_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseReturnItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseReceiptId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseReturnId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseReceiptItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseReturnItems", x => x.Id);
                    table.CheckConstraint("CK_PurchaseReturnItems_Quantity_Positive", "\"Quantity\" > 0");
                    table.ForeignKey(
                        name: "FK_PurchaseReturnItems_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnItems_PurchaseReceiptItems_CompanyId_Purchase~",
                        columns: x => new { x.CompanyId, x.PurchaseReceiptId, x.PurchaseReceiptItemId },
                        principalTable: "PurchaseReceiptItems",
                        principalColumns: new[] { "CompanyId", "PurchaseReceiptId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseReturnItems_PurchaseReturns_CompanyId_PurchaseRetur~",
                        columns: x => new { x.CompanyId, x.PurchaseReturnId, x.PurchaseReceiptId },
                        principalTable: "PurchaseReturns",
                        principalColumns: new[] { "CompanyId", "Id", "PurchaseReceiptId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccountTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<Guid>(type: "uuid", nullable: true),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    FinanceCategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    SalesPaymentId = table.Column<Guid>(type: "uuid", nullable: true),
                    SupplierPaymentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTransactions", x => x.Id);
                    table.CheckConstraint("CK_AccountTransactions_Amount_NonZero", "\"Amount\" <> 0");
                    table.CheckConstraint("CK_AccountTransactions_SignByType", "\n    (\"Type\" = 'SalesReceipt'    AND \"Amount\" > 0) OR\n    (\"Type\" = 'SalesRefund'     AND \"Amount\" < 0) OR\n    (\"Type\" = 'PurchasePayment' AND \"Amount\" < 0) OR\n    (\"Type\" = 'ManualIncome'    AND \"Amount\" > 0) OR\n    (\"Type\" = 'ManualExpense'   AND \"Amount\" < 0) OR\n    (\"Type\" = 'Adjustment'      AND \"Amount\" <> 0)");
                    table.CheckConstraint("CK_AccountTransactions_SourceByType", "\n    (\"Type\" IN ('SalesReceipt','SalesRefund')\n        AND \"SalesPaymentId\" IS NOT NULL AND \"SupplierPaymentId\" IS NULL) OR\n    (\"Type\" = 'PurchasePayment'\n        AND \"SupplierPaymentId\" IS NOT NULL AND \"SalesPaymentId\" IS NULL) OR\n    (\"Type\" IN ('ManualIncome','ManualExpense','Adjustment')\n        AND \"SalesPaymentId\" IS NULL AND \"SupplierPaymentId\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_AccountTransactions_Accounts_CompanyId_AccountId",
                        columns: x => new { x.CompanyId, x.AccountId },
                        principalTable: "Accounts",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountTransactions_Branches_CompanyId_BranchId",
                        columns: x => new { x.CompanyId, x.BranchId },
                        principalTable: "Branches",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountTransactions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountTransactions_FinanceCategories_CompanyId_FinanceCate~",
                        columns: x => new { x.CompanyId, x.FinanceCategoryId },
                        principalTable: "FinanceCategories",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountTransactions_Payments_CompanyId_SalesPaymentId",
                        columns: x => new { x.CompanyId, x.SalesPaymentId },
                        principalTable: "Payments",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountTransactions_SupplierPayments_CompanyId_SupplierPaym~",
                        columns: x => new { x.CompanyId, x.SupplierPaymentId },
                        principalTable: "SupplierPayments",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountTransactions_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
            
            migrationBuilder.Sql(@"
DO $$
DECLARE bad INT;
BEGIN
    SELECT COUNT(*) INTO bad
    FROM ""Payments"" p
    WHERE p.""AccountId"" IS NOT NULL
      AND NOT EXISTS (
          SELECT 1 FROM ""Accounts"" a
          WHERE a.""Id"" = p.""AccountId""
            AND a.""CompanyId"" = p.""CompanyId""
      );

    IF bad > 0 THEN
        RAISE EXCEPTION 'Payments.AccountId has % values with no matching Account in the same company. Fix before migration.', bad;
    END IF;
END $$;");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CompanyId_AccountId",
                table: "Payments",
                columns: new[] { "CompanyId", "AccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CompanyId_Name",
                table: "Accounts",
                columns: new[] { "CompanyId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CompanyId_Type_IsActive",
                table: "Accounts",
                columns: new[] { "CompanyId", "Type", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_CompanyId_AccountId_TransactionDate",
                table: "AccountTransactions",
                columns: new[] { "CompanyId", "AccountId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_CompanyId_BranchId",
                table: "AccountTransactions",
                columns: new[] { "CompanyId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_CompanyId_FinanceCategoryId",
                table: "AccountTransactions",
                columns: new[] { "CompanyId", "FinanceCategoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_CompanyId_SalesPaymentId",
                table: "AccountTransactions",
                columns: new[] { "CompanyId", "SalesPaymentId" },
                unique: true,
                filter: "\"SalesPaymentId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_CompanyId_SupplierPaymentId",
                table: "AccountTransactions",
                columns: new[] { "CompanyId", "SupplierPaymentId" },
                unique: true,
                filter: "\"SupplierPaymentId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_CompanyId_Type_TransactionDate",
                table: "AccountTransactions",
                columns: new[] { "CompanyId", "Type", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountTransactions_CreatedBy",
                table: "AccountTransactions",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FinanceCategories_CompanyId_Direction_IsActive",
                table: "FinanceCategories",
                columns: new[] { "CompanyId", "Direction", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_FinanceCategories_CompanyId_Name_Direction",
                table: "FinanceCategories",
                columns: new[] { "CompanyId", "Name", "Direction" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_CompanyId_ProductId",
                table: "PurchaseOrderItems",
                columns: new[] { "CompanyId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_CompanyId_PurchaseOrderId",
                table: "PurchaseOrderItems",
                columns: new[] { "CompanyId", "PurchaseOrderId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CompanyId_BranchId_OrderDate",
                table: "PurchaseOrders",
                columns: new[] { "CompanyId", "BranchId", "OrderDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CompanyId_Number",
                table: "PurchaseOrders",
                columns: new[] { "CompanyId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CompanyId_Status",
                table: "PurchaseOrders",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CompanyId_SupplierId_Status",
                table: "PurchaseOrders",
                columns: new[] { "CompanyId", "SupplierId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CreatedBy",
                table: "PurchaseOrders",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceiptItems_CompanyId_PurchaseOrderId_PurchaseOrde~",
                table: "PurchaseReceiptItems",
                columns: new[] { "CompanyId", "PurchaseOrderId", "PurchaseOrderItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceiptItems_CompanyId_PurchaseOrderItemId",
                table: "PurchaseReceiptItems",
                columns: new[] { "CompanyId", "PurchaseOrderItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceiptItems_CompanyId_PurchaseReceiptId",
                table: "PurchaseReceiptItems",
                columns: new[] { "CompanyId", "PurchaseReceiptId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceiptItems_CompanyId_PurchaseReceiptId_PurchaseOr~",
                table: "PurchaseReceiptItems",
                columns: new[] { "CompanyId", "PurchaseReceiptId", "PurchaseOrderId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipts_CompanyId_Number",
                table: "PurchaseReceipts",
                columns: new[] { "CompanyId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipts_CompanyId_PurchaseOrderId_ReceivedDate",
                table: "PurchaseReceipts",
                columns: new[] { "CompanyId", "PurchaseOrderId", "ReceivedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipts_CompanyId_WarehouseId_ReceivedDate",
                table: "PurchaseReceipts",
                columns: new[] { "CompanyId", "WarehouseId", "ReceivedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReceipts_ReceivedBy",
                table: "PurchaseReceipts",
                column: "ReceivedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItems_CompanyId_PurchaseReceiptId_PurchaseRec~",
                table: "PurchaseReturnItems",
                columns: new[] { "CompanyId", "PurchaseReceiptId", "PurchaseReceiptItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItems_CompanyId_PurchaseReceiptItemId",
                table: "PurchaseReturnItems",
                columns: new[] { "CompanyId", "PurchaseReceiptItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItems_CompanyId_PurchaseReturnId",
                table: "PurchaseReturnItems",
                columns: new[] { "CompanyId", "PurchaseReturnId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItems_CompanyId_PurchaseReturnId_PurchaseRece~",
                table: "PurchaseReturnItems",
                columns: new[] { "CompanyId", "PurchaseReturnId", "PurchaseReceiptId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturns_CompanyId_Number",
                table: "PurchaseReturns",
                columns: new[] { "CompanyId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturns_CompanyId_PurchaseReceiptId",
                table: "PurchaseReturns",
                columns: new[] { "CompanyId", "PurchaseReceiptId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturns_CompanyId_Status",
                table: "PurchaseReturns",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturns_CreatedBy",
                table: "PurchaseReturns",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoices_CompanyId_Number",
                table: "SupplierInvoices",
                columns: new[] { "CompanyId", "Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoices_CompanyId_PurchaseOrderId",
                table: "SupplierInvoices",
                columns: new[] { "CompanyId", "PurchaseOrderId" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoices_CompanyId_PurchaseOrderId_SupplierId",
                table: "SupplierInvoices",
                columns: new[] { "CompanyId", "PurchaseOrderId", "SupplierId" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoices_CompanyId_SupplierId_Status",
                table: "SupplierInvoices",
                columns: new[] { "CompanyId", "SupplierId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoices_CreatedBy",
                table: "SupplierInvoices",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayments_CompanyId_AccountId",
                table: "SupplierPayments",
                columns: new[] { "CompanyId", "AccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayments_CompanyId_IdempotencyKey",
                table: "SupplierPayments",
                columns: new[] { "CompanyId", "IdempotencyKey" },
                unique: true,
                filter: "\"IdempotencyKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayments_CompanyId_SupplierInvoiceId_PaymentDate",
                table: "SupplierPayments",
                columns: new[] { "CompanyId", "SupplierInvoiceId", "PaymentDate" });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayments_CreatedBy",
                table: "SupplierPayments",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CompanyId_IsActive",
                table: "Suppliers",
                columns: new[] { "CompanyId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CompanyId_Name",
                table: "Suppliers",
                columns: new[] { "CompanyId", "Name" });

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Accounts_CompanyId_AccountId",
                table: "Payments",
                columns: new[] { "CompanyId", "AccountId" },
                principalTable: "Accounts",
                principalColumns: new[] { "CompanyId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Accounts_CompanyId_AccountId",
                table: "Payments");

            migrationBuilder.DropTable(
                name: "AccountTransactions");

            migrationBuilder.DropTable(
                name: "PurchaseReturnItems");

            migrationBuilder.DropTable(
                name: "FinanceCategories");

            migrationBuilder.DropTable(
                name: "SupplierPayments");

            migrationBuilder.DropTable(
                name: "PurchaseReceiptItems");

            migrationBuilder.DropTable(
                name: "PurchaseReturns");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "SupplierInvoices");

            migrationBuilder.DropTable(
                name: "PurchaseOrderItems");

            migrationBuilder.DropTable(
                name: "PurchaseReceipts");

            migrationBuilder.DropTable(
                name: "PurchaseOrders");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Payments_CompanyId_Id",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_CompanyId_AccountId",
                table: "Payments");
        }
    }
}
