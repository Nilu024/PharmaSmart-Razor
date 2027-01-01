namespace PharmaSmart.Core.Entities;

public class User
{
    public long Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string? Phone { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class Role
{
    public long Id { get; set; }
    public string RoleName { get; set; } = "";
    public string? Description { get; set; }
}

public class UserRole
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long RoleId { get; set; }
    public Role Role { get; set; } = null!;
}

public class Category
{
    public long Id { get; set; }
    public string CategoryName { get; set; } = "";
    public string? Description { get; set; }
    public string Status { get; set; } = "";
}

public class Manufacturer
{
    public long Id { get; set; }
    public string ManufacturerName { get; set; } = "";
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}

public class Medicine
{
    public long Id { get; set; }
    public string MedicineName { get; set; } = "";
    public string BrandName { get; set; } = "";
    public long CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public long ManufacturerId { get; set; }
    public Manufacturer Manufacturer { get; set; } = null!;
    public string DosageForm { get; set; } = "";
    public string Strength { get; set; } = "";
    public string PrescriptionCategory { get; set; } = "";
    public string HsnCode { get; set; } = "";
    public decimal GstRate { get; set; }
    public int PackSize { get; set; }
    public decimal ReorderLevel { get; set; }
    public string Status { get; set; } = "";
}

public class ActiveIngredient
{
    public long Id { get; set; }
    public string IngredientName { get; set; } = "";
    public string StandardName { get; set; } = "";
    public string? Description { get; set; }
}

public class MedicineIngredient
{
    public long Id { get; set; }
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public long IngredientId { get; set; }
    public ActiveIngredient Ingredient { get; set; } = null!;
    public decimal StrengthValue { get; set; }
    public string StrengthUnit { get; set; } = "";
}

public class MedicineBatch
{
    public long Id { get; set; }
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public string BatchNumber { get; set; } = "";
    public DateOnly? ManufacturingDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal Mrp { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal AvailableQuantity { get; set; }
    public decimal ReservedQuantity { get; set; }
    public long Version { get; set; }
    public string Status { get; set; } = "";
}

public class StockMovement
{
    public long Id { get; set; }
    public long BatchId { get; set; }
    public MedicineBatch Batch { get; set; } = null!;
    public string MovementType { get; set; } = "";
    public decimal Quantity { get; set; }
    public string? ReferenceType { get; set; }
    public long? ReferenceId { get; set; }
    public decimal PreviousQuantity { get; set; }
    public decimal NewQuantity { get; set; }
    public long PerformedBy { get; set; }
    public User PerformedByUser { get; set; } = null!;
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MedicineUnit
{
    public long Id { get; set; }
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public string UnitName { get; set; } = "";
    public decimal UnitsPerBaseUnit { get; set; }
    public bool IsBaseUnit { get; set; }
}

public class FefoOverride
{
    public long Id { get; set; }
    public long SaleItemId { get; set; }
    public SaleItem SaleItem { get; set; } = null!;
    public long SuggestedBatchId { get; set; }
    public MedicineBatch SuggestedBatch { get; set; } = null!;
    public long ActualBatchId { get; set; }
    public MedicineBatch ActualBatch { get; set; } = null!;
    public string Reason { get; set; } = "";
    public long ApprovedBy { get; set; }
    public User ApprovedByUser { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public class Supplier
{
    public long Id { get; set; }
    public string SupplierName { get; set; } = "";
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? GstNumber { get; set; }
    public string? Address { get; set; }
    public string Status { get; set; } = "";
}

public class PurchaseOrder
{
    public long Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public long SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public DateOnly OrderDate { get; set; }
    public DateOnly? ExpectedDeliveryDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "";
    public long CreatedBy { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}

public class PurchaseOrderItem
{
    public long Id { get; set; }
    public long PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public decimal OrderedQuantity { get; set; }
    public decimal UnitPurchasePrice { get; set; }
    public decimal ExpectedMrp { get; set; }
    public decimal TaxRate { get; set; }
    public decimal TotalAmount { get; set; }
}

public class GoodsReceipt
{
    public long Id { get; set; }
    public string ReceiptNumber { get; set; } = "";
    public long PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public string SupplierInvoiceNumber { get; set; } = "";
    public DateOnly ReceivedDate { get; set; }
    public long ReceivedBy { get; set; }
    public User ReceivedByUser { get; set; } = null!;
    public decimal TotalReceivedValue { get; set; }
    public string Status { get; set; } = "";
}

public class GoodsReceiptItem
{
    public long Id { get; set; }
    public long GoodsReceiptId { get; set; }
    public GoodsReceipt GoodsReceipt { get; set; } = null!;
    public long PurchaseOrderItemId { get; set; }
    public PurchaseOrderItem PurchaseOrderItem { get; set; } = null!;
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public string BatchNumber { get; set; } = "";
    public DateOnly? ManufacturingDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public decimal RejectedQuantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal Mrp { get; set; }
    public long? BatchId { get; set; }
    public MedicineBatch? Batch { get; set; }
}

public class Customer
{
    public long Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Sale
{
    public long Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public long? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public long CashierId { get; set; }
    public User Cashier { get; set; } = null!;
    public DateTime SaleDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string PaymentStatus { get; set; } = "";
    public string SaleStatus { get; set; } = "";
    public string IdempotencyKey { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class SaleItem
{
    public long Id { get; set; }
    public long SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public long BatchId { get; set; }
    public MedicineBatch Batch { get; set; } = null!;
    public string UnitSold { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal BaseQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxRate { get; set; }
    public string HsnCode { get; set; } = "";
    public decimal CgstAmount { get; set; }
    public decimal SgstAmount { get; set; }
    public decimal IgstAmount { get; set; }
    public decimal TotalAmount { get; set; }
}

public class Payment
{
    public long Id { get; set; }
    public long SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public string PaymentMethod { get; set; } = "";
    public decimal Amount { get; set; }
    public string? TransactionReference { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentStatus { get; set; } = "";
}

public class Prescription
{
    public long Id { get; set; }
    public string PrescriptionNumber { get; set; } = "";
    public long? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string DoctorName { get; set; } = "";
    public string DoctorRegistrationNumber { get; set; } = "";
    public DateOnly PrescriptionDate { get; set; }
    public string? DocumentPath { get; set; }
    public long? VerifiedBy { get; set; }
    public User? VerifiedByUser { get; set; }
    public string VerificationStatus { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class PrescriptionItem
{
    public long Id { get; set; }
    public long PrescriptionId { get; set; }
    public Prescription Prescription { get; set; } = null!;
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public decimal PrescribedQuantity { get; set; }
    public string DosageInstructions { get; set; } = "";
    public string Duration { get; set; } = "";
}

public class RestrictedDrugRegisterEntry
{
    public long Id { get; set; }
    public long SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public long SaleItemId { get; set; }
    public SaleItem SaleItem { get; set; } = null!;
    public long PrescriptionId { get; set; }
    public Prescription Prescription { get; set; } = null!;
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public long BatchId { get; set; }
    public MedicineBatch Batch { get; set; } = null!;
    public string PatientName { get; set; } = "";
    public string PrescriberName { get; set; } = "";
    public string PrescriberRegistrationNo { get; set; } = "";
    public decimal QuantityDispensed { get; set; }
    public long DispensedBy { get; set; }
    public User DispensedByUser { get; set; } = null!;
    public DateTime DispensedAt { get; set; }
}

public class SalesReturn
{
    public long Id { get; set; }
    public string ReturnNumber { get; set; } = "";
    public long SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public long ReturnedBy { get; set; }
    public User ReturnedByUser { get; set; } = null!;
    public DateTime ReturnDate { get; set; }
    public decimal TotalRefund { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "";
}

public class SalesReturnItem
{
    public long Id { get; set; }
    public long SalesReturnId { get; set; }
    public SalesReturn SalesReturn { get; set; } = null!;
    public long SaleItemId { get; set; }
    public SaleItem SaleItem { get; set; } = null!;
    public long BatchId { get; set; }
    public MedicineBatch Batch { get; set; } = null!;
    public decimal ReturnQuantity { get; set; }
    public string Condition { get; set; } = "";
    public decimal RestockQuantity { get; set; }
}

public class PurchaseReturn
{
    public long Id { get; set; }
    public long SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public long? PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }
    public string ReturnNumber { get; set; } = "";
    public DateOnly ReturnDate { get; set; }
    public string Reason { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "";
}

public class PurchaseReturnItem
{
    public long Id { get; set; }
    public long PurchaseReturnId { get; set; }
    public PurchaseReturn PurchaseReturn { get; set; } = null!;
    public long BatchId { get; set; }
    public MedicineBatch Batch { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
}

public class Notification
{
    public long Id { get; set; }
    public string Title { get; set; } = "";
    public string Message { get; set; } = "";
    public string NotificationType { get; set; } = "";
    public long? RecipientId { get; set; }
    public User? Recipient { get; set; }
    public string? ReferenceType { get; set; }
    public long? ReferenceId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReorderSuggestion
{
    public long Id { get; set; }
    public long MedicineId { get; set; }
    public Medicine Medicine { get; set; } = null!;
    public decimal SuggestedQuantity { get; set; }
    public decimal CurrentStock { get; set; }
    public decimal AverageDailySales { get; set; }
    public int LeadTimeDays { get; set; }
    public long? SuggestedSupplierId { get; set; }
    public Supplier? SuggestedSupplier { get; set; }
    public string Status { get; set; } = "";
    public DateTime GeneratedAt { get; set; }
    public long? ReviewedBy { get; set; }
    public User? ReviewedByUser { get; set; }
}

public class AuditLog
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public User? User { get; set; }
    public string Action { get; set; } = "";
    public string EntityName { get; set; } = "";
    public long? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SystemSetting
{
    public long Id { get; set; }
    public string SettingKey { get; set; } = "";
    public string SettingValue { get; set; } = "";
    public string? Description { get; set; }
    public long? UpdatedBy { get; set; }
    public User? UpdatedByUser { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class ExpiryAction
{
    public long Id { get; set; }
    public long BatchId { get; set; }
    public MedicineBatch Batch { get; set; } = null!;
    public string ActionType { get; set; } = "";
    public decimal ValueAtRisk { get; set; }
    public string Status { get; set; } = "";
    public long? DecidedBy { get; set; }
    public User? DecidedByUser { get; set; }
    public DateTime? DecisionDate { get; set; }
    public string? Remarks { get; set; }
}
