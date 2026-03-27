using System.Data.Entity;

namespace ClearanceManagementSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection")
        {
            Database.SetInitializer<AppDbContext>(null);
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceFee> ServiceFees { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<SalaryPayment> SalaryPayments { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<BillOfLading> BillOfLadings { get; set; }
        public DbSet<Container> Containers { get; set; }
        public DbSet<ShippingLine> ShippingLines { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItems> InvoiceItems { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<TaxCalculatorModel> TaxCalculatorModels { get; set; }
        public DbSet<UserRoles> UserRoles { get; set; }
        public DbSet<CustomValuationReference> CustomValuationReferences { get; set; }
        public DbSet<PackingListUpload> PackingListUploads { get; set; }
        public DbSet<PackingListItem> PackingListItems { get; set; }

        public DbSet<OrderExpense> OrderExpenses { get; set; }
        public DbSet<ExpenseAttachment> ExpenseAttachments { get; set; }
        public DbSet<AccountingTransaction> AccountingTransactions { get; set; }
        public DbSet<CapitalEntry> CapitalEntries { get; set; }
        public DbSet<PaymentAccount> PaymentAccounts { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<CommunicationLog> CommunicationLogs { get; set; }
        public DbSet<MessageTemplate> MessageTemplates { get; set; }
        public DbSet<NotificationSetting> NotificationSettings { get; set; }
        public DbSet<OrderExpenseRequest> OrderExpenseRequests { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>()
                .HasRequired(o => o.BillOfLading)
                .WithMany()
                .HasForeignKey(o => o.BLID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Container)
                .WithMany()
                .HasForeignKey(o => o.ContainerID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>()
                .HasRequired(o => o.ShippingLine)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.ShippingLineID)
                .WillCascadeOnDelete(false);
        
    }
    }
}