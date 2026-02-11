using System.Diagnostics.CodeAnalysis;

namespace ApgarCodeScoringTool.UnitTest.TestData;

[ExcludeFromCodeCoverage]
public static class CodeSamples
{
    // Effective code lines < 200
    public const string ShortSizedCode = """

                                     using System;
                                     using System.Collections.Generic;

                                     namespace CodeAnalyzerTest
                                     {
                                         // This is a single line comment - should be ignored
                                         
                                         /* This is a multi-line comment
                                            It spans multiple lines
                                            All of these should be ignored */
                                         
                                         /// <summary>
                                         /// XML Documentation comment
                                         /// Also should be ignored
                                         /// </summary>
                                         public class TestClass
                                         {
                                             private int _counter;
                                             private string _name;
                                             private List<string> _items;
                                             
                                             // Constructor comment
                                             public TestClass(string name)
                                             {
                                                 _name = name;
                                                 _items = new List<string>();
                                             }
                                             
                                             /// <summary>
                                             /// Adds an item to the list
                                             /// </summary>
                                             public void AddItem(string item)
                                             {
                                                 // Validate input
                                                 if (string.IsNullOrEmpty(item))
                                                 {
                                                     throw new ArgumentException("Item cannot be empty");
                                                 }
                                                 
                                                 _items.Add(item); // Inline comment - line still counts
                                                 _counter++;
                                             }
                                             
                                             /* Another multi-line comment
                                                explaining the next method */
                                             public int GetCount()
                                             {
                                                 return _counter;
                                             }
                                             
                                             public void ProcessItems()
                                             {
                                                 foreach (var item in _items)
                                                 {
                                                     Console.WriteLine(item);
                                                 }
                                                 
                                                 // Empty lines above and below
                                                 
                                                 
                                                 if (_counter > 10)
                                                 {
                                                     Console.WriteLine("Many items");
                                                 }
                                             }
                                         }
                                         
                                         // End of file comment
                                     }
                                     """;

