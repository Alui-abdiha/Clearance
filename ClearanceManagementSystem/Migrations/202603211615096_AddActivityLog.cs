namespace ClearanceManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddActivityLog : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            CreateTable(
                "dbo.AccountingTransactions",
                c => new
                    {
                        TransactionID = c.Int(nullable: false, identity: true),
                        TransactionDate = c.DateTime(nullable: false),
                        TransactionType = c.String(nullable: false, maxLength: 20),
                        SourceType = c.String(nullable: false, maxLength: 50),
                        SourceId = c.Int(),
                        OrderId = c.Int(),
                        InvoiceID = c.Int(),
                        Description = c.String(nullable: false, maxLength: 300),
                        Category = c.String(maxLength: 100),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(maxLength: 50),
                        CreatedAt = c.DateTime(nullable: false),
                        ReferenceNo = c.String(),
                    })
                .PrimaryKey(t => t.TransactionID);
            
            CreateTable(
                "dbo.ActivityLogs",
                c => new
                    {
                        ActivityLogID = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        UserEmail = c.String(maxLength: 256),
                        ActionType = c.String(nullable: false, maxLength: 100),
                        Module = c.String(nullable: false, maxLength: 100),
                        RecordId = c.String(maxLength: 100),
                        Description = c.String(maxLength: 500),
                        IPAddress = c.String(maxLength: 50),
                        Url = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ActivityLogID);
            
            CreateTable(
                "dbo.BillsOfLading",
                c => new
                    {
                        BLID = c.Int(nullable: false, identity: true),
                        BLNumber = c.String(),
                        ClientID = c.Int(nullable: false),
                        VesselName = c.String(),
                        VoyageNumber = c.String(),
                        ArrivalDate = c.DateTime(nullable: false),
                        FreeDays = c.Int(nullable: false),
                        PortOfLoading = c.String(),
                        PortOfDischarge = c.String(),
                        CreatedBy = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.BLID)
                .ForeignKey("dbo.Clients", t => t.ClientID, cascadeDelete: true)
                .Index(t => t.ClientID);
            
            CreateTable(
                "dbo.Clients",
                c => new
                    {
                        ClientID = c.Int(nullable: false, identity: true),
                        ClientName = c.String(nullable: false, maxLength: 100),
                        ContactPerson = c.String(nullable: false, maxLength: 100),
                        Phone = c.String(nullable: false, maxLength: 20),
                        Email = c.String(maxLength: 100),
                        Address = c.String(nullable: false, maxLength: 255),
                        Company = c.String(maxLength: 50),
                        TaxID = c.String(maxLength: 20),
                        CreditLimit = c.Decimal(nullable: false, storeType: "money"),
                        CurrentBalance = c.Decimal(nullable: false, storeType: "money"),
                        RegistrationDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        Notes = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ClientID);
            
            CreateTable(
                "dbo.Orders",
                c => new
                    {
                        OrderId = c.Int(nullable: false, identity: true),
                        ClientID = c.Int(nullable: false),
                        BLID = c.Int(nullable: false),
                        ContainerID = c.Int(nullable: false),
                        ShippingLineID = c.Int(nullable: false),
                        OrderDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.OrderId)
                .ForeignKey("dbo.BillsOfLading", t => t.BLID)
                .ForeignKey("dbo.Clients", t => t.ClientID)
                .ForeignKey("dbo.Containers", t => t.ContainerID)
                .ForeignKey("dbo.ShippingLines", t => t.ShippingLineID)
                .Index(t => t.ClientID)
                .Index(t => t.BLID)
                .Index(t => t.ContainerID)
                .Index(t => t.ShippingLineID);
            
            CreateTable(
                "dbo.Containers",
                c => new
                    {
                        ContainerID = c.Int(nullable: false, identity: true),
                        BLID = c.Int(nullable: false),
                        ContainerNumber = c.String(),
                        ContainerType = c.String(),
                        Size = c.String(),
                        ShippingLineID = c.Int(nullable: false),
                        Status = c.String(maxLength: 50),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ContainerID)
                .ForeignKey("dbo.BillsOfLading", t => t.BLID, cascadeDelete: true)
                .ForeignKey("dbo.ShippingLines", t => t.ShippingLineID, cascadeDelete: true)
                .Index(t => t.BLID)
                .Index(t => t.ShippingLineID);
            
            CreateTable(
                "dbo.ShippingLines",
                c => new
                    {
                        ShippingLineID = c.Int(nullable: false, identity: true),
                        LineName = c.String(nullable: false, maxLength: 100),
                        BaseRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Slab1_Price = c.Decimal(precision: 18, scale: 2),
                        Slab1_Day = c.Int(),
                        Slab2_Day = c.Int(),
                        Slab2_Price = c.Decimal(precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.ShippingLineID);
            
            CreateTable(
                "dbo.OrderExpenses",
                c => new
                    {
                        OrderExpenseID = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        ExpenseCategory = c.String(nullable: false, maxLength: 100),
                        Title = c.String(nullable: false, maxLength: 200),
                        Description = c.String(maxLength: 500),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(maxLength: 50),
                        ReferenceNo = c.String(maxLength: 100),
                        ExpenseDate = c.DateTime(nullable: false),
                        PaidTo = c.String(maxLength: 150),
                        Status = c.String(maxLength: 50),
                        CreatedAt = c.DateTime(nullable: false),
                        ReceiptFilePath = c.String(),
                        ReceiptFileName = c.String(),
                    })
                .PrimaryKey(t => t.OrderExpenseID)
                .ForeignKey("dbo.Orders", t => t.OrderId, cascadeDelete: true)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.ExpenseAttachments",
                c => new
                    {
                        ExpenseAttachmentID = c.Int(nullable: false, identity: true),
                        OrderExpenseID = c.Int(nullable: false),
                        FileName = c.String(nullable: false, maxLength: 255),
                        FilePath = c.String(nullable: false, maxLength: 500),
                        FileType = c.String(maxLength: 50),
                        FileSize = c.Long(),
                        UploadedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ExpenseAttachmentID)
                .ForeignKey("dbo.OrderExpenses", t => t.OrderExpenseID, cascadeDelete: true)
                .Index(t => t.OrderExpenseID);
            
            CreateTable(
                "dbo.CapitalEntries",
                c => new
                    {
                        CapitalEntryID = c.Int(nullable: false, identity: true),
                        EntryDate = c.DateTime(nullable: false),
                        EntryType = c.String(nullable: false, maxLength: 30),
                        InvestorName = c.String(maxLength: 150),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMethod = c.String(maxLength: 50),
                        ReferenceNo = c.String(maxLength: 100),
                        Notes = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.CapitalEntryID);
            
            CreateTable(
                "dbo.CustomValuationReferences",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ItemName = c.String(),
                        Keywords = c.String(),
                        HsCode = c.String(),
                        Category = c.String(),
                        UnitCustomValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UnitOfMeasure = c.String(),
                        ImportDutyRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Employees",
                c => new
                    {
                        EmployeeID = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 100),
                        Phone = c.String(nullable: false, maxLength: 20),
                        Address = c.String(nullable: false, maxLength: 255),
                        Role = c.String(nullable: false, maxLength: 50),
                        MonthlySalary = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CurrentBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        HireDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        Notes = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.EmployeeID);
            
            CreateTable(
                "dbo.SalaryPayments",
                c => new
                    {
                        SalaryPaymentID = c.Int(nullable: false, identity: true),
                        EmployeeID = c.Int(nullable: false),
                        PaymentDate = c.DateTime(nullable: false),
                        ForMonth = c.Int(nullable: false),
                        ForYear = c.Int(nullable: false),
                        AmountPaid = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentType = c.String(nullable: false, maxLength: 20),
                        PaymentMethod = c.String(maxLength: 50),
                        ReferenceNumber = c.String(maxLength: 100),
                        Description = c.String(maxLength: 500),
                        IsAdvancePayment = c.Boolean(nullable: false),
                        IsEarlyPayment = c.Boolean(nullable: false),
                        RegularPaymentDate = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.SalaryPaymentID)
                .ForeignKey("dbo.Employees", t => t.EmployeeID, cascadeDelete: true)
                .Index(t => t.EmployeeID);
            
            CreateTable(
                "dbo.InvoiceItems",
                c => new
                    {
                        InvoiceItemID = c.Int(nullable: false, identity: true),
                        InvoiceID = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 100),
                        Details = c.String(maxLength: 500),
                        Quantity = c.Int(nullable: false),
                        Unit = c.String(maxLength: 50),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.InvoiceItemID)
                .ForeignKey("dbo.Invoices", t => t.InvoiceID, cascadeDelete: true)
                .Index(t => t.InvoiceID);
            
            CreateTable(
                "dbo.Invoices",
                c => new
                    {
                        InvoiceID = c.Int(nullable: false, identity: true),
                        InvoiceNo = c.String(nullable: false, maxLength: 50),
                        InvoiceDate = c.DateTime(nullable: false),
                        QuotationID = c.Int(),
                        ClientID = c.Int(),
                        ContainerID = c.Int(),
                        Description = c.String(maxLength: 500),
                        SubTotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Discount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(maxLength: 50),
                        DueDate = c.DateTime(nullable: false),
                        PaymentTerms = c.String(),
                        Notes = c.String(),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.InvoiceID)
                .ForeignKey("dbo.Clients", t => t.ClientID)
                .ForeignKey("dbo.Containers", t => t.ContainerID)
                .ForeignKey("dbo.Quotations", t => t.QuotationID)
                .Index(t => t.QuotationID)
                .Index(t => t.ClientID)
                .Index(t => t.ContainerID);
            
            CreateTable(
                "dbo.Quotations",
                c => new
                    {
                        QuotationID = c.Int(nullable: false, identity: true),
                        ReferenceNo = c.String(nullable: false, maxLength: 50),
                        QuotationDate = c.DateTime(nullable: false),
                        ClientID = c.Int(nullable: false),
                        ContainerID = c.Int(),
                        Description = c.String(maxLength: 500),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(maxLength: 50),
                        ValidUntil = c.DateTime(nullable: false),
                        CreatedBy = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.QuotationID)
                .ForeignKey("dbo.Clients", t => t.ClientID, cascadeDelete: true)
                .ForeignKey("dbo.Containers", t => t.ContainerID)
                .Index(t => t.ClientID)
                .Index(t => t.ContainerID);
            
            CreateTable(
                "dbo.QuotationItems",
                c => new
                    {
                        QuotationItemID = c.Int(nullable: false, identity: true),
                        QuotationID = c.Int(nullable: false),
                        Description = c.String(nullable: false, maxLength: 150),
                        Characteristics = c.String(maxLength: 500),
                        Quantity = c.Int(nullable: false),
                        Unit = c.String(maxLength: 50),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.QuotationItemID)
                .ForeignKey("dbo.Quotations", t => t.QuotationID, cascadeDelete: true)
                .Index(t => t.QuotationID);
            
            CreateTable(
                "dbo.Receipts",
                c => new
                    {
                        ReceiptID = c.Int(nullable: false, identity: true),
                        ReceiptDate = c.DateTime(nullable: false),
                        InvoiceID = c.Int(nullable: false),
                        AmountPaid = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMode = c.String(maxLength: 50),
                        PaymentAccountID = c.Int(),
                        TransactionReference = c.String(maxLength: 100),
                        CreatedAt = c.DateTime(nullable: false),
                        Notes = c.String(maxLength: 500),
                        Status = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.ReceiptID)
                .ForeignKey("dbo.Invoices", t => t.InvoiceID, cascadeDelete: true)
                .ForeignKey("dbo.PaymentAccounts", t => t.PaymentAccountID)
                .Index(t => t.InvoiceID)
                .Index(t => t.PaymentAccountID);
            
            CreateTable(
                "dbo.PaymentAccounts",
                c => new
                    {
                        PaymentAccountID = c.Int(nullable: false, identity: true),
                        AccountName = c.String(nullable: false, maxLength: 100),
                        AccountType = c.String(nullable: false, maxLength: 50),
                        AccountNumber = c.String(maxLength: 100),
                        HolderName = c.String(maxLength: 150),
                        ProviderName = c.String(maxLength: 100),
                        CurrentBalance = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Currency = c.String(maxLength: 20),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.PaymentAccountID);
            
            CreateTable(
                "dbo.PackingListItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PackingListUploadId = c.Int(nullable: false),
                        RawDescription = c.String(),
                        CleanedDescription = c.String(),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Unit = c.String(),
                        HsCode = c.String(),
                        CustomsCode = c.String(),
                        UnitCustomValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ImportDutyRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CustomsValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ImportDutyAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Matched = c.Boolean(nullable: false),
                        NeedsManualReview = c.Boolean(nullable: false),
                        AiAdvice = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.PackingListUploads", t => t.PackingListUploadId, cascadeDelete: true)
                .Index(t => t.PackingListUploadId);
            
            CreateTable(
                "dbo.PackingListUploads",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FileName = c.String(),
                        FilePath = c.String(),
                        UploadedAt = c.DateTime(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ServiceFees",
                c => new
                    {
                        ServiceFeeID = c.Int(nullable: false, identity: true),
                        ServiceID = c.Int(nullable: false),
                        ContainerSize = c.String(nullable: false, maxLength: 20),
                        Fee = c.Double(nullable: false),
                        Description = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.ServiceFeeID)
                .ForeignKey("dbo.Services", t => t.ServiceID, cascadeDelete: true)
                .Index(t => t.ServiceID);
            
            CreateTable(
                "dbo.Services",
                c => new
                    {
                        ServiceID = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Description = c.String(),
                        BaseFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.ServiceID);
            
            CreateTable(
                "dbo.TaxCalculatorModels",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        CifValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Import = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ItemCategory = c.String(),
                        Quantity = c.Int(nullable: false),
                        Uom = c.String(),
                        Vid = c.String(),
                        ExchangeRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        HsCode = c.String(),
                        Description = c.String(),
                        OriginCountry = c.String(),
                        AiSuggestedHsCode = c.String(),
                        AiCategory = c.String(),
                        MatchedReferenceItem = c.String(),
                        ReferenceUnitValue = c.Decimal(precision: 18, scale: 2),
                        ConfidenceLevel = c.String(),
                        NeedsManualReview = c.Boolean(nullable: false),
                        AiAdvice = c.String(),
                        TotalTaxes = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPayable = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CalculationDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.id);
            
            CreateTable(
                "dbo.UserRoles",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(),
                        Email = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUserLogins");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId });
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId });
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id);
            
            DropForeignKey("dbo.ServiceFees", "ServiceID", "dbo.Services");
            DropForeignKey("dbo.PackingListItems", "PackingListUploadId", "dbo.PackingListUploads");
            DropForeignKey("dbo.Receipts", "PaymentAccountID", "dbo.PaymentAccounts");
            DropForeignKey("dbo.Receipts", "InvoiceID", "dbo.Invoices");
            DropForeignKey("dbo.Invoices", "QuotationID", "dbo.Quotations");
            DropForeignKey("dbo.QuotationItems", "QuotationID", "dbo.Quotations");
            DropForeignKey("dbo.Quotations", "ContainerID", "dbo.Containers");
            DropForeignKey("dbo.Quotations", "ClientID", "dbo.Clients");
            DropForeignKey("dbo.InvoiceItems", "InvoiceID", "dbo.Invoices");
            DropForeignKey("dbo.Invoices", "ContainerID", "dbo.Containers");
            DropForeignKey("dbo.Invoices", "ClientID", "dbo.Clients");
            DropForeignKey("dbo.SalaryPayments", "EmployeeID", "dbo.Employees");
            DropForeignKey("dbo.BillsOfLading", "ClientID", "dbo.Clients");
            DropForeignKey("dbo.Orders", "ShippingLineID", "dbo.ShippingLines");
            DropForeignKey("dbo.OrderExpenses", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.ExpenseAttachments", "OrderExpenseID", "dbo.OrderExpenses");
            DropForeignKey("dbo.Orders", "ContainerID", "dbo.Containers");
            DropForeignKey("dbo.Containers", "ShippingLineID", "dbo.ShippingLines");
            DropForeignKey("dbo.Containers", "BLID", "dbo.BillsOfLading");
            DropForeignKey("dbo.Orders", "ClientID", "dbo.Clients");
            DropForeignKey("dbo.Orders", "BLID", "dbo.BillsOfLading");
            DropIndex("dbo.ServiceFees", new[] { "ServiceID" });
            DropIndex("dbo.PackingListItems", new[] { "PackingListUploadId" });
            DropIndex("dbo.Receipts", new[] { "PaymentAccountID" });
            DropIndex("dbo.Receipts", new[] { "InvoiceID" });
            DropIndex("dbo.QuotationItems", new[] { "QuotationID" });
            DropIndex("dbo.Quotations", new[] { "ContainerID" });
            DropIndex("dbo.Quotations", new[] { "ClientID" });
            DropIndex("dbo.Invoices", new[] { "ContainerID" });
            DropIndex("dbo.Invoices", new[] { "ClientID" });
            DropIndex("dbo.Invoices", new[] { "QuotationID" });
            DropIndex("dbo.InvoiceItems", new[] { "InvoiceID" });
            DropIndex("dbo.SalaryPayments", new[] { "EmployeeID" });
            DropIndex("dbo.ExpenseAttachments", new[] { "OrderExpenseID" });
            DropIndex("dbo.OrderExpenses", new[] { "OrderId" });
            DropIndex("dbo.Containers", new[] { "ShippingLineID" });
            DropIndex("dbo.Containers", new[] { "BLID" });
            DropIndex("dbo.Orders", new[] { "ShippingLineID" });
            DropIndex("dbo.Orders", new[] { "ContainerID" });
            DropIndex("dbo.Orders", new[] { "BLID" });
            DropIndex("dbo.Orders", new[] { "ClientID" });
            DropIndex("dbo.BillsOfLading", new[] { "ClientID" });
            DropTable("dbo.UserRoles");
            DropTable("dbo.TaxCalculatorModels");
            DropTable("dbo.Services");
            DropTable("dbo.ServiceFees");
            DropTable("dbo.PackingListUploads");
            DropTable("dbo.PackingListItems");
            DropTable("dbo.PaymentAccounts");
            DropTable("dbo.Receipts");
            DropTable("dbo.QuotationItems");
            DropTable("dbo.Quotations");
            DropTable("dbo.Invoices");
            DropTable("dbo.InvoiceItems");
            DropTable("dbo.SalaryPayments");
            DropTable("dbo.Employees");
            DropTable("dbo.CustomValuationReferences");
            DropTable("dbo.CapitalEntries");
            DropTable("dbo.ExpenseAttachments");
            DropTable("dbo.OrderExpenses");
            DropTable("dbo.ShippingLines");
            DropTable("dbo.Containers");
            DropTable("dbo.Orders");
            DropTable("dbo.Clients");
            DropTable("dbo.BillsOfLading");
            DropTable("dbo.ActivityLogs");
            DropTable("dbo.AccountingTransactions");
            CreateIndex("dbo.AspNetUserLogins", "UserId");
            CreateIndex("dbo.AspNetUserClaims", "UserId");
            CreateIndex("dbo.AspNetUsers", "UserName", unique: true, name: "UserNameIndex");
            CreateIndex("dbo.AspNetUserRoles", "RoleId");
            CreateIndex("dbo.AspNetUserRoles", "UserId");
            CreateIndex("dbo.AspNetRoles", "Name", unique: true, name: "RoleNameIndex");
            AddForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers", "Id", cascadeDelete: true);
            AddForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles", "Id", cascadeDelete: true);
        }
    }
}
