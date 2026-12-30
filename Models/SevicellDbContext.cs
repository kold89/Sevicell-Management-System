using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using WpfApp1.Data;

namespace WpfApp1.Models;

public partial class SevicellDbContext : DbContext
{
    public SevicellDbContext()
    {
    }

    public SevicellDbContext(DbContextOptions<SevicellDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditTable> AuditTables { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<ContractPayment> ContractPayments { get; set; }

    public virtual DbSet<ContractStatus> ContractStatuses { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustumerStatus> CustumerStatuses { get; set; }

    public virtual DbSet<DebtInstallment> DebtInstallments { get; set; }

    public virtual DbSet<DebtInstallmentStatus> DebtInstallmentStatuses { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<Frequency> Frequencies { get; set; }

    public virtual DbSet<InstallmentPayment> InstallmentPayments { get; set; }

    public virtual DbSet<InventoryMovement> InventoryMovements { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<PhoneStatus> PhoneStatuses { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductUnit> ProductUnits { get; set; }

    public virtual DbSet<PurchaseDetail> PurchaseDetails { get; set; }

    public virtual DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }

    public virtual DbSet<RepairDetail> RepairDetails { get; set; }

    public virtual DbSet<RepairDraft> RepairDrafts { get; set; }

    public virtual DbSet<RepairOrder> RepairOrders { get; set; }

    public virtual DbSet<RepairPhoto> RepairPhotos { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RolePermission> RolePermissions { get; set; }

    public virtual DbSet<SalesDetail> SalesDetails { get; set; }

    public virtual DbSet<SalesInvoice> SalesInvoices { get; set; }

    public virtual DbSet<Seller> Sellers { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Technician> Technicians { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(DbSettings.ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Latin1_General_CI_AS");

        modelBuilder.Entity<AuditTable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditTab__3214EC075430F386");

            entity.ToTable("AuditTable");

            entity.Property(e => e.Accion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.AffectedTable)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DateCreate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("dateCreate");
            entity.Property(e => e.ObjectId)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithMany(p => p.AuditTables)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Auditoria_Usuarios");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Brand__3214EC0715A39F1C");

            entity.ToTable("Brand");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Category__3214EC070060C998");

            entity.ToTable("Category");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__contract__3213E83F3273D0EF");

            entity.ToTable("contract");

            entity.HasIndex(e => e.ClientId, "idx_contract_client");

            entity.HasIndex(e => e.FirstDueDate, "idx_contract_due_date");

            entity.HasIndex(e => e.SellerId, "idx_contract_seller");

            entity.HasIndex(e => e.StatusId, "idx_contract_status");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.DownPayment)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("down_payment");
            entity.Property(e => e.FinancedBalance)
                .HasComputedColumnSql("([sale_price]-[down_payment])", true)
                .HasColumnType("decimal(13, 2)")
                .HasColumnName("financed_balance");
            entity.Property(e => e.FirstDueDate).HasColumnName("first_due_date");
            entity.Property(e => e.FrequencyId).HasColumnName("frequency_id");
            entity.Property(e => e.InstallmentAmount)
                .HasComputedColumnSql("(case when [installment_count]>(0) then ([sale_price]-[down_payment])/[installment_count] else (0) end)", true)
                .HasColumnType("decimal(24, 13)")
                .HasColumnName("installment_amount");
            entity.Property(e => e.InstallmentCount).HasColumnName("installment_count");
            entity.Property(e => e.LastDueDate).HasColumnName("last_due_date");
            entity.Property(e => e.LateInterestRate)
                .HasDefaultValue(0.0000m)
                .HasColumnType("decimal(5, 4)")
                .HasColumnName("late_interest_rate");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.PendingBalance)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("pending_balance");
            entity.Property(e => e.ProductUnitId).HasColumnName("product_unit_id");
            entity.Property(e => e.SalePrice)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("sale_price");
            entity.Property(e => e.SellerId).HasColumnName("seller_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.TotalDebt)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total_debt");

            entity.HasOne(d => d.Client).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contract_client");

            entity.HasOne(d => d.Frequency).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.FrequencyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contract_frequency");

            entity.HasOne(d => d.ProductUnit).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.ProductUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contract_product_unit");

            entity.HasOne(d => d.Seller).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contract_seller");

            entity.HasOne(d => d.Status).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_contract_status");
        });

        modelBuilder.Entity<ContractPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__contract__3213E83F1177077A");

            entity.ToTable("contract_payment");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.InstallmentId).HasColumnName("installment_id");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.PaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("payment_date");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(50)
                .HasColumnName("payment_method");
            entity.Property(e => e.ReceivedBy).HasColumnName("received_by");

            entity.HasOne(d => d.Contract).WithMany(p => p.ContractPayments)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cp_contract");

            entity.HasOne(d => d.Installment).WithMany(p => p.ContractPayments)
                .HasForeignKey(d => d.InstallmentId)
                .HasConstraintName("fk_cp_installment");
        });

        modelBuilder.Entity<ContractStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__contract__3213E83F2E44F05A");

            entity.ToTable("contract_status");

            entity.HasIndex(e => e.Code, "UQ__contract__357D4CF9B3E727F5").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.ColorBadge)
                .HasMaxLength(7)
                .HasColumnName("color_badge");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.FlowOrder).HasColumnName("flow_order");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3214EC07AB8D1B5C");

            entity.ToTable("Customer");

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Dni)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("DNI");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<CustumerStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__custumer__3213E83FAED7448D");

            entity.ToTable("custumer_status");

            entity.HasIndex(e => e.Code, "UQ__custumer__357D4CF96EB7604E").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
        });

        modelBuilder.Entity<DebtInstallment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__debt_ins__3213E83FDDC9E087");

            entity.ToTable("debt_installment");

            entity.HasIndex(e => e.ContractId, "idx_installment_contract");

            entity.HasIndex(e => e.DueDate, "idx_installment_due_date");

            entity.HasIndex(e => e.StatusId, "idx_installment_status");

            entity.HasIndex(e => new { e.ContractId, e.InstallmentNumber }, "uq_contract_installment").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.ExpectedAmount)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("expected_amount");
            entity.Property(e => e.InstallmentNumber).HasColumnName("installment_number");
            entity.Property(e => e.LateInterest)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("late_interest");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.PaidAmount)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("paid_amount");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.ReceivedBy).HasColumnName("received_by");
            entity.Property(e => e.StatusId).HasColumnName("status_id");

            entity.HasOne(d => d.Contract).WithMany(p => p.DebtInstallments)
                .HasForeignKey(d => d.ContractId)
                .HasConstraintName("fk_installment_contract");

            entity.HasOne(d => d.ReceivedByNavigation).WithMany(p => p.DebtInstallments)
                .HasForeignKey(d => d.ReceivedBy)
                .HasConstraintName("fk_installment_received_by");

            entity.HasOne(d => d.Status).WithMany(p => p.DebtInstallments)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_installment_status");
        });

        modelBuilder.Entity<DebtInstallmentStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__debt_ins__3213E83FFF0E9F31");

            entity.ToTable("debt_installment_status");

            entity.HasIndex(e => e.Code, "UQ__debt_ins__357D4CF95813FA3F").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.IsExpired)
                .HasDefaultValue(false)
                .HasColumnName("is_expired");
            entity.Property(e => e.IsPaid)
                .HasDefaultValue(false)
                .HasColumnName("is_paid");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Device__3214EC07FADEBF0E");

            entity.ToTable("Device");

            entity.Property(e => e.Imei)
                .HasMaxLength(50)
                .HasColumnName("IMEI");
            entity.Property(e => e.Model).HasMaxLength(100);

            entity.HasOne(d => d.Brand).WithMany(p => p.Devices)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK__Device__BrandId__29221CFB");

            entity.HasOne(d => d.Customer).WithMany(p => p.Devices)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Device__Customer__2A164134");
        });

        modelBuilder.Entity<Frequency>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__frequenc__3213E83FFC0E6748");

            entity.ToTable("frequency");

            entity.HasIndex(e => e.Code, "UQ__frequenc__357D4CF9384D1094").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.DaysPeriod).HasColumnName("days_period");
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .HasColumnName("description");
        });

        modelBuilder.Entity<InstallmentPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__installm__3213E83F12004869");

            entity.ToTable("installment_payments");

            entity.HasIndex(e => e.InstallmentId, "IX_InstallmentPayments_InstallmentId");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.InstallmentId).HasColumnName("installment_id");
            entity.Property(e => e.Notes)
                .HasMaxLength(255)
                .HasColumnName("notes");
            entity.Property(e => e.PaymentDate)
                .HasColumnType("datetime")
                .HasColumnName("payment_date");
            entity.Property(e => e.ReceivedBy)
                .HasMaxLength(100)
                .HasColumnName("received_by");

            entity.HasOne(d => d.Installment).WithMany(p => p.InstallmentPayments)
                .HasForeignKey(d => d.InstallmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstallmentPayments_Installment");
        });

        modelBuilder.Entity<InventoryMovement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Inventor__3214EC073570C6B5");

            entity.ToTable("InventoryMovement");

            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.MovementDate).HasColumnType("datetime");
            entity.Property(e => e.MovementType).HasMaxLength(50);

            entity.HasOne(d => d.Product).WithMany(p => p.InventoryMovements)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__Inventory__Produ__2BFE89A6");

            entity.HasOne(d => d.User).WithMany(p => p.InventoryMovements)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Inventory__UserI__2CF2ADDF");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC079518838B");

            entity.ToTable("Notification");

            entity.Property(e => e.Body).HasMaxLength(300);
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OrderSta__3214EC07127BC918");

            entity.ToTable("OrderStatus");

            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Payment__3214EC07AAC49DDA");

            entity.ToTable("Payment");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Payments)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("FK__Payment__Payment__2DE6D218");

            entity.HasOne(d => d.SalesInvoice).WithMany(p => p.Payments)
                .HasForeignKey(d => d.SalesInvoiceId)
                .HasConstraintName("FK__Payment__SalesIn__2EDAF651");

            entity.HasOne(d => d.User).WithMany(p => p.Payments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Payment__UserId__2FCF1A8A");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PaymentM__3214EC071B617DE4");

            entity.ToTable("PaymentMethod");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Permissi__3214EC07E8151B1C");

            entity.ToTable("Permission");

            entity.HasIndex(e => e.Code, "UQ__Permissi__A25C5AA7F8755F3C").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Modulo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("General");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<PhoneStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__phone_st__3213E83F1BE83A8A");

            entity.ToTable("phone_status");

            entity.HasIndex(e => e.Code, "UQ__phone_st__357D4CF9620D8DE1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Product__3214EC078CBC41B3");

            entity.ToTable("Product");

            entity.HasIndex(e => e.Code, "UQ_Code").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.ProductDescription)
                .HasMaxLength(250)
                .HasColumnName("productDescription");
            entity.Property(e => e.SalePrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Brand).WithMany(p => p.Products)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK__Product__BrandId__30C33EC3");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Product__Categor__31B762FC");
        });

        modelBuilder.Entity<ProductUnit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ProductU__3214EC070E1600FD");

            entity.ToTable("ProductUnit");

            entity.HasIndex(e => e.Imei, "UQ_ProductUnit_IMEI").IsUnique();

            entity.Property(e => e.Colour)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COLOUR");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Imei)
                .HasMaxLength(50)
                .HasColumnName("IMEI");
            entity.Property(e => e.Imei2)
                .HasMaxLength(50)
                .HasColumnName("IMEI2");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("MODEL");
            entity.Property(e => e.SerialNumber).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Disponible");

            entity.HasOne(d => d.Product).WithMany(p => p.ProductUnits)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProductUn__Produ__32AB8735");

            entity.HasOne(d => d.PurchaseDetail).WithMany(p => p.ProductUnits)
                .HasForeignKey(d => d.PurchaseDetailId)
                .HasConstraintName("FK__ProductUn__Purch__339FAB6E");

            entity.HasOne(d => d.SalesDetail).WithMany(p => p.ProductUnits)
                .HasForeignKey(d => d.SalesDetailId)
                .HasConstraintName("FK__ProductUn__Sales__3493CFA7");
        });

        modelBuilder.Entity<PurchaseDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Purchase__3214EC078C53B2CF");

            entity.ToTable("PurchaseDetail");

            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TaxPercent).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseDetails)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__PurchaseD__Produ__3587F3E0");

            entity.HasOne(d => d.PurchaseInvoice).WithMany(p => p.PurchaseDetails)
                .HasForeignKey(d => d.PurchaseInvoiceId)
                .HasConstraintName("FK__PurchaseD__Purch__367C1819");
        });

        modelBuilder.Entity<PurchaseInvoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Purchase__3214EC07D58216E3");

            entity.ToTable("PurchaseInvoice");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.SubTotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SupplierNameCasual).HasMaxLength(50);
            entity.Property(e => e.Tax).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("FK__PurchaseI__Suppl__37703C52");
        });

        modelBuilder.Entity<RepairDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RepairDe__3214EC0766DD6512");

            entity.ToTable("RepairDetail");

            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.LaborCost).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PartCost).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairDetails)
                .HasForeignKey(d => d.RepairOrderId)
                .HasConstraintName("FK__RepairDet__Repai__3864608B");

            entity.HasOne(d => d.Service).WithMany(p => p.RepairDetails)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("FK__RepairDet__Servi__395884C4");
        });

        modelBuilder.Entity<RepairDraft>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RepairDr__3214EC070B729F07");

            entity.ToTable("RepairDraft");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Imei)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.Problem)
                .IsUnicode(false)
                .HasDefaultValue("");
            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<RepairOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RepairOr__3214EC0790DCF82B");

            entity.ToTable("RepairOrder");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Device).WithMany(p => p.RepairOrders)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("FK__RepairOrd__Devic__3A4CA8FD");

            entity.HasOne(d => d.Status).WithMany(p => p.RepairOrders)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK__RepairOrd__Statu__3B40CD36");

            entity.HasOne(d => d.Technician).WithMany(p => p.RepairOrders)
                .HasForeignKey(d => d.TechnicianId)
                .HasConstraintName("FK__RepairOrd__Techn__3C34F16F");
        });

        modelBuilder.Entity<RepairPhoto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RepairPh__3214EC0705CC14F2");

            entity.ToTable("RepairPhoto");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.FilePath).HasMaxLength(300);

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairPhotos)
                .HasForeignKey(d => d.RepairOrderId)
                .HasConstraintName("FK__RepairPho__Repai__3D2915A8");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Role__3214EC071EE0601F");

            entity.ToTable("Role");

            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.PermissionId }).HasName("PK__RolePerm__6400A1A86DB4DDC1");

            entity.ToTable("RolePermission");

            entity.Property(e => e.DateCreation)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Permission).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RolePermi__Permi__3E1D39E1");

            entity.HasOne(d => d.Role).WithMany(p => p.RolePermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RolePermi__RoleI__3F115E1A");
        });

        modelBuilder.Entity<SalesDetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SalesDet__3214EC07BC4058AA");

            entity.ToTable("SalesDetail");

            entity.Property(e => e.DiscountPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.TaxPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.SalesDetails)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__SalesDeta__Produ__40058253");

            entity.HasOne(d => d.SalesInvoice).WithMany(p => p.SalesDetails)
                .HasForeignKey(d => d.SalesInvoiceId)
                .HasConstraintName("FK__SalesDeta__Sales__40F9A68C");
        });

        modelBuilder.Entity<SalesInvoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SalesInv__3214EC07B9F8B8A4");

            entity.ToTable("SalesInvoice");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Discount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.InvoiceNumber).HasMaxLength(50);
            entity.Property(e => e.SubTotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Tax).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Customer).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__SalesInvo__Custo__41EDCAC5");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("FK__SalesInvo__Payme__42E1EEFE");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.RepairOrderId)
                .HasConstraintName("FK__SalesInvo__Repai__43D61337");
        });

        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__seller__3213E83F0CABE076");

            entity.ToTable("seller");

            entity.HasIndex(e => e.Dni, "UQ__seller__D87608A77541B752").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasColumnName("address");
            entity.Property(e => e.Company)
                .HasMaxLength(150)
                .HasColumnName("company");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Dni)
                .HasMaxLength(20)
                .HasColumnName("dni");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .HasColumnName("last_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Service__3214EC07D39B625D");

            entity.ToTable("Service");

            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Supplier__3214EC0730A7C6F9");

            entity.ToTable("Supplier");

            entity.Property(e => e.AccountNumber).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<Technician>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Technici__3214EC07FDD111DF");

            entity.ToTable("Technician");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__3214EC07F6B90C48");

            entity.ToTable("User");

            entity.HasIndex(e => e.Username, "UQ__User__536C85E472FC1567").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__User__RoleId__44CA3770");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