    // Effective code lines < 500 & > 200
    public const string MediumSizedCode = """

                                   using System;
                                   using System.Collections.Generic;
                                   using System.Linq;
                                   using System.Text;

                                   namespace CodeAnalyzerTest
                                   {
                                       public class LargeInventoryManagementSystem
                                       {
                                           private Dictionary<int, Product> _products;
                                           private Dictionary<int, Supplier> _suppliers;
                                           private List<PurchaseOrder> _purchaseOrders;
                                           private List<StockMovement> _stockMovements;
                                           private List<Warehouse> _warehouses;
                                           private decimal _totalInventoryValue;
                                           private int _productCounter;
                                           private int _supplierCounter;
                                           private int _purchaseOrderCounter;
                                           
                                           public LargeInventoryManagementSystem()
                                           {
                                               _products = new Dictionary<int, Product>();
                                               _suppliers = new Dictionary<int, Supplier>();
                                               _purchaseOrders = new List<PurchaseOrder>();
                                               _stockMovements = new List<StockMovement>();
                                               _warehouses = new List<Warehouse>();
                                               _totalInventoryValue = 0;
                                               _productCounter = 0;
                                               _supplierCounter = 0;
                                               _purchaseOrderCounter = 0;
                                           }
                                           
                                           public void AddProduct(string name, string sku, decimal price, int minStock, int maxStock)
                                           {
                                               if (string.IsNullOrEmpty(name))
                                                   throw new ArgumentException("Name required");
                                               if (string.IsNullOrEmpty(sku))
                                                   throw new ArgumentException("SKU required");
                                               if (price < 0)
                                                   throw new ArgumentException("Price cannot be negative");
                                               if (minStock < 0)
                                                   throw new ArgumentException("Min stock cannot be negative");
                                               if (maxStock < minStock)
                                                   throw new ArgumentException("Max stock must be greater than min stock");
                                               var product = new Product
                                               {
                                                   Id = ++_productCounter,
                                                   Name = name,
                                                   SKU = sku,
                                                   Price = price,
                                                   MinimumStock = minStock,
                                                   MaximumStock = maxStock,
                                                   CurrentStock = 0,
                                                   ReorderPoint = minStock + ((maxStock - minStock) / 2)
                                               };
                                               _products.Add(product.Id, product);
                                           }
                                           
                                           public void UpdateProduct(int productId, string name, decimal price)
                                           {
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               if (string.IsNullOrEmpty(name))
                                                   throw new ArgumentException("Name required");
                                               if (price < 0)
                                                   throw new ArgumentException("Price cannot be negative");
                                               var product = _products[productId];
                                               product.Name = name;
                                               product.Price = price;
                                               product.LastModified = DateTime.Now;
                                           }
                                           
                                           public void DeleteProduct(int productId)
                                           {
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               var product = _products[productId];
                                               if (product.CurrentStock > 0)
                                                   throw new InvalidOperationException("Cannot delete product with stock");
                                               _products.Remove(productId);
                                           }
                                           
                                           public void AddSupplier(string name, string contact, string email, string phone)
                                           {
                                               if (string.IsNullOrEmpty(name))
                                                   throw new ArgumentException("Name required");
                                               if (string.IsNullOrEmpty(email))
                                                   throw new ArgumentException("Email required");
                                               var supplier = new Supplier
                                               {
                                                   Id = ++_supplierCounter,
                                                   Name = name,
                                                   ContactPerson = contact,
                                                   Email = email,
                                                   Phone = phone,
                                                   IsActive = true,
                                                   Products = new List<int>()
                                               };
                                               _suppliers.Add(supplier.Id, supplier);
                                           }
                                           
                                           public void UpdateSupplier(int supplierId, string name, string email)
                                           {
                                               if (!_suppliers.ContainsKey(supplierId))
                                                   throw new InvalidOperationException("Supplier not found");
                                               if (string.IsNullOrEmpty(name))
                                                   throw new ArgumentException("Name required");
                                               var supplier = _suppliers[supplierId];
                                               supplier.Name = name;
                                               supplier.Email = email;
                                           }
                                           
                                           public void DeactivateSupplier(int supplierId)
                                           {
                                               if (!_suppliers.ContainsKey(supplierId))
                                                   throw new InvalidOperationException("Supplier not found");
                                               _suppliers[supplierId].IsActive = false;
                                           }
                                           
                                           public void AssignProductToSupplier(int productId, int supplierId, decimal supplierPrice, int leadTimeDays)
                                           {
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               if (!_suppliers.ContainsKey(supplierId))
                                                   throw new InvalidOperationException("Supplier not found");
                                               if (supplierPrice < 0)
                                                   throw new ArgumentException("Price cannot be negative");
                                               if (leadTimeDays < 0)
                                                   throw new ArgumentException("Lead time cannot be negative");
                                               var supplier = _suppliers[supplierId];
                                               if (!supplier.Products.Contains(productId))
                                                   supplier.Products.Add(productId);
                                               var product = _products[productId];
                                               product.PreferredSupplierId = supplierId;
                                               product.SupplierPrice = supplierPrice;
                                               product.LeadTimeDays = leadTimeDays;
                                           }
                                           
                                           public PurchaseOrder CreatePurchaseOrder(int supplierId)
                                           {
                                               if (!_suppliers.ContainsKey(supplierId))
                                                   throw new InvalidOperationException("Supplier not found");
                                               var supplier = _suppliers[supplierId];
                                               if (!supplier.IsActive)
                                                   throw new InvalidOperationException("Supplier is not active");
                                               var po = new PurchaseOrder
                                               {
                                                   Id = ++_purchaseOrderCounter,
                                                   SupplierId = supplierId,
                                                   OrderDate = DateTime.Now,
                                                   Items = new List<PurchaseOrderItem>(),
                                                   Status = POStatus.Draft
                                               };
                                               _purchaseOrders.Add(po);
                                               return po;
                                           }
                                           
                                           public void AddPurchaseOrderItem(int poId, int productId, int quantity)
                                           {
                                               var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                               if (po == null)
                                                   throw new InvalidOperationException("Purchase order not found");
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               if (quantity <= 0)
                                                   throw new ArgumentException("Quantity must be positive");
                                               var product = _products[productId];
                                               if (product.PreferredSupplierId != po.SupplierId)
                                                   throw new InvalidOperationException("Product not supplied by this supplier");
                                               var item = new PurchaseOrderItem
                                               {
                                                   ProductId = productId,
                                                   Quantity = quantity,
                                                   UnitPrice = product.SupplierPrice,
                                                   TotalPrice = quantity * product.SupplierPrice
                                               };
                                               po.Items.Add(item);
                                               po.TotalAmount += item.TotalPrice;
                                           }
                                           
                                           public void SubmitPurchaseOrder(int poId)
                                           {
                                               var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                               if (po == null)
                                                   throw new InvalidOperationException("Purchase order not found");
                                               if (po.Status != POStatus.Draft)
                                                   throw new InvalidOperationException("Only draft POs can be submitted");
                                               if (po.Items.Count == 0)
                                                   throw new InvalidOperationException("Purchase order has no items");
                                               po.Status = POStatus.Submitted;
                                               po.SubmittedDate = DateTime.Now;
                                               SendPOToSupplier(po);
                                           }
                                           
                                           private void SendPOToSupplier(PurchaseOrder po)
                                           {
                                               var supplier = _suppliers[po.SupplierId];
                                               Console.WriteLine($"Sending PO {po.Id} to {supplier.Email}");
                                           }
                                           
                                           public void ReceivePurchaseOrder(int poId, int warehouseId)
                                           {
                                               var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                               if (po == null)
                                                   throw new InvalidOperationException("Purchase order not found");
                                               if (po.Status != POStatus.Submitted)
                                                   throw new InvalidOperationException("Can only receive submitted POs");
                                               var warehouse = _warehouses.FirstOrDefault(w => w.Id == warehouseId);
                                               if (warehouse == null)
                                                   throw new InvalidOperationException("Warehouse not found");
                                               foreach (var item in po.Items)
                                               {
                                                   AddStock(item.ProductId, item.Quantity, warehouseId, $"PO-{po.Id}");
                                               }
                                               po.Status = POStatus.Received;
                                               po.ReceivedDate = DateTime.Now;
                                               po.WarehouseId = warehouseId;
                                           }
                                           
                                           public void AddStock(int productId, int quantity, int warehouseId, string reference)
                                           {
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               if (quantity <= 0)
                                                   throw new ArgumentException("Quantity must be positive");
                                               var product = _products[productId];
                                               product.CurrentStock += quantity;
                                               var movement = new StockMovement
                                               {
                                                   ProductId = productId,
                                                   Quantity = quantity,
                                                   Type = MovementType.In,
                                                   Date = DateTime.Now,
                                                   Reference = reference,
                                                   WarehouseId = warehouseId
                                               };
                                               _stockMovements.Add(movement);
                                               UpdateInventoryValue();
                                           }
                                           
                                           public void RemoveStock(int productId, int quantity, int warehouseId, string reference)
                                           {
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               if (quantity <= 0)
                                                   throw new ArgumentException("Quantity must be positive");
                                               var product = _products[productId];
                                               if (product.CurrentStock < quantity)
                                                   throw new InvalidOperationException("Insufficient stock");
                                               product.CurrentStock -= quantity;
                                               var movement = new StockMovement
                                               {
                                                   ProductId = productId,
                                                   Quantity = quantity,
                                                   Type = MovementType.Out,
                                                   Date = DateTime.Now,
                                                   Reference = reference,
                                                   WarehouseId = warehouseId
                                               };
                                               _stockMovements.Add(movement);
                                               UpdateInventoryValue();
                                           }
                                           
                                           private void UpdateInventoryValue()
                                           {
                                               _totalInventoryValue = _products.Values.Sum(p => p.CurrentStock * p.Price);
                                           }
                                           
                                           public List<Product> GetLowStockProducts()
                                           {
                                               return _products.Values
                                                   .Where(p => p.CurrentStock <= p.ReorderPoint)
                                                   .ToList();
                                           }
                                           
                                           public List<Product> GetOverstockProducts()
                                           {
                                               return _products.Values
                                                   .Where(p => p.CurrentStock > p.MaximumStock)
                                                   .ToList();
                                           }
                                           
                                           public void GenerateRestockReport()
                                           {
                                               var lowStock = GetLowStockProducts();
                                               Console.WriteLine("Restock Report");
                                               Console.WriteLine($"Products needing restock: {lowStock.Count}");
                                               foreach (var product in lowStock)
                                               {
                                                   int orderQuantity = product.MaximumStock - product.CurrentStock;
                                                   Console.WriteLine($"{product.Name} (SKU: {product.SKU})");
                                                   Console.WriteLine($"  Current: {product.CurrentStock}, Min: {product.MinimumStock}");
                                                   Console.WriteLine($"  Suggested order: {orderQuantity} units");
                                               }
                                           }
                                           
                                           public Dictionary<int, int> GetStockByWarehouse(int productId)
                                           {
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               var stockByWarehouse = new Dictionary<int, int>();
                                               foreach (var warehouse in _warehouses)
                                               {
                                                   var stock = _stockMovements
                                                       .Where(m => m.ProductId == productId && m.WarehouseId == warehouse.Id)
                                                       .Sum(m => m.Type == MovementType.In ? m.Quantity : -m.Quantity);
                                                   stockByWarehouse[warehouse.Id] = stock;
                                               }
                                               return stockByWarehouse;
                                           }
                                           
                                           public List<StockMovement> GetMovementHistory(int productId, DateTime startDate, DateTime endDate)
                                           {
                                               return _stockMovements
                                                   .Where(m => m.ProductId == productId && m.Date >= startDate && m.Date <= endDate)
                                                   .OrderByDescending(m => m.Date)
                                                   .ToList();
                                           }
                                           
                                           public void AddWarehouse(string name, string location, int capacity)
                                           {
                                               if (string.IsNullOrEmpty(name))
                                                   throw new ArgumentException("Name required");
                                               var warehouse = new Warehouse
                                               {
                                                   Id = _warehouses.Count + 1,
                                                   Name = name,
                                                   Location = location,
                                                   Capacity = capacity,
                                                   CurrentOccupancy = 0
                                               };
                                               _warehouses.Add(warehouse);
                                           }
                                           
                                           public void TransferStock(int productId, int fromWarehouse, int toWarehouse, int quantity)
                                           {
                                               if (!_products.ContainsKey(productId))
                                                   throw new InvalidOperationException("Product not found");
                                               if (quantity <= 0)
                                                   throw new ArgumentException("Quantity must be positive");
                                               var from = _warehouses.FirstOrDefault(w => w.Id == fromWarehouse);
                                               var to = _warehouses.FirstOrDefault(w => w.Id == toWarehouse);
                                               if (from == null || to == null)
                                                   throw new InvalidOperationException("Warehouse not found");
                                               RemoveStock(productId, quantity, fromWarehouse, $"Transfer to W{toWarehouse}");
                                               AddStock(productId, quantity, toWarehouse, $"Transfer from W{fromWarehouse}");
                                           }
                                           
                                           public decimal CalculateInventoryValue()
                                           {
                                               return _totalInventoryValue;
                                           }
                                           
                                           public Dictionary<string, object> GetInventoryStatistics()
                                           {
                                               var stats = new Dictionary<string, object>
                                               {
                                                   ["TotalProducts"] = _products.Count,
                                                   ["TotalSuppliers"] = _suppliers.Count,
                                                   ["ActiveSuppliers"] = _suppliers.Values.Count(s => s.IsActive),
                                                   ["TotalPurchaseOrders"] = _purchaseOrders.Count,
                                                   ["PendingPOs"] = _purchaseOrders.Count(po => po.Status == POStatus.Submitted),
                                                   ["TotalInventoryValue"] = _totalInventoryValue,
                                                   ["LowStockItems"] = GetLowStockProducts().Count,
                                                   ["OverstockItems"] = GetOverstockProducts().Count,
                                                   ["TotalWarehouses"] = _warehouses.Count
                                               };
                                               return stats;
                                           }
                                           
                                           public void RunMonthlyInventoryCheck()
                                           {
                                               Console.WriteLine("Running monthly inventory check...");
                                               foreach (var product in _products.Values)
                                               {
                                                   if (product.CurrentStock <= product.ReorderPoint)
                                                   {
                                                       Console.WriteLine($"Alert: {product.Name} below reorder point");
                                                       AutoGeneratePurchaseOrder(product);
                                                   }
                                                   if (product.CurrentStock > product.MaximumStock)
                                                   {
                                                       Console.WriteLine($"Warning: {product.Name} exceeds maximum stock");
                                                   }
                                               }
                                           }
                                           
                                           private void AutoGeneratePurchaseOrder(Product product)
                                           {
                                               if (product.PreferredSupplierId == 0)
                                                   return;
                                               var po = CreatePurchaseOrder(product.PreferredSupplierId);
                                               int orderQuantity = product.MaximumStock - product.CurrentStock;
                                               AddPurchaseOrderItem(po.Id, product.Id, orderQuantity);
                                               Console.WriteLine($"Auto-generated PO {po.Id} for {product.Name}");
                                           }
                                           
                                           public void ExportInventoryReport(string filePath)
                                           {
                                               var sb = new StringBuilder();
                                               sb.AppendLine("Product,SKU,CurrentStock,MinStock,MaxStock,Price,Value");
                                               foreach (var product in _products.Values)
                                               {
                                                   sb.AppendLine($"{product.Name},{product.SKU},{product.CurrentStock},{product.MinimumStock},{product.MaximumStock},{product.Price},{product.CurrentStock * product.Price}");
                                               }
                                               System.IO.File.WriteAllText(filePath, sb.ToString());
                                           }
                                       }
                                       
                                       public class Product
                                       {
                                           public int Id { get; set; }
                                           public string Name { get; set; }
                                           public string SKU { get; set; }
                                           public decimal Price { get; set; }
                                           public int CurrentStock { get; set; }
                                           public int MinimumStock { get; set; }
                                           public int MaximumStock { get; set; }
                                           public int ReorderPoint { get; set; }
                                           public int PreferredSupplierId { get; set; }
                                           public decimal SupplierPrice { get; set; }
                                           public int LeadTimeDays { get; set; }
                                           public DateTime LastModified { get; set; }
                                       }
                                       
                                       public class Supplier
                                       {
                                           public int Id { get; set; }
                                           public string Name { get; set; }
                                           public string ContactPerson { get; set; }
                                           public string Email { get; set; }
                                           public string Phone { get; set; }
                                           public bool IsActive { get; set; }
                                           public List<int> Products { get; set; }
                                       }
                                       
                                       public class PurchaseOrder
                                       {
                                           public int Id { get; set; }
                                           public int SupplierId { get; set; }
                                           public DateTime OrderDate { get; set; }
                                           public DateTime? SubmittedDate { get; set; }
                                           public DateTime? ReceivedDate { get; set; }
                                           public List<PurchaseOrderItem> Items { get; set; }
                                           public decimal TotalAmount { get; set; }
                                           public POStatus Status { get; set; }
                                           public int WarehouseId { get; set; }
                                       }
                                       
                                       public class PurchaseOrderItem
                                       {
                                           public int ProductId { get; set; }
                                           public int Quantity { get; set; }
                                           public decimal UnitPrice { get; set; }
                                           public decimal TotalPrice { get; set; }
                                       }
                                       
                                       public class StockMovement
                                       {
                                           public int ProductId { get; set; }
                                           public int Quantity { get; set; }
                                           public MovementType Type { get; set; }
                                           public DateTime Date { get; set; }
                                           public string Reference { get; set; }
                                           public int WarehouseId { get; set; }
                                       }
                                       
                                       public class Warehouse
                                       {
                                           public int Id { get; set; }
                                           public string Name { get; set; }
                                           public string Location { get; set; }
                                           public int Capacity { get; set; }
                                           public int CurrentOccupancy { get; set; }
                                       }
                                       
                                       public enum POStatus
                                       {
                                           Draft,
                                           Submitted,
                                           Received
                                       }
                                       
                                       public enum MovementType
                                       {
                                           In,
                                           Out
                                       }
                                   }
                                   """;

