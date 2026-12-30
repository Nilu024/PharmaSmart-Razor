using Microsoft.EntityFrameworkCore;
using PharmaSmart.Core.Entities;
namespace PharmaSmart.Infrastructure;

public class PharmaSmartDbContext(DbContextOptions<PharmaSmartDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<ActiveIngredient> ActiveIngredients => Set<ActiveIngredient>();
    public DbSet<MedicineIngredient> MedicineIngredients => Set<MedicineIngredient>();
    public DbSet<MedicineBatch> MedicineBatches => Set<MedicineBatch>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<MedicineUnit> MedicineUnits => Set<MedicineUnit>();
    public DbSet<FefoOverride> FefoOverrides => Set<FefoOverride>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptItem> GoodsReceiptItems => Set<GoodsReceiptItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
    public DbSet<RestrictedDrugRegisterEntry> RestrictedDrugRegister => Set<RestrictedDrugRegisterEntry>();
    public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();
    public DbSet<SalesReturnItem> SalesReturnItems => Set<SalesReturnItem>();
    public DbSet<PurchaseReturn> PurchaseReturns => Set<PurchaseReturn>();
    public DbSet<PurchaseReturnItem> PurchaseReturnItems => Set<PurchaseReturnItem>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ReorderSuggestion> ReorderSuggestions => Set<ReorderSuggestion>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<ExpiryAction> ExpiryActions => Set<ExpiryAction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.FullName).HasColumnName("full_name").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("varchar(150)").IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Password).HasColumnName("password").HasColumnType("varchar(255)").IsRequired();
            e.Property(x => x.Phone).HasColumnName("phone").HasColumnType("varchar(20)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(20)").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetime");
        });
        b.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.RoleName).HasColumnName("role_name").HasColumnType("varchar(50)").IsRequired();
            e.HasIndex(x => x.RoleName).IsUnique();
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("varchar(255)");
        });
        b.Entity<UserRole>(e =>
        {
            e.ToTable("user_roles");
            e.HasKey(x => new { x.UserId, x.RoleId });
            e.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.RoleId).HasColumnName("role_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<Category>(e =>
        {
            e.ToTable("categories");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CategoryName).HasColumnName("category_name").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("varchar(255)");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(20)").IsRequired();
        });
        b.Entity<Manufacturer>(e =>
        {
            e.ToTable("manufacturers");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ManufacturerName).HasColumnName("manufacturer_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.ContactNumber).HasColumnName("contact_number").HasColumnType("varchar(20)");
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("varchar(150)");
            e.Property(x => x.Address).HasColumnName("address").HasColumnType("text");
        });
        b.Entity<Medicine>(e =>
        {
            e.ToTable("medicines");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.MedicineName).HasColumnName("medicine_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.BrandName).HasColumnName("brand_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.CategoryId).HasColumnName("category_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ManufacturerId).HasColumnName("manufacturer_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Manufacturer).WithMany().HasForeignKey(x => x.ManufacturerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.DosageForm).HasColumnName("dosage_form").HasColumnType("varchar(50)").IsRequired();
            e.Property(x => x.Strength).HasColumnName("strength").HasColumnType("varchar(50)").IsRequired();
            e.Property(x => x.PrescriptionCategory).HasColumnName("prescription_category").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.HsnCode).HasColumnName("hsn_code").HasColumnType("varchar(20)").IsRequired();
            e.Property(x => x.GstRate).HasColumnName("gst_rate").HasColumnType("decimal(5,2)").IsRequired();
            e.Property(x => x.PackSize).HasColumnName("pack_size").HasColumnType("int").IsRequired();
            e.Property(x => x.ReorderLevel).HasColumnName("reorder_level").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(20)").IsRequired();
        });
        b.Entity<ActiveIngredient>(e =>
        {
            e.ToTable("active_ingredients");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.IngredientName).HasColumnName("ingredient_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.StandardName).HasColumnName("standard_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
        });
        b.Entity<MedicineIngredient>(e =>
        {
            e.ToTable("medicine_ingredients");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.IngredientId).HasColumnName("ingredient_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Ingredient).WithMany().HasForeignKey(x => x.IngredientId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.StrengthValue).HasColumnName("strength_value").HasColumnType("decimal(10,3)").IsRequired();
            e.Property(x => x.StrengthUnit).HasColumnName("strength_unit").HasColumnType("varchar(30)").IsRequired();
        });
        b.Entity<MedicineBatch>(e =>
        {
            e.ToTable("medicine_batches");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BatchNumber).HasColumnName("batch_number").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.ManufacturingDate).HasColumnName("manufacturing_date").HasColumnType("date");
            e.Property(x => x.ExpiryDate).HasColumnName("expiry_date").HasColumnType("date").IsRequired();
            e.Property(x => x.PurchasePrice).HasColumnName("purchase_price").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Mrp).HasColumnName("mrp").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.SellingPrice).HasColumnName("selling_price").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.AvailableQuantity).HasColumnName("available_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.ReservedQuantity).HasColumnName("reserved_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.Version).HasColumnName("version").HasColumnType("bigint").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.Version).IsConcurrencyToken();
            e.HasIndex(x => new { x.MedicineId, x.BatchNumber }).IsUnique();
            e.HasIndex(x => new { x.MedicineId, x.ExpiryDate, x.Id });
            e.ToTable(t => t.HasCheckConstraint("ck_batch_qty", "available_quantity >= 0 AND reserved_quantity >= 0"));
        });
        b.Entity<StockMovement>(e =>
        {
            e.ToTable("stock_movements");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.BatchId).HasColumnName("batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.MovementType).HasColumnName("movement_type").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.Quantity).HasColumnName("quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.ReferenceType).HasColumnName("reference_type").HasColumnType("varchar(50)");
            e.Property(x => x.ReferenceId).HasColumnName("reference_id").HasColumnType("bigint");
            e.Property(x => x.PreviousQuantity).HasColumnName("previous_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.NewQuantity).HasColumnName("new_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.PerformedBy).HasColumnName("performed_by").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.PerformedByUser).WithMany().HasForeignKey(x => x.PerformedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("text");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<MedicineUnit>(e =>
        {
            e.ToTable("medicine_units");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.UnitName).HasColumnName("unit_name").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.UnitsPerBaseUnit).HasColumnName("units_per_base_unit").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.IsBaseUnit).HasColumnName("is_base_unit").HasColumnType("tinyint(1)").IsRequired();
        });
        b.Entity<FefoOverride>(e =>
        {
            e.ToTable("fefo_overrides");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SaleItemId).HasColumnName("sale_item_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.SaleItem).WithMany().HasForeignKey(x => x.SaleItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SuggestedBatchId).HasColumnName("suggested_batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.SuggestedBatch).WithMany().HasForeignKey(x => x.SuggestedBatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ActualBatchId).HasColumnName("actual_batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.ActualBatch).WithMany().HasForeignKey(x => x.ActualBatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("text").IsRequired();
            e.Property(x => x.ApprovedBy).HasColumnName("approved_by").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.ApprovedByUser).WithMany().HasForeignKey(x => x.ApprovedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<Supplier>(e =>
        {
            e.ToTable("suppliers");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SupplierName).HasColumnName("supplier_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.ContactPerson).HasColumnName("contact_person").HasColumnType("varchar(100)");
            e.Property(x => x.Phone).HasColumnName("phone").HasColumnType("varchar(20)");
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("varchar(150)");
            e.Property(x => x.GstNumber).HasColumnName("gst_number").HasColumnType("varchar(30)");
            e.Property(x => x.Address).HasColumnName("address").HasColumnType("text");
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(20)").IsRequired();
        });
        b.Entity<PurchaseOrder>(e =>
        {
            e.ToTable("purchase_orders");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.OrderNumber).HasColumnName("order_number").HasColumnType("varchar(50)").IsRequired();
            e.HasIndex(x => x.OrderNumber).IsUnique();
            e.Property(x => x.SupplierId).HasColumnName("supplier_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.OrderDate).HasColumnName("order_date").HasColumnType("date").IsRequired();
            e.Property(x => x.ExpectedDeliveryDate).HasColumnName("expected_delivery_date").HasColumnType("date");
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.CreatedBy).HasColumnName("created_by").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<PurchaseOrderItem>(e =>
        {
            e.ToTable("purchase_order_items");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PurchaseOrderId).HasColumnName("purchase_order_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.PurchaseOrder).WithMany().HasForeignKey(x => x.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.OrderedQuantity).HasColumnName("ordered_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.UnitPurchasePrice).HasColumnName("unit_purchase_price").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.ExpectedMrp).HasColumnName("expected_mrp").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.TaxRate).HasColumnName("tax_rate").HasColumnType("decimal(5,2)").IsRequired();
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(12,2)").IsRequired();
        });
        b.Entity<GoodsReceipt>(e =>
        {
            e.ToTable("goods_receipts");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ReceiptNumber).HasColumnName("receipt_number").HasColumnType("varchar(50)").IsRequired();
            e.HasIndex(x => x.ReceiptNumber).IsUnique();
            e.Property(x => x.PurchaseOrderId).HasColumnName("purchase_order_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.PurchaseOrder).WithMany().HasForeignKey(x => x.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SupplierInvoiceNumber).HasColumnName("supplier_invoice_number").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.ReceivedDate).HasColumnName("received_date").HasColumnType("date").IsRequired();
            e.Property(x => x.ReceivedBy).HasColumnName("received_by").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.ReceivedByUser).WithMany().HasForeignKey(x => x.ReceivedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.TotalReceivedValue).HasColumnName("total_received_value").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(30)").IsRequired();
        });
        b.Entity<GoodsReceiptItem>(e =>
        {
            e.ToTable("goods_receipt_items");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.GoodsReceiptId).HasColumnName("goods_receipt_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.GoodsReceipt).WithMany().HasForeignKey(x => x.GoodsReceiptId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PurchaseOrderItemId).HasColumnName("purchase_order_item_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.PurchaseOrderItem).WithMany().HasForeignKey(x => x.PurchaseOrderItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BatchNumber).HasColumnName("batch_number").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.ManufacturingDate).HasColumnName("manufacturing_date").HasColumnType("date");
            e.Property(x => x.ExpiryDate).HasColumnName("expiry_date").HasColumnType("date").IsRequired();
            e.Property(x => x.ReceivedQuantity).HasColumnName("received_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.AcceptedQuantity).HasColumnName("accepted_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.RejectedQuantity).HasColumnName("rejected_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.PurchasePrice).HasColumnName("purchase_price").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Mrp).HasColumnName("mrp").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.BatchId).HasColumnName("batch_id").HasColumnType("bigint");
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<Customer>(e =>
        {
            e.ToTable("customers");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.CustomerName).HasColumnName("customer_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.Phone).HasColumnName("phone").HasColumnType("varchar(20)");
            e.Property(x => x.Email).HasColumnName("email").HasColumnType("varchar(150)");
            e.Property(x => x.Address).HasColumnName("address").HasColumnType("text");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<Sale>(e =>
        {
            e.ToTable("sales");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.InvoiceNumber).HasColumnName("invoice_number").HasColumnType("varchar(50)").IsRequired();
            e.HasIndex(x => x.InvoiceNumber).IsUnique();
            e.Property(x => x.CustomerId).HasColumnName("customer_id").HasColumnType("bigint");
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.CashierId).HasColumnName("cashier_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Cashier).WithMany().HasForeignKey(x => x.CashierId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SaleDate).HasColumnName("sale_date").HasColumnType("datetime").IsRequired();
            e.Property(x => x.Subtotal).HasColumnName("subtotal").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.DiscountAmount).HasColumnName("discount_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.TaxAmount).HasColumnName("tax_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.GrandTotal).HasColumnName("grand_total").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.PaymentStatus).HasColumnName("payment_status").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.SaleStatus).HasColumnName("sale_status").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.IdempotencyKey).HasColumnName("idempotency_key").HasColumnType("varchar(100)").IsRequired();
            e.HasIndex(x => x.IdempotencyKey).IsUnique();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<SaleItem>(e =>
        {
            e.ToTable("sale_items");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SaleId).HasColumnName("sale_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Sale).WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BatchId).HasColumnName("batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.UnitSold).HasColumnName("unit_sold").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.Quantity).HasColumnName("quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.BaseQuantity).HasColumnName("base_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.UnitPrice).HasColumnName("unit_price").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.DiscountAmount).HasColumnName("discount_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.TaxRate).HasColumnName("tax_rate").HasColumnType("decimal(5,2)").IsRequired();
            e.Property(x => x.HsnCode).HasColumnName("hsn_code").HasColumnType("varchar(20)").IsRequired();
            e.Property(x => x.CgstAmount).HasColumnName("cgst_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.SgstAmount).HasColumnName("sgst_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.IgstAmount).HasColumnName("igst_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(12,2)").IsRequired();
        });
        b.Entity<Payment>(e =>
        {
            e.ToTable("payments");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SaleId).HasColumnName("sale_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Sale).WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PaymentMethod).HasColumnName("payment_method").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.Amount).HasColumnName("amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.TransactionReference).HasColumnName("transaction_reference").HasColumnType("varchar(100)");
            e.Property(x => x.PaymentDate).HasColumnName("payment_date").HasColumnType("datetime").IsRequired();
            e.Property(x => x.PaymentStatus).HasColumnName("payment_status").HasColumnType("varchar(30)").IsRequired();
        });
        b.Entity<Prescription>(e =>
        {
            e.ToTable("prescriptions");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PrescriptionNumber).HasColumnName("prescription_number").HasColumnType("varchar(50)").IsRequired();
            e.Property(x => x.CustomerId).HasColumnName("customer_id").HasColumnType("bigint");
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.DoctorName).HasColumnName("doctor_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.DoctorRegistrationNumber).HasColumnName("doctor_registration_number").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.PrescriptionDate).HasColumnName("prescription_date").HasColumnType("date").IsRequired();
            e.Property(x => x.DocumentPath).HasColumnName("document_path").HasColumnType("varchar(500)");
            e.Property(x => x.VerifiedBy).HasColumnName("verified_by").HasColumnType("bigint");
            e.HasOne(x => x.VerifiedByUser).WithMany().HasForeignKey(x => x.VerifiedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<PrescriptionItem>(e =>
        {
            e.ToTable("prescription_items");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PrescriptionId).HasColumnName("prescription_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Prescription).WithMany().HasForeignKey(x => x.PrescriptionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PrescribedQuantity).HasColumnName("prescribed_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.DosageInstructions).HasColumnName("dosage_instructions").HasColumnType("text").IsRequired();
            e.Property(x => x.Duration).HasColumnName("duration").HasColumnType("varchar(50)").IsRequired();
        });
        b.Entity<RestrictedDrugRegisterEntry>(e =>
        {
            e.ToTable("restricted_drug_register");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SaleId).HasColumnName("sale_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Sale).WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SaleItemId).HasColumnName("sale_item_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.SaleItem).WithMany().HasForeignKey(x => x.SaleItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PrescriptionId).HasColumnName("prescription_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Prescription).WithMany().HasForeignKey(x => x.PrescriptionId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BatchId).HasColumnName("batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PatientName).HasColumnName("patient_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.PrescriberName).HasColumnName("prescriber_name").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.PrescriberRegistrationNo).HasColumnName("prescriber_registration_no").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.QuantityDispensed).HasColumnName("quantity_dispensed").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.DispensedBy).HasColumnName("dispensed_by").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.DispensedByUser).WithMany().HasForeignKey(x => x.DispensedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.DispensedAt).HasColumnName("dispensed_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<SalesReturn>(e =>
        {
            e.ToTable("sales_returns");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ReturnNumber).HasColumnName("return_number").HasColumnType("varchar(50)").IsRequired();
            e.HasIndex(x => x.ReturnNumber).IsUnique();
            e.Property(x => x.SaleId).HasColumnName("sale_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Sale).WithMany().HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReturnedBy).HasColumnName("returned_by").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.ReturnedByUser).WithMany().HasForeignKey(x => x.ReturnedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReturnDate).HasColumnName("return_date").HasColumnType("datetime").IsRequired();
            e.Property(x => x.TotalRefund).HasColumnName("total_refund").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("text").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(30)").IsRequired();
        });
        b.Entity<SalesReturnItem>(e =>
        {
            e.ToTable("sales_return_items");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SalesReturnId).HasColumnName("sales_return_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.SalesReturn).WithMany().HasForeignKey(x => x.SalesReturnId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SaleItemId).HasColumnName("sale_item_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.SaleItem).WithMany().HasForeignKey(x => x.SaleItemId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BatchId).HasColumnName("batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReturnQuantity).HasColumnName("return_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.Condition).HasColumnName("condition").HasColumnType("varchar(50)").IsRequired();
            e.Property(x => x.RestockQuantity).HasColumnName("restock_quantity").HasColumnType("decimal(12,3)").IsRequired();
        });
        b.Entity<PurchaseReturn>(e =>
        {
            e.ToTable("purchase_returns");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SupplierId).HasColumnName("supplier_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.PurchaseOrderId).HasColumnName("purchase_order_id").HasColumnType("bigint");
            e.HasOne(x => x.PurchaseOrder).WithMany().HasForeignKey(x => x.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReturnNumber).HasColumnName("return_number").HasColumnType("varchar(50)").IsRequired();
            e.Property(x => x.ReturnDate).HasColumnName("return_date").HasColumnType("date").IsRequired();
            e.Property(x => x.Reason).HasColumnName("reason").HasColumnType("text").IsRequired();
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(30)").IsRequired();
        });
        b.Entity<PurchaseReturnItem>(e =>
        {
            e.ToTable("purchase_return_items");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.PurchaseReturnId).HasColumnName("purchase_return_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.PurchaseReturn).WithMany().HasForeignKey(x => x.PurchaseReturnId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.BatchId).HasColumnName("batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Quantity).HasColumnName("quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.UnitPrice).HasColumnName("unit_price").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(12,2)").IsRequired();
        });
        b.Entity<Notification>(e =>
        {
            e.ToTable("notifications");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Title).HasColumnName("title").HasColumnType("varchar(150)").IsRequired();
            e.Property(x => x.Message).HasColumnName("message").HasColumnType("text").IsRequired();
            e.Property(x => x.NotificationType).HasColumnName("notification_type").HasColumnType("varchar(50)").IsRequired();
            e.Property(x => x.RecipientId).HasColumnName("recipient_id").HasColumnType("bigint");
            e.HasOne(x => x.Recipient).WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ReferenceType).HasColumnName("reference_type").HasColumnType("varchar(50)");
            e.Property(x => x.ReferenceId).HasColumnName("reference_id").HasColumnType("bigint");
            e.Property(x => x.IsRead).HasColumnName("is_read").HasColumnType("tinyint(1)").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<ReorderSuggestion>(e =>
        {
            e.ToTable("reorder_suggestions");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.MedicineId).HasColumnName("medicine_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Medicine).WithMany().HasForeignKey(x => x.MedicineId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.SuggestedQuantity).HasColumnName("suggested_quantity").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.CurrentStock).HasColumnName("current_stock").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.AverageDailySales).HasColumnName("average_daily_sales").HasColumnType("decimal(12,3)").IsRequired();
            e.Property(x => x.LeadTimeDays).HasColumnName("lead_time_days").HasColumnType("int").IsRequired();
            e.Property(x => x.SuggestedSupplierId).HasColumnName("suggested_supplier_id").HasColumnType("bigint");
            e.HasOne(x => x.SuggestedSupplier).WithMany().HasForeignKey(x => x.SuggestedSupplierId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.GeneratedAt).HasColumnName("generated_at").HasColumnType("datetime").IsRequired();
            e.Property(x => x.ReviewedBy).HasColumnName("reviewed_by").HasColumnType("bigint");
            e.HasOne(x => x.ReviewedByUser).WithMany().HasForeignKey(x => x.ReviewedBy).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<AuditLog>(e =>
        {
            e.ToTable("audit_logs");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("bigint");
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Action).HasColumnName("action").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.EntityName).HasColumnName("entity_name").HasColumnType("varchar(100)").IsRequired();
            e.Property(x => x.EntityId).HasColumnName("entity_id").HasColumnType("bigint");
            e.Property(x => x.OldValues).HasColumnName("old_values").HasColumnType("json");
            e.Property(x => x.NewValues).HasColumnName("new_values").HasColumnType("json");
            e.Property(x => x.IpAddress).HasColumnName("ip_address").HasColumnType("varchar(50)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<SystemSetting>(e =>
        {
            e.ToTable("system_settings");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.SettingKey).HasColumnName("setting_key").HasColumnType("varchar(100)").IsRequired();
            e.HasIndex(x => x.SettingKey).IsUnique();
            e.Property(x => x.SettingValue).HasColumnName("setting_value").HasColumnType("text").IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasColumnType("varchar(255)");
            e.Property(x => x.UpdatedBy).HasColumnName("updated_by").HasColumnType("bigint");
            e.HasOne(x => x.UpdatedByUser).WithMany().HasForeignKey(x => x.UpdatedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("datetime").IsRequired();
        });
        b.Entity<ExpiryAction>(e =>
        {
            e.ToTable("expiry_actions");
            e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.BatchId).HasColumnName("batch_id").HasColumnType("bigint").IsRequired();
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.ActionType).HasColumnName("action_type").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.ValueAtRisk).HasColumnName("value_at_risk").HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasColumnType("varchar(30)").IsRequired();
            e.Property(x => x.DecidedBy).HasColumnName("decided_by").HasColumnType("bigint");
            e.HasOne(x => x.DecidedByUser).WithMany().HasForeignKey(x => x.DecidedBy).OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.DecisionDate).HasColumnName("decision_date").HasColumnType("datetime");
            e.Property(x => x.Remarks).HasColumnName("remarks").HasColumnType("text");
        });
    }

    public override int SaveChanges(bool accept) { GuardAudit(); return base.SaveChanges(accept); }
    public override Task<int> SaveChangesAsync(bool accept, CancellationToken ct = default)
    { GuardAudit(); return base.SaveChangesAsync(accept, ct); }

    private void GuardAudit()
    {
        if (ChangeTracker.Entries<AuditLog>().Any(x => x.State is EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Audit records are append-only.");
    }
}
