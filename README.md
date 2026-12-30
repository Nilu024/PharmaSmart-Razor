# PharmaSmart (.NET 10): partial build, NOT the complete project

NOT compiled or run.

## Included
33-table EF Core model, login/logout with four roles, small dashboard, FEFO, unit and GST rules (not yet wired to billing), audit triggers.

## Not included
Screens and workflows for medicines, inventory, suppliers, purchases, billing, expiry, prescriptions, compliance, generics, reports, notifications, returns and user management; audit writing; email; background jobs; PDF/Excel; sample data; tests.

## Run (.NET 10 SDK, MySQL 8.4)
    dotnet tool install --global dotnet-ef
    dotnet ef migrations add InitialCreate -p src/PharmaSmart.Infrastructure -s src/PharmaSmart.Web
Set environment variables ConnectionStrings__Default (server=localhost;database=pharmasmart;user=...;password=...), ADMIN_EMAIL, ADMIN_PASSWORD (10+ characters with upper, lower, digit and symbol), then:

    dotnet run --project src/PharmaSmart.Web
Then apply database/audit_triggers.sql.

## Assumptions to confirm
- Provider: Microting fork of Pomelo.
- All foreign keys use Restrict on delete.
- Added from the design notes and prompt: unique (medicine_id, batch_number), FEFO index, non-negative stock check.
- The design rarely states nullability. Nullable here: users.phone, users.updated_at, roles.description, categories.description, manufacturers.contact_number, manufacturers.email, manufacturers.address, active_ingredients.description, medicine_batches.manufacturing_date, stock_movements.reference_type, stock_movements.reference_id, stock_movements.reason, suppliers.contact_person, suppliers.phone, suppliers.email, suppliers.gst_number, suppliers.address, purchase_orders.expected_delivery_date, goods_receipt_items.manufacturing_date, goods_receipt_items.batch_id, customers.phone, customers.email, customers.address, sales.customer_id, payments.transaction_reference, prescriptions.customer_id, prescriptions.document_path, prescriptions.verified_by, purchase_returns.purchase_order_id, notifications.recipient_id, notifications.reference_type, notifications.reference_id, reorder_suggestions.suggested_supplier_id, reorder_suggestions.reviewed_by, audit_logs.user_id, audit_logs.entity_id, audit_logs.old_values, audit_logs.new_values, audit_logs.ip_address, system_settings.description, system_settings.updated_by, expiry_actions.decided_by, expiry_actions.decision_date, expiry_actions.remarks
- Identity uses a custom store, so users/roles columns are unchanged (PBKDF2 hashes; no account lockout, login is rate limited).

$env:ConnectionStrings__Default="server=localhost;database=pharmasmart_razor;user=root;password=Qwerty@246"
$env:ADMIN_EMAIL="admin@pharmasmart.local"
$env:ADMIN_PASSWORD="Pharmasmart#1234"
$env:ASPNETCORE_ENVIRONMENT="Development"

dotnet build src/PharmaSmart.Web
dotnet run --project src/PharmaSmart.Web --urls http://localhost:5000# PharmaSmart-Razor
