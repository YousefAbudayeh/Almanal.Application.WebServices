using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Almanal.Application.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial_Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "auctionCompanies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    auctionCoUid = table.Column<Guid>(type: "uuid", nullable: false),
                    auctionCoCr = table.Column<string>(type: "text", nullable: false),
                    auctionCoName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_auctionCompanies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "brandMasters",
                columns: table => new
                {
                    makerBrandCode = table.Column<Guid>(type: "uuid", nullable: false),
                    makerBrandNameEn = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_brandMasters", x => x.makerBrandCode);
                });

            migrationBuilder.CreateTable(
                name: "collectionReceipts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    calculationReqUid = table.Column<Guid>(type: "uuid", nullable: false),
                    responseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    receipt1 = table.Column<string>(type: "text", nullable: false),
                    receipt2 = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_collectionReceipts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "customerAccountEstablishments",
                columns: table => new
                {
                    customerEstUid = table.Column<Guid>(type: "uuid", nullable: false),
                    establishmentNameEn = table.Column<string>(type: "text", nullable: false),
                    phoneNumber = table.Column<string>(type: "text", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_customerAccountEstablishments", x => x.customerEstUid);
                });

            migrationBuilder.CreateTable(
                name: "deliveryTransferOrderHeaders",
                columns: table => new
                {
                    deliveryOrderUid = table.Column<Guid>(type: "uuid", nullable: false),
                    orderRefNumber = table.Column<string>(type: "text", nullable: false),
                    fromWarehouseUid = table.Column<Guid>(type: "uuid", nullable: false),
                    destinationWarehouseUid = table.Column<Guid>(type: "uuid", nullable: false),
                    financeCoUid = table.Column<Guid>(type: "uuid", nullable: false),
                    auctionCoUid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_deliveryTransferOrderHeaders", x => x.deliveryOrderUid);
                });

            migrationBuilder.CreateTable(
                name: "financeCompanies",
                columns: table => new
                {
                    financeCoUid = table.Column<Guid>(type: "uuid", nullable: false),
                    financeCoCr = table.Column<string>(type: "text", nullable: false),
                    financeCoName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_financeCompanies", x => x.financeCoUid);
                });

            migrationBuilder.CreateTable(
                name: "handoverLetters",
                columns: table => new
                {
                    deliveryOrderUid = table.Column<Guid>(type: "uuid", nullable: false),
                    responseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    letterNumber = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_handoverLetters", x => x.deliveryOrderUid);
                });

            migrationBuilder.CreateTable(
                name: "invoicingTransactions",
                columns: table => new
                {
                    invoiceId = table.Column<Guid>(type: "uuid", nullable: false),
                    invoiceDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    exitId = table.Column<Guid>(type: "uuid", nullable: false),
                    financeCoUid = table.Column<Guid>(type: "uuid", nullable: false),
                    auctionCoUid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_invoicingTransactions", x => x.invoiceId);
                });

            migrationBuilder.CreateTable(
                name: "staffAccounts",
                columns: table => new
                {
                    staffAccountUid = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    staffNo = table.Column<string>(type: "text", nullable: false),
                    staffNameAr = table.Column<string>(type: "text", nullable: false),
                    staffRoleType = table.Column<short>(type: "smallint", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    isActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_staffAccounts", x => x.staffAccountUid);
                });

            migrationBuilder.CreateTable(
                name: "warehouseMasters",
                columns: table => new
                {
                    warehouseUid = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouseName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_warehouseMasters", x => x.warehouseUid);
                });

            migrationBuilder.CreateTable(
                name: "warehouseUsers",
                columns: table => new
                {
                    warehouseUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouseUid = table.Column<Guid>(type: "uuid", nullable: false),
                    staffNameAr = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    staffRoleType = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_warehouseUsers", x => x.warehouseUserId);
                });

            migrationBuilder.CreateTable(
                name: "productMasters",
                columns: table => new
                {
                    makerProductCode = table.Column<Guid>(type: "uuid", nullable: false),
                    makerBrandCode = table.Column<Guid>(type: "uuid", nullable: false),
                    makerProductNameEn = table.Column<string>(type: "text", nullable: false),
                    brandMakerBrandCode = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_productMasters", x => x.makerProductCode);
                    table.ForeignKey(
                        name: "fK_productMasters_brandMasters_brandMakerBrandCode",
                        column: x => x.brandMakerBrandCode,
                        principalTable: "brandMasters",
                        principalColumn: "makerBrandCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "customerAccounts",
                columns: table => new
                {
                    customerAccountUid = table.Column<Guid>(type: "uuid", nullable: false),
                    customerEstUid = table.Column<Guid>(type: "uuid", nullable: false),
                    phoneNumber = table.Column<string>(type: "text", nullable: false),
                    customerId = table.Column<string>(type: "text", nullable: false),
                    createdAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    establishmentCustomerEstUid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_customerAccounts", x => x.customerAccountUid);
                    table.ForeignKey(
                        name: "fK_customerAccounts_customerAccountEstablishments_establishmen~",
                        column: x => x.establishmentCustomerEstUid,
                        principalTable: "customerAccountEstablishments",
                        principalColumn: "customerEstUid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "customerAccountPasswords",
                columns: table => new
                {
                    passwordUid = table.Column<Guid>(type: "uuid", nullable: false),
                    customerAccountUid = table.Column<Guid>(type: "uuid", nullable: false),
                    staffAccountUid = table.Column<Guid>(type: "uuid", nullable: true),
                    warehouseAccountUid = table.Column<Guid>(type: "uuid", nullable: true),
                    password = table.Column<string>(type: "text", nullable: false),
                    salt = table.Column<string>(type: "text", nullable: false),
                    expiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    isUsed = table.Column<bool>(type: "boolean", nullable: false),
                    customerAccountUid1 = table.Column<Guid>(type: "uuid", nullable: false),
                    staffAccountUid1 = table.Column<Guid>(type: "uuid", nullable: true),
                    warehouseUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_customerAccountPasswords", x => x.passwordUid);
                    table.ForeignKey(
                        name: "fK_customerAccountPasswords_customerAccounts_customerAccountUi~",
                        column: x => x.customerAccountUid1,
                        principalTable: "customerAccounts",
                        principalColumn: "customerAccountUid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_customerAccountPasswords_staffAccounts_staffAccountUid1",
                        column: x => x.staffAccountUid1,
                        principalTable: "staffAccounts",
                        principalColumn: "staffAccountUid");
                    table.ForeignKey(
                        name: "fK_customerAccountPasswords_warehouseUsers_warehouseUserId",
                        column: x => x.warehouseUserId,
                        principalTable: "warehouseUsers",
                        principalColumn: "warehouseUserId");
                });

            migrationBuilder.CreateTable(
                name: "vehicleInCustody",
                columns: table => new
                {
                    caseId = table.Column<Guid>(type: "uuid", nullable: false),
                    makerProductCode = table.Column<Guid>(type: "uuid", nullable: false),
                    currentWarehouseUid = table.Column<Guid>(type: "uuid", nullable: false),
                    customerAccountUid = table.Column<Guid>(type: "uuid", nullable: false),
                    financeCoUid = table.Column<Guid>(type: "uuid", nullable: true),
                    auctionCoUid = table.Column<Guid>(type: "uuid", nullable: true),
                    isReturnedToLessee = table.Column<bool>(type: "boolean", nullable: false),
                    isPurchasedByAuctionCo = table.Column<bool>(type: "boolean", nullable: false),
                    productMakerProductCode = table.Column<Guid>(type: "uuid", nullable: false),
                    currentWarehouseWarehouseUid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_vehicleInCustody", x => x.caseId);
                    table.ForeignKey(
                        name: "fK_vehicleInCustody_auctionCompanies_auctionCoUid",
                        column: x => x.auctionCoUid,
                        principalTable: "auctionCompanies",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fK_vehicleInCustody_customerAccounts_customerAccountUid",
                        column: x => x.customerAccountUid,
                        principalTable: "customerAccounts",
                        principalColumn: "customerAccountUid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_vehicleInCustody_financeCompanies_financeCoUid",
                        column: x => x.financeCoUid,
                        principalTable: "financeCompanies",
                        principalColumn: "financeCoUid");
                    table.ForeignKey(
                        name: "fK_vehicleInCustody_productMasters_productMakerProductCode",
                        column: x => x.productMakerProductCode,
                        principalTable: "productMasters",
                        principalColumn: "makerProductCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_vehicleInCustody_warehouseMasters_currentWarehouseWarehouse~",
                        column: x => x.currentWarehouseWarehouseUid,
                        principalTable: "warehouseMasters",
                        principalColumn: "warehouseUid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "auctionCoVehiclePurchaseRequests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchaseRequestNumber = table.Column<Guid>(type: "uuid", nullable: false),
                    financeCompanyUid = table.Column<Guid>(type: "uuid", nullable: false),
                    caseId = table.Column<Guid>(type: "uuid", nullable: false),
                    auctionCompanyUid = table.Column<Guid>(type: "uuid", nullable: false),
                    financeCompanyFinanceCoUid = table.Column<Guid>(type: "uuid", nullable: false),
                    auctionCompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicleCaseId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_auctionCoVehiclePurchaseRequests", x => x.id);
                    table.ForeignKey(
                        name: "fK_auctionCoVehiclePurchaseRequests_auctionCompanies_auctionCo~",
                        column: x => x.auctionCompanyId,
                        principalTable: "auctionCompanies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_auctionCoVehiclePurchaseRequests_financeCompanies_financeCo~",
                        column: x => x.financeCompanyFinanceCoUid,
                        principalTable: "financeCompanies",
                        principalColumn: "financeCoUid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_auctionCoVehiclePurchaseRequests_vehicleInCustody_vehicleCa~",
                        column: x => x.vehicleCaseId,
                        principalTable: "vehicleInCustody",
                        principalColumn: "caseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "deliveryTransferOrderDetails",
                columns: table => new
                {
                    deliveryOrderUid = table.Column<Guid>(type: "uuid", nullable: false),
                    caseId = table.Column<Guid>(type: "uuid", nullable: false),
                    headerDeliveryOrderUid = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicleCaseId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_deliveryTransferOrderDetails", x => x.deliveryOrderUid);
                    table.ForeignKey(
                        name: "fK_deliveryTransferOrderDetails_deliveryTransferOrderHeaders_h~",
                        column: x => x.headerDeliveryOrderUid,
                        principalTable: "deliveryTransferOrderHeaders",
                        principalColumn: "deliveryOrderUid",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_deliveryTransferOrderDetails_vehicleInCustody_vehicleCaseId",
                        column: x => x.vehicleCaseId,
                        principalTable: "vehicleInCustody",
                        principalColumn: "caseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "duesAndFeesRequests",
                columns: table => new
                {
                    calculationRequestUid = table.Column<Guid>(type: "uuid", nullable: false),
                    requestDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    caseId = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicleCaseId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_duesAndFeesRequests", x => x.calculationRequestUid);
                    table.ForeignKey(
                        name: "fK_duesAndFeesRequests_vehicleInCustody_vehicleCaseId",
                        column: x => x.vehicleCaseId,
                        principalTable: "vehicleInCustody",
                        principalColumn: "caseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "warehouseEntries",
                columns: table => new
                {
                    entryId = table.Column<Guid>(type: "uuid", nullable: false),
                    caseId = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouseUid = table.Column<Guid>(type: "uuid", nullable: false),
                    driverId = table.Column<string>(type: "text", nullable: false),
                    driverName = table.Column<string>(type: "text", nullable: false),
                    deliveryOrderUid = table.Column<Guid>(type: "uuid", nullable: false),
                    enteredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    vehicleCaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouseUid1 = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_warehouseEntries", x => x.entryId);
                    table.ForeignKey(
                        name: "fK_warehouseEntries_vehicleInCustody_vehicleCaseId",
                        column: x => x.vehicleCaseId,
                        principalTable: "vehicleInCustody",
                        principalColumn: "caseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_warehouseEntries_warehouseMasters_warehouseUid1",
                        column: x => x.warehouseUid1,
                        principalTable: "warehouseMasters",
                        principalColumn: "warehouseUid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "warehouseExits",
                columns: table => new
                {
                    exitId = table.Column<Guid>(type: "uuid", nullable: false),
                    caseId = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouseUid = table.Column<Guid>(type: "uuid", nullable: false),
                    receiverId = table.Column<string>(type: "text", nullable: false),
                    receiverName = table.Column<string>(type: "text", nullable: false),
                    deliveryOrderUid = table.Column<Guid>(type: "uuid", nullable: false),
                    exitedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    vehicleCaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    warehouseUid1 = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_warehouseExits", x => x.exitId);
                    table.ForeignKey(
                        name: "fK_warehouseExits_vehicleInCustody_vehicleCaseId",
                        column: x => x.vehicleCaseId,
                        principalTable: "vehicleInCustody",
                        principalColumn: "caseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fK_warehouseExits_warehouseMasters_warehouseUid1",
                        column: x => x.warehouseUid1,
                        principalTable: "warehouseMasters",
                        principalColumn: "warehouseUid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "duesAndFeesCalculations",
                columns: table => new
                {
                    calculationRequestUid = table.Column<Guid>(type: "uuid", nullable: false),
                    responseDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    chargeCode = table.Column<string>(type: "text", nullable: false),
                    chargeDescription = table.Column<string>(type: "text", nullable: false),
                    requestCalculationRequestUid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pK_duesAndFeesCalculations", x => x.calculationRequestUid);
                    table.ForeignKey(
                        name: "fK_duesAndFeesCalculations_duesAndFeesRequests_requestCalculat~",
                        column: x => x.requestCalculationRequestUid,
                        principalTable: "duesAndFeesRequests",
                        principalColumn: "calculationRequestUid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "iX_auctionCoVehiclePurchaseRequests_auctionCompanyId",
                table: "auctionCoVehiclePurchaseRequests",
                column: "auctionCompanyId");

            migrationBuilder.CreateIndex(
                name: "iX_auctionCoVehiclePurchaseRequests_financeCompanyFinanceCoUid",
                table: "auctionCoVehiclePurchaseRequests",
                column: "financeCompanyFinanceCoUid");

            migrationBuilder.CreateIndex(
                name: "iX_auctionCoVehiclePurchaseRequests_vehicleCaseId",
                table: "auctionCoVehiclePurchaseRequests",
                column: "vehicleCaseId");

            migrationBuilder.CreateIndex(
                name: "iX_customerAccountPasswords_customerAccountUid1",
                table: "customerAccountPasswords",
                column: "customerAccountUid1");

            migrationBuilder.CreateIndex(
                name: "iX_customerAccountPasswords_staffAccountUid1",
                table: "customerAccountPasswords",
                column: "staffAccountUid1");

            migrationBuilder.CreateIndex(
                name: "iX_customerAccountPasswords_warehouseUserId",
                table: "customerAccountPasswords",
                column: "warehouseUserId");

            migrationBuilder.CreateIndex(
                name: "iX_customerAccounts_establishmentCustomerEstUid",
                table: "customerAccounts",
                column: "establishmentCustomerEstUid");

            migrationBuilder.CreateIndex(
                name: "iX_deliveryTransferOrderDetails_headerDeliveryOrderUid",
                table: "deliveryTransferOrderDetails",
                column: "headerDeliveryOrderUid");

            migrationBuilder.CreateIndex(
                name: "iX_deliveryTransferOrderDetails_vehicleCaseId",
                table: "deliveryTransferOrderDetails",
                column: "vehicleCaseId");

            migrationBuilder.CreateIndex(
                name: "iX_duesAndFeesCalculations_requestCalculationRequestUid",
                table: "duesAndFeesCalculations",
                column: "requestCalculationRequestUid");

            migrationBuilder.CreateIndex(
                name: "iX_duesAndFeesRequests_vehicleCaseId",
                table: "duesAndFeesRequests",
                column: "vehicleCaseId");

            migrationBuilder.CreateIndex(
                name: "iX_productMasters_brandMakerBrandCode",
                table: "productMasters",
                column: "brandMakerBrandCode");

            migrationBuilder.CreateIndex(
                name: "iX_vehicleInCustody_auctionCoUid",
                table: "vehicleInCustody",
                column: "auctionCoUid");

            migrationBuilder.CreateIndex(
                name: "iX_vehicleInCustody_currentWarehouseWarehouseUid",
                table: "vehicleInCustody",
                column: "currentWarehouseWarehouseUid");

            migrationBuilder.CreateIndex(
                name: "iX_vehicleInCustody_customerAccountUid",
                table: "vehicleInCustody",
                column: "customerAccountUid");

            migrationBuilder.CreateIndex(
                name: "iX_vehicleInCustody_financeCoUid",
                table: "vehicleInCustody",
                column: "financeCoUid");

            migrationBuilder.CreateIndex(
                name: "iX_vehicleInCustody_productMakerProductCode",
                table: "vehicleInCustody",
                column: "productMakerProductCode");

            migrationBuilder.CreateIndex(
                name: "iX_warehouseEntries_vehicleCaseId",
                table: "warehouseEntries",
                column: "vehicleCaseId");

            migrationBuilder.CreateIndex(
                name: "iX_warehouseEntries_warehouseUid1",
                table: "warehouseEntries",
                column: "warehouseUid1");

            migrationBuilder.CreateIndex(
                name: "iX_warehouseExits_vehicleCaseId",
                table: "warehouseExits",
                column: "vehicleCaseId");

            migrationBuilder.CreateIndex(
                name: "iX_warehouseExits_warehouseUid1",
                table: "warehouseExits",
                column: "warehouseUid1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auctionCoVehiclePurchaseRequests");

            migrationBuilder.DropTable(
                name: "collectionReceipts");

            migrationBuilder.DropTable(
                name: "customerAccountPasswords");

            migrationBuilder.DropTable(
                name: "deliveryTransferOrderDetails");

            migrationBuilder.DropTable(
                name: "duesAndFeesCalculations");

            migrationBuilder.DropTable(
                name: "handoverLetters");

            migrationBuilder.DropTable(
                name: "invoicingTransactions");

            migrationBuilder.DropTable(
                name: "warehouseEntries");

            migrationBuilder.DropTable(
                name: "warehouseExits");

            migrationBuilder.DropTable(
                name: "staffAccounts");

            migrationBuilder.DropTable(
                name: "warehouseUsers");

            migrationBuilder.DropTable(
                name: "deliveryTransferOrderHeaders");

            migrationBuilder.DropTable(
                name: "duesAndFeesRequests");

            migrationBuilder.DropTable(
                name: "vehicleInCustody");

            migrationBuilder.DropTable(
                name: "auctionCompanies");

            migrationBuilder.DropTable(
                name: "customerAccounts");

            migrationBuilder.DropTable(
                name: "financeCompanies");

            migrationBuilder.DropTable(
                name: "productMasters");

            migrationBuilder.DropTable(
                name: "warehouseMasters");

            migrationBuilder.DropTable(
                name: "customerAccountEstablishments");

            migrationBuilder.DropTable(
                name: "brandMasters");
        }
    }
}