    // Effective code lines > 500
    public const string LongSizedCode = """

                                        using System;
                                        using System.Collections.Generic;
                                        using System.Linq;
                                        using System.Text;

                                        namespace CodeAnalyzerTest
                                        {
                                            public class LargeInventoryManagementSystem
                                            {
                                                private Dictionary<int, Product> _products;
                                                private Dictionary<int, Supplier> _suppliers;
                                                private List<PurchaseOrder> _purchaseOrders;
                                                private List<StockMovement> _stockMovements;
                                                private List<Warehouse> _warehouses;
                                                private List<StockAdjustment> _adjustments;
                                                private List<InventoryAudit> _audits;
                                                private decimal _totalInventoryValue;
                                                private int _productCounter;
                                                private int _supplierCounter;
                                                private int _purchaseOrderCounter;
                                                private int _adjustmentCounter;
                                                private int _auditCounter;
                                                
                                                public LargeInventoryManagementSystem()
                                                {
                                                    _products = new Dictionary<int, Product>();
                                                    _suppliers = new Dictionary<int, Supplier>();
                                                    _purchaseOrders = new List<PurchaseOrder>();
                                                    _stockMovements = new List<StockMovement>();
                                                    _warehouses = new List<Warehouse>();
                                                    _adjustments = new List<StockAdjustment>();
                                                    _audits = new List<InventoryAudit>();
                                                    _totalInventoryValue = 0;
                                                    _productCounter = 0;
                                                    _supplierCounter = 0;
                                                    _purchaseOrderCounter = 0;
                                                    _adjustmentCounter = 0;
                                                    _auditCounter = 0;
                                                }
                                                
                                                public void AddProduct(string name, string sku, decimal price, int minStock, int maxStock, string category)
                                                {
                                                    if (string.IsNullOrEmpty(name))
                                                        throw new ArgumentException("Name required");
                                                    if (string.IsNullOrEmpty(sku))
                                                        throw new ArgumentException("SKU required");
                                                    if (price < 0)
                                                        throw new ArgumentException("Price cannot be negative");
                                                    if (minStock < 0)
                                                        throw new ArgumentException("Min stock cannot be negative");
                                                    if (maxStock < minStock)
                                                        throw new ArgumentException("Max stock must be greater than min stock");
                                                    if (string.IsNullOrEmpty(category))
                                                        throw new ArgumentException("Category required");
                                                    var product = new Product
                                                    {
                                                        Id = ++_productCounter,
                                                        Name = name,
                                                        SKU = sku,
                                                        Price = price,
                                                        MinimumStock = minStock,
                                                        MaximumStock = maxStock,
                                                        CurrentStock = 0,
                                                        ReorderPoint = minStock + ((maxStock - minStock) / 2),
                                                        Category = category,
                                                        CreatedDate = DateTime.Now,
                                                        IsActive = true
                                                    };
                                                    _products.Add(product.Id, product);
                                                    LogActivity($"Product {name} added");
                                                }
                                                
                                                public void UpdateProduct(int productId, string name, decimal price, string category)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    if (string.IsNullOrEmpty(name))
                                                        throw new ArgumentException("Name required");
                                                    if (price < 0)
                                                        throw new ArgumentException("Price cannot be negative");
                                                    var product = _products[productId];
                                                    var oldPrice = product.Price;
                                                    product.Name = name;
                                                    product.Price = price;
                                                    product.Category = category;
                                                    product.LastModified = DateTime.Now;
                                                    if (oldPrice != price)
                                                    {
                                                        LogPriceChange(productId, oldPrice, price);
                                                    }
                                                }
                                                
                                                private void LogPriceChange(int productId, decimal oldPrice, decimal newPrice)
                                                {
                                                    var product = _products[productId];
                                                    Console.WriteLine($"Price change for {product.Name}: ${oldPrice} -> ${newPrice}");
                                                }
                                                
                                                private void LogActivity(string message)
                                                {
                                                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
                                                }
                                                
                                                public void DeactivateProduct(int productId)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    var product = _products[productId];
                                                    product.IsActive = false;
                                                    product.LastModified = DateTime.Now;
                                                    LogActivity($"Product {product.Name} deactivated");
                                                }
                                                
                                                public void DeleteProduct(int productId)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    var product = _products[productId];
                                                    if (product.CurrentStock > 0)
                                                        throw new InvalidOperationException("Cannot delete product with stock");
                                                    var hasMovements = _stockMovements.Any(m => m.ProductId == productId);
                                                    if (hasMovements)
                                                        throw new InvalidOperationException("Cannot delete product with movement history");
                                                    _products.Remove(productId);
                                                    LogActivity($"Product {product.Name} deleted");
                                                }
                                                
                                                public void AddSupplier(string name, string contact, string email, string phone, string address)
                                                {
                                                    if (string.IsNullOrEmpty(name))
                                                        throw new ArgumentException("Name required");
                                                    if (string.IsNullOrEmpty(email))
                                                        throw new ArgumentException("Email required");
                                                    if (string.IsNullOrEmpty(phone))
                                                        throw new ArgumentException("Phone required");
                                                    var supplier = new Supplier
                                                    {
                                                        Id = ++_supplierCounter,
                                                        Name = name,
                                                        ContactPerson = contact,
                                                        Email = email,
                                                        Phone = phone,
                                                        Address = address,
                                                        IsActive = true,
                                                        Products = new List<int>(),
                                                        Rating = 0,
                                                        TotalOrders = 0
                                                    };
                                                    _suppliers.Add(supplier.Id, supplier);
                                                    LogActivity($"Supplier {name} added");
                                                }
                                                
                                                public void UpdateSupplier(int supplierId, string name, string email, string phone)
                                                {
                                                    if (!_suppliers.ContainsKey(supplierId))
                                                        throw new InvalidOperationException("Supplier not found");
                                                    if (string.IsNullOrEmpty(name))
                                                        throw new ArgumentException("Name required");
                                                    var supplier = _suppliers[supplierId];
                                                    supplier.Name = name;
                                                    supplier.Email = email;
                                                    supplier.Phone = phone;
                                                    LogActivity($"Supplier {name} updated");
                                                }
                                                
                                                public void RateSupplier(int supplierId, int rating)
                                                {
                                                    if (!_suppliers.ContainsKey(supplierId))
                                                        throw new InvalidOperationException("Supplier not found");
                                                    if (rating < 1 || rating > 5)
                                                        throw new ArgumentException("Rating must be between 1 and 5");
                                                    _suppliers[supplierId].Rating = rating;
                                                }
                                                
                                                public void DeactivateSupplier(int supplierId)
                                                {
                                                    if (!_suppliers.ContainsKey(supplierId))
                                                        throw new InvalidOperationException("Supplier not found");
                                                    _suppliers[supplierId].IsActive = false;
                                                    LogActivity($"Supplier {_suppliers[supplierId].Name} deactivated");
                                                }
                                                
                                                public void AssignProductToSupplier(int productId, int supplierId, decimal supplierPrice, int leadTimeDays)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    if (!_suppliers.ContainsKey(supplierId))
                                                        throw new InvalidOperationException("Supplier not found");
                                                    if (supplierPrice < 0)
                                                        throw new ArgumentException("Price cannot be negative");
                                                    if (leadTimeDays < 0)
                                                        throw new ArgumentException("Lead time cannot be negative");
                                                    var supplier = _suppliers[supplierId];
                                                    if (!supplier.Products.Contains(productId))
                                                        supplier.Products.Add(productId);
                                                    var product = _products[productId];
                                                    product.PreferredSupplierId = supplierId;
                                                    product.SupplierPrice = supplierPrice;
                                                    product.LeadTimeDays = leadTimeDays;
                                                    LogActivity($"Product {product.Name} assigned to supplier {supplier.Name}");
                                                }
                                                
                                                public PurchaseOrder CreatePurchaseOrder(int supplierId, DateTime expectedDelivery)
                                                {
                                                    if (!_suppliers.ContainsKey(supplierId))
                                                        throw new InvalidOperationException("Supplier not found");
                                                    var supplier = _suppliers[supplierId];
                                                    if (!supplier.IsActive)
                                                        throw new InvalidOperationException("Supplier is not active");
                                                    var po = new PurchaseOrder
                                                    {
                                                        Id = ++_purchaseOrderCounter,
                                                        SupplierId = supplierId,
                                                        OrderDate = DateTime.Now,
                                                        ExpectedDeliveryDate = expectedDelivery,
                                                        Items = new List<PurchaseOrderItem>(),
                                                        Status = POStatus.Draft,
                                                        CreatedBy = "System"
                                                    };
                                                    _purchaseOrders.Add(po);
                                                    LogActivity($"Purchase order {po.Id} created for supplier {supplier.Name}");
                                                    return po;
                                                }
                                                
                                                public void AddPurchaseOrderItem(int poId, int productId, int quantity, decimal negotiatedPrice)
                                                {
                                                    var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                                    if (po == null)
                                                        throw new InvalidOperationException("Purchase order not found");
                                                    if (po.Status != POStatus.Draft)
                                                        throw new InvalidOperationException("Can only add items to draft POs");
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    if (quantity <= 0)
                                                        throw new ArgumentException("Quantity must be positive");
                                                    if (negotiatedPrice < 0)
                                                        throw new ArgumentException("Price cannot be negative");
                                                    var product = _products[productId];
                                                    if (product.PreferredSupplierId != po.SupplierId)
                                                        throw new InvalidOperationException("Product not supplied by this supplier");
                                                    var existingItem = po.Items.FirstOrDefault(i => i.ProductId == productId);
                                                    if (existingItem != null)
                                                    {
                                                        existingItem.Quantity += quantity;
                                                        existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
                                                    }
                                                    else
                                                    {
                                                        var item = new PurchaseOrderItem
                                                        {
                                                            ProductId = productId,
                                                            Quantity = quantity,
                                                            UnitPrice = negotiatedPrice,
                                                            TotalPrice = quantity * negotiatedPrice
                                                        };
                                                        po.Items.Add(item);
                                                    }
                                                    RecalculatePOTotal(po);
                                                }
                                                
                                                private void RecalculatePOTotal(PurchaseOrder po)
                                                {
                                                    po.TotalAmount = po.Items.Sum(i => i.TotalPrice);
                                                }
                                                
                                                public void RemovePurchaseOrderItem(int poId, int productId)
                                                {
                                                    var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                                    if (po == null)
                                                        throw new InvalidOperationException("Purchase order not found");
                                                    if (po.Status != POStatus.Draft)
                                                        throw new InvalidOperationException("Can only modify draft POs");
                                                    var item = po.Items.FirstOrDefault(i => i.ProductId == productId);
                                                    if (item == null)
                                                        throw new InvalidOperationException("Item not found in PO");
                                                    po.Items.Remove(item);
                                                    RecalculatePOTotal(po);
                                                }
                                                
                                                public void SubmitPurchaseOrder(int poId)
                                                {
                                                    var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                                    if (po == null)
                                                        throw new InvalidOperationException("Purchase order not found");
                                                    if (po.Status != POStatus.Draft)
                                                        throw new InvalidOperationException("Only draft POs can be submitted");
                                                    if (po.Items.Count == 0)
                                                        throw new InvalidOperationException("Purchase order has no items");
                                                    if (!ValidatePurchaseOrder(po))
                                                        throw new InvalidOperationException("Purchase order validation failed");
                                                    po.Status = POStatus.Submitted;
                                                    po.SubmittedDate = DateTime.Now;
                                                    var supplier = _suppliers[po.SupplierId];
                                                    supplier.TotalOrders++;
                                                    SendPOToSupplier(po);
                                                    LogActivity($"Purchase order {po.Id} submitted");
                                                }
                                                
                                                private bool ValidatePurchaseOrder(PurchaseOrder po)
                                                {
                                                    if (po.TotalAmount <= 0)
                                                        return false;
                                                    if (po.ExpectedDeliveryDate <= DateTime.Now)
                                                        return false;
                                                    foreach (var item in po.Items)
                                                    {
                                                        if (!_products.ContainsKey(item.ProductId))
                                                            return false;
                                                        if (item.Quantity <= 0)
                                                            return false;
                                                    }
                                                    return true;
                                                }
                                                
                                                private void SendPOToSupplier(PurchaseOrder po)
                                                {
                                                    var supplier = _suppliers[po.SupplierId];
                                                    Console.WriteLine($"Sending PO {po.Id} to {supplier.Email}");
                                                    Console.WriteLine($"Total Amount: ${po.TotalAmount:F2}");
                                                    Console.WriteLine($"Expected Delivery: {po.ExpectedDeliveryDate:yyyy-MM-dd}");
                                                }
                                                
                                                public void ApprovePurchaseOrder(int poId, string approver)
                                                {
                                                    var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                                    if (po == null)
                                                        throw new InvalidOperationException("Purchase order not found");
                                                    if (po.Status != POStatus.Submitted)
                                                        throw new InvalidOperationException("Only submitted POs can be approved");
                                                    po.Status = POStatus.Approved;
                                                    po.ApprovedDate = DateTime.Now;
                                                    po.ApprovedBy = approver;
                                                    LogActivity($"Purchase order {po.Id} approved by {approver}");
                                                }
                                                
                                                public void ReceivePurchaseOrder(int poId, int warehouseId)
                                                {
                                                    var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                                    if (po == null)
                                                        throw new InvalidOperationException("Purchase order not found");
                                                    if (po.Status != POStatus.Approved)
                                                        throw new InvalidOperationException("Can only receive approved POs");
                                                    var warehouse = _warehouses.FirstOrDefault(w => w.Id == warehouseId);
                                                    if (warehouse == null)
                                                        throw new InvalidOperationException("Warehouse not found");
                                                    foreach (var item in po.Items)
                                                    {
                                                        AddStock(item.ProductId, item.Quantity, warehouseId, $"PO-{po.Id}");
                                                    }
                                                    po.Status = POStatus.Received;
                                                    po.ReceivedDate = DateTime.Now;
                                                    po.WarehouseId = warehouseId;
                                                    LogActivity($"Purchase order {po.Id} received at warehouse {warehouse.Name}");
                                                }
                                                
                                                public void PartialReceivePurchaseOrder(int poId, int warehouseId, Dictionary<int, int> receivedQuantities)
                                                {
                                                    var po = _purchaseOrders.FirstOrDefault(p => p.Id == poId);
                                                    if (po == null)
                                                        throw new InvalidOperationException("Purchase order not found");
                                                    if (po.Status != POStatus.Approved)
                                                        throw new InvalidOperationException("Can only receive approved POs");
                                                    var warehouse = _warehouses.FirstOrDefault(w => w.Id == warehouseId);
                                                    if (warehouse == null)
                                                        throw new InvalidOperationException("Warehouse not found");
                                                    foreach (var kvp in receivedQuantities)
                                                    {
                                                        var item = po.Items.FirstOrDefault(i => i.ProductId == kvp.Key);
                                                        if (item == null)
                                                            throw new InvalidOperationException($"Product {kvp.Key} not in PO");
                                                        if (kvp.Value > item.Quantity)
                                                            throw new InvalidOperationException($"Received quantity exceeds ordered quantity");
                                                        AddStock(kvp.Key, kvp.Value, warehouseId, $"PO-{po.Id}-Partial");
                                                        item.ReceivedQuantity += kvp.Value;
                                                    }
                                                    po.Status = POStatus.PartiallyReceived;
                                                    LogActivity($"Purchase order {po.Id} partially received");
                                                }
                                                
                                                public void AddStock(int productId, int quantity, int warehouseId, string reference)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    if (quantity <= 0)
                                                        throw new ArgumentException("Quantity must be positive");
                                                    var warehouse = _warehouses.FirstOrDefault(w => w.Id == warehouseId);
                                                    if (warehouse == null)
                                                        throw new InvalidOperationException("Warehouse not found");
                                                    var product = _products[productId];
                                                    product.CurrentStock += quantity;
                                                    warehouse.CurrentOccupancy += quantity;
                                                    if (warehouse.CurrentOccupancy > warehouse.Capacity)
                                                    {
                                                        Console.WriteLine($"Warning: Warehouse {warehouse.Name} exceeds capacity");
                                                    }
                                                    var movement = new StockMovement
                                                    {
                                                        ProductId = productId,
                                                        Quantity = quantity,
                                                        Type = MovementType.In,
                                                        Date = DateTime.Now,
                                                        Reference = reference,
                                                        WarehouseId = warehouseId
                                                    };
                                                    _stockMovements.Add(movement);
                                                    UpdateInventoryValue();
                                                    LogActivity($"Added {quantity} units of {product.Name} to warehouse {warehouse.Name}");
                                                }
                                                
                                                public void RemoveStock(int productId, int quantity, int warehouseId, string reference)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    if (quantity <= 0)
                                                        throw new ArgumentException("Quantity must be positive");
                                                    var warehouse = _warehouses.FirstOrDefault(w => w.Id == warehouseId);
                                                    if (warehouse == null)
                                                        throw new InvalidOperationException("Warehouse not found");
                                                    var product = _products[productId];
                                                    var warehouseStock = GetWarehouseStock(productId, warehouseId);
                                                    if (warehouseStock < quantity)
                                                        throw new InvalidOperationException($"Insufficient stock in warehouse {warehouse.Name}");
                                                    product.CurrentStock -= quantity;
                                                    warehouse.CurrentOccupancy -= quantity;
                                                    var movement = new StockMovement
                                                    {
                                                        ProductId = productId,
                                                        Quantity = quantity,
                                                        Type = MovementType.Out,
                                                        Date = DateTime.Now,
                                                        Reference = reference,
                                                        WarehouseId = warehouseId
                                                    };
                                                    _stockMovements.Add(movement);
                                                    UpdateInventoryValue();
                                                    LogActivity($"Removed {quantity} units of {product.Name} from warehouse {warehouse.Name}");
                                                }
                                                
                                                private int GetWarehouseStock(int productId, int warehouseId)
                                                {
                                                    return _stockMovements
                                                        .Where(m => m.ProductId == productId && m.WarehouseId == warehouseId)
                                                        .Sum(m => m.Type == MovementType.In ? m.Quantity : -m.Quantity);
                                                }
                                                
                                                public void AdjustStock(int productId, int warehouseId, int newQuantity, string reason)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    if (newQuantity < 0)
                                                        throw new ArgumentException("Quantity cannot be negative");
                                                    if (string.IsNullOrEmpty(reason))
                                                        throw new ArgumentException("Reason required");
                                                    var currentStock = GetWarehouseStock(productId, warehouseId);
                                                    var difference = newQuantity - currentStock;
                                                    var adjustment = new StockAdjustment
                                                    {
                                                        Id = ++_adjustmentCounter,
                                                        ProductId = productId,
                                                        WarehouseId = warehouseId,
                                                        OldQuantity = currentStock,
                                                        NewQuantity = newQuantity,
                                                        Difference = difference,
                                                        Reason = reason,
                                                        Date = DateTime.Now
                                                    };
                                                    _adjustments.Add(adjustment);
                                                    if (difference > 0)
                                                    {
                                                        AddStock(productId, difference, warehouseId, $"Adjustment-{adjustment.Id}");
                                                    }
                                                    else if (difference < 0)
                                                    {
                                                        RemoveStock(productId, Math.Abs(difference), warehouseId, $"Adjustment-{adjustment.Id}");
                                                    }
                                                    LogActivity($"Stock adjusted for product {productId}: {currentStock} -> {newQuantity}");
                                                }
                                                
                                                private void UpdateInventoryValue()
                                                {
                                                    _totalInventoryValue = _products.Values.Sum(p => p.CurrentStock * p.Price);
                                                }
                                                
                                                public List<Product> GetLowStockProducts()
                                                {
                                                    return _products.Values
                                                        .Where(p => p.IsActive && p.CurrentStock <= p.ReorderPoint)
                                                        .OrderBy(p => p.CurrentStock)
                                                        .ToList();
                                                }
                                                
                                                public List<Product> GetOverstockProducts()
                                                {
                                                    return _products.Values
                                                        .Where(p => p.IsActive && p.CurrentStock > p.MaximumStock)
                                                        .OrderByDescending(p => p.CurrentStock)
                                                        .ToList();
                                                }
                                                
                                                public List<Product> GetOutOfStockProducts()
                                                {
                                                    return _products.Values
                                                        .Where(p => p.IsActive && p.CurrentStock == 0)
                                                        .ToList();
                                                }
                                                
                                                public void GenerateRestockReport()
                                                {
                                                    var lowStock = GetLowStockProducts();
                                                    Console.WriteLine("=".PadRight(60, '='));
                                                    Console.WriteLine("RESTOCK REPORT");
                                                    Console.WriteLine("=".PadRight(60, '='));
                                                    Console.WriteLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                                                    Console.WriteLine($"Products needing restock: {lowStock.Count}");
                                                    Console.WriteLine();
                                                    foreach (var product in lowStock)
                                                    {
                                                        int orderQuantity = product.MaximumStock - product.CurrentStock;
                                                        var supplier = product.PreferredSupplierId > 0 ? _suppliers[product.PreferredSupplierId].Name : "None";
                                                        Console.WriteLine($"Product: {product.Name} (SKU: {product.SKU})");
                                                        Console.WriteLine($"  Category: {product.Category}");
                                                        Console.WriteLine($"  Current Stock: {product.CurrentStock}");
                                                        Console.WriteLine($"  Minimum Stock: {product.MinimumStock}");
                                                        Console.WriteLine($"  Reorder Point: {product.ReorderPoint}");
                                                        Console.WriteLine($"  Suggested Order: {orderQuantity} units");
                                                        Console.WriteLine($"  Supplier: {supplier}");
                                                        Console.WriteLine($"  Estimated Cost: ${orderQuantity * product.SupplierPrice:F2}");
                                                        Console.WriteLine();
                                                    }
                                                }
                                                
                                                public Dictionary<int, int> GetStockByWarehouse(int productId)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    var stockByWarehouse = new Dictionary<int, int>();
                                                    foreach (var warehouse in _warehouses)
                                                    {
                                                        var stock = GetWarehouseStock(productId, warehouse.Id);
                                                        stockByWarehouse[warehouse.Id] = stock;
                                                    }
                                                    return stockByWarehouse;
                                                }
                                                
                                                public List<StockMovement> GetMovementHistory(int productId, DateTime startDate, DateTime endDate)
                                                {
                                                    return _stockMovements
                                                        .Where(m => m.ProductId == productId && m.Date >= startDate && m.Date <= endDate)
                                                        .OrderByDescending(m => m.Date)
                                                        .ToList();
                                                }
                                                
                                                public void AddWarehouse(string name, string location, int capacity)
                                                {
                                                    if (string.IsNullOrEmpty(name))
                                                        throw new ArgumentException("Name required");
                                                    if (capacity <= 0)
                                                        throw new ArgumentException("Capacity must be positive");
                                                    var warehouse = new Warehouse
                                                    {
                                                        Id = _warehouses.Count + 1,
                                                        Name = name,
                                                        Location = location,
                                                        Capacity = capacity,
                                                        CurrentOccupancy = 0,
                                                        IsActive = true
                                                    };
                                                    _warehouses.Add(warehouse);
                                                    LogActivity($"Warehouse {name} added at {location}");
                                                }
                                                
                                                public void TransferStock(int productId, int fromWarehouse, int toWarehouse, int quantity)
                                                {
                                                    if (!_products.ContainsKey(productId))
                                                        throw new InvalidOperationException("Product not found");
                                                    if (quantity <= 0)
                                                        throw new ArgumentException("Quantity must be positive");
                                                    if (fromWarehouse == toWarehouse)
                                                        throw new ArgumentException("Cannot transfer to same warehouse");
                                                    var from = _warehouses.FirstOrDefault(w => w.Id == fromWarehouse);
                                                    var to = _warehouses.FirstOrDefault(w => w.Id == toWarehouse);
                                                    if (from == null || to == null)
                                                        throw new InvalidOperationException("Warehouse not found");
                                                    if (!from.IsActive || !to.IsActive)
                                                        throw new InvalidOperationException("Warehouse not active");
                                                    var product = _products[productId];
                                                    RemoveStock(productId, quantity, fromWarehouse, $"Transfer to W{toWarehouse}");
                                                    AddStock(productId, quantity, toWarehouse, $"Transfer from W{fromWarehouse}");
                                                    LogActivity($"Transferred {quantity} units of {product.Name} from {from.Name} to {to.Name}");
                                                }
                                                
                                                public decimal CalculateInventoryValue()
                                                {
                                                    return _totalInventoryValue;
                                                }
                                                
                                                public decimal CalculateWarehouseValue(int warehouseId)
                                                {
                                                    var warehouse = _warehouses.FirstOrDefault(w => w.Id == warehouseId);
                                                    if (warehouse == null)
                                                        throw new InvalidOperationException("Warehouse not found");
                                                    decimal total = 0;
                                                    foreach (var product in _products.Values)
                                                    {
                                                        var stock = GetWarehouseStock(product.Id, warehouseId);
                                                        total += stock * product.Price;
                                                    }
                                                    return total;
                                                }
                                                
                                                public Dictionary<string, object> GetInventoryStatistics()
                                                {
                                                    var stats = new Dictionary<string, object>
                                                    {
                                                        ["TotalProducts"] = _products.Count,
                                                        ["ActiveProducts"] = _products.Values.Count(p => p.IsActive),
                                                        ["TotalSuppliers"] = _suppliers.Count,
                                                        ["ActiveSuppliers"] = _suppliers.Values.Count(s => s.IsActive),
                                                        ["TotalPurchaseOrders"] = _purchaseOrders.Count,
                                                        ["DraftPOs"] = _purchaseOrders.Count(po => po.Status == POStatus.Draft),
                                                        ["SubmittedPOs"] = _purchaseOrders.Count(po => po.Status == POStatus.Submitted),
                                                        ["ApprovedPOs"] = _purchaseOrders.Count(po => po.Status == POStatus.Approved),
                                                        ["ReceivedPOs"] = _purchaseOrders.Count(po => po.Status == POStatus.Received),
                                                        ["TotalInventoryValue"] = _totalInventoryValue,
                                                        ["LowStockItems"] = GetLowStockProducts().Count,
                                                        ["OverstockItems"] = GetOverstockProducts().Count,
                                                        ["OutOfStockItems"] = GetOutOfStockProducts().Count,
                                                        ["TotalWarehouses"] = _warehouses.Count,
                                                        ["TotalMovements"] = _stockMovements.Count,
                                                        ["TotalAdjustments"] = _adjustments.Count
                                                    };
                                                    return stats;
                                                }
                                                
                                                public void ConductInventoryAudit(int warehouseId, Dictionary<int, int> physicalCounts)
                                                {
                                                    var warehouse = _warehouses.FirstOrDefault(w => w.Id == warehouseId);
                                                    if (warehouse == null)
                                                        throw new InvalidOperationException("Warehouse not found");
                                                    var audit = new InventoryAudit
                                                    {
                                                        Id = ++_auditCounter,
                                                        WarehouseId = warehouseId,
                                                        AuditDate = DateTime.Now,
                                                        Discrepancies = new List<AuditDiscrepancy>()
                                                    };
                                                    foreach (var kvp in physicalCounts)
                                                    {
                                                        var productId = kvp.Key;
                                                        var physicalCount = kvp.Value;
                                                        var systemCount = GetWarehouseStock(productId, warehouseId);
                                                        if (physicalCount != systemCount)
                                                        {
                                                            var discrepancy = new AuditDiscrepancy
                                                            {
                                                                ProductId = productId,
                                                                SystemCount = systemCount,
                                                                PhysicalCount = physicalCount,
                                                                Difference = physicalCount - systemCount
                                                            };
                                                            audit.Discrepancies.Add(discrepancy);
                                                            AdjustStock(productId, warehouseId, physicalCount, $"Audit-{audit.Id}");
                                                        }
                                                    }
                                                    _audits.Add(audit);
                                                    LogActivity($"Inventory audit {audit.Id} completed for {warehouse.Name}");
                                                }
                                                
                                                public void RunMonthlyInventoryCheck()
                                                {
                                                    Console.WriteLine("Running monthly inventory check...");
                                                    Console.WriteLine($"Date: {DateTime.Now:yyyy-MM-dd}");
                                                    var lowStock = GetLowStockProducts();
                                                    var overstock = GetOverstockProducts();
                                                    var outOfStock = GetOutOfStockProducts();
                                                    Console.WriteLine($"Low Stock Products: {lowStock.Count}");
                                                    foreach (var product in lowStock)
                                                    {
                                                        Console.WriteLine($"  - {product.Name}: {product.CurrentStock} units");
                                                        if (product.PreferredSupplierId > 0)
                                                        {
                                                            AutoGeneratePurchaseOrder(product);
                                                        }
                                                    }
                                                    Console.WriteLine($"Overstock Products: {overstock.Count}");
                                                    foreach (var product in overstock)
                                                    {
                                                        Console.WriteLine($"  - {product.Name}: {product.CurrentStock} units (max: {product.MaximumStock})");
                                                    }
                                                    Console.WriteLine($"Out of Stock Products: {outOfStock.Count}");
                                                    foreach (var product in outOfStock)
                                                    {
                                                        Console.WriteLine($"  - {product.Name}: CRITICAL - No stock available");
                                                    }
                                                }
                                                
                                                private void AutoGeneratePurchaseOrder(Product product)
                                                {
                                                    if (product.PreferredSupplierId == 0)
                                                    {
                                                        Console.WriteLine($"Cannot auto-generate PO for {product.Name}: No supplier assigned");
                                                        return;
                                                    }
                                                    var expectedDelivery = DateTime.Now.AddDays(product.LeadTimeDays);
                                                    var po = CreatePurchaseOrder(product.PreferredSupplierId, expectedDelivery);
                                                    int orderQuantity = product.MaximumStock - product.CurrentStock;
                                                    AddPurchaseOrderItem(po.Id, product.Id, orderQuantity, product.SupplierPrice);
                                                    Console.WriteLine($"Auto-generated PO {po.Id} for {product.Name}: {orderQuantity} units");
                                                }
                                                
                                                public List<Product> SearchProducts(string searchTerm)
                                                {
                                                    if (string.IsNullOrEmpty(searchTerm))
                                                        return _products.Values.ToList();
                                                    searchTerm = searchTerm.ToLower();
                                                    return _products.Values
                                                        .Where(p => p.Name.ToLower().Contains(searchTerm) || 
                                                                   p.SKU.ToLower().Contains(searchTerm) ||
                                                                   p.Category.ToLower().Contains(searchTerm))
                                                        .ToList();
                                                }
                                                
                                                public List<Product> GetProductsByCategory(string category)
                                                {
                                                    return _products.Values
                                                        .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                                                        .ToList();
                                                }
                                                
                                                public void ExportInventoryReport(string filePath)
                                                {
                                                    var sb = new StringBuilder();
                                                    sb.AppendLine("Product ID,Name,SKU,Category,Current Stock,Min Stock,Max Stock,Price,Value,Supplier,Status");
                                                    foreach (var product in _products.Values)
                                                    {
                                                        var supplier = product.PreferredSupplierId > 0 ? _suppliers[product.PreferredSupplierId].Name : "None";
                                                        var status = product.IsActive ? "Active" : "Inactive";
                                                        sb.AppendLine($"{product.Id},"{product.Name}","{product.SKU}","{product.Category}",{product.CurrentStock},{product.MinimumStock},{product.MaximumStock},{product.Price},{product.CurrentStock * product.Price},"{supplier}",{status}");
                                                    }
                                                    System.IO.File.WriteAllText(filePath, sb.ToString());
                                                    LogActivity($"Inventory report exported to {filePath}");
                                                }
                                                
                                                public void ExportMovementReport(DateTime startDate, DateTime endDate, string filePath)
                                                {
                                                    var movements = _stockMovements
                                                        .Where(m => m.Date >= startDate && m.Date <= endDate)
                                                        .OrderBy(m => m.Date)
                                                        .ToList();
                                                    var sb = new StringBuilder();
                                                    sb.AppendLine("Date,Product,Warehouse,Type,Quantity,Reference");
                                                    foreach (var movement in movements)
                                                    {
                                                        var product = _products[movement.ProductId];
                                                        var warehouse = _warehouses.FirstOrDefault(w => w.Id == movement.WarehouseId);
                                                        sb.AppendLine($"{movement.Date:yyyy-MM-dd HH:mm:ss},"{product.Name}","{warehouse?.Name}",{movement.Type},{movement.Quantity},"{movement.Reference}");
                                                    }
                                                    System.IO.File.WriteAllText(filePath, sb.ToString());
                                                    LogActivity($"Movement report exported to {filePath}");
                                                }
                                            }
                                            
                                            public class Product
                                            {
                                                public int Id { get; set; }
                                                public string Name { get; set; }
                                                public string SKU { get; set; }
                                                public string Category { get; set; }
                                                public decimal Price { get; set; }
                                                public int CurrentStock { get; set; }
                                                public int MinimumStock { get; set; }
                                                public int MaximumStock { get; set; }
                                                public int ReorderPoint { get; set; }
                                                public int PreferredSupplierId { get; set; }
                                                public decimal SupplierPrice { get; set; }
                                                public int LeadTimeDays { get; set; }
                                                public DateTime CreatedDate { get; set; }
                                                public DateTime LastModified { get; set; }
                                                public bool IsActive { get; set; }
                                            }
                                            
                                            public class Supplier
                                            {
                                                public int Id { get; set; }
                                                public string Name { get; set; }
                                                public string ContactPerson { get; set; }
                                                public string Email { get; set; }
                                                public string Phone { get; set; }
                                                public string Address { get; set; }
                                                public bool IsActive { get; set; }
                                                public List<int> Products { get; set; }
                                                public int Rating { get; set; }
                                                public int TotalOrders { get; set; }
                                            }
                                            
                                            public class PurchaseOrder
                                            {
                                                public int Id { get; set; }
                                                public int SupplierId { get; set; }
                                                public DateTime OrderDate { get; set; }
                                                public DateTime ExpectedDeliveryDate { get; set; }
                                                public DateTime? SubmittedDate { get; set; }
                                                public DateTime? ApprovedDate { get; set; }
                                                public DateTime? ReceivedDate { get; set; }
                                                public List<PurchaseOrderItem> Items { get; set; }
                                                public decimal TotalAmount { get; set; }
                                                public POStatus Status { get; set; }
                                                public int WarehouseId { get; set; }
                                                public string CreatedBy { get; set; }
                                                public string ApprovedBy { get; set; }
                                            }
                                            
                                            public class PurchaseOrderItem
                                            {
                                                public int ProductId { get; set; }
                                                public int Quantity { get; set; }
                                                public int ReceivedQuantity { get; set; }
                                                public decimal UnitPrice { get; set; }
                                                public decimal TotalPrice { get; set; }
                                            }
                                            
                                            public class StockMovement
                                            {
                                                public int ProductId { get; set; }
                                                public int Quantity { get; set; }
                                                public MovementType Type { get; set; }
                                                public DateTime Date { get; set; }
                                                public string Reference { get; set; }
                                                public int WarehouseId { get; set; }
                                            }
                                            
                                            public class StockAdjustment
                                            {
                                                public int Id { get; set; }
                                                public int ProductId { get; set; }
                                                public int WarehouseId { get; set; }
                                                public int OldQuantity { get; set; }
                                                public int NewQuantity { get; set; }
                                                public int Difference { get; set; }
                                                public string Reason { get; set; }
                                                public DateTime Date { get; set; }
                                            }
                                            
                                            public class InventoryAudit
                                            {
                                                public int Id { get; set; }
                                                public int WarehouseId { get; set; }
                                                public DateTime AuditDate { get; set; }
                                                public List<AuditDiscrepancy> Discrepancies { get; set; }
                                            }
                                            
                                            public class AuditDiscrepancy
                                            {
                                                public int ProductId { get; set; }
                                                public int SystemCount { get; set; }
                                                public int PhysicalCount { get; set; }
                                                public int Difference { get; set; }
                                            }
                                            
                                            public class Warehouse
                                            {
                                                public int Id { get; set; }
                                                public string Name { get; set; }
                                                public string Location { get; set; }
                                                public int Capacity { get; set; }
                                                public int CurrentOccupancy { get; set; }
                                                public bool IsActive { get; set; }
                                            }
                                            
                                            public enum POStatus
                                            {
                                                Draft,
                                                Submitted,
                                                Approved,
                                                Received,
                                                PartiallyReceived
                                            }
                                            
                                            public enum MovementType
                                            {
                                                In,
                                                Out
                                            }
                                        }
                                        """;


}