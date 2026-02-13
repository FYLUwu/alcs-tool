using System.Text;

public class AcceptableLengthFile
{
    private int _productCounter;
    private readonly Dictionary<int, Product> _products;
    private int _purchaseOrderCounter;
    private readonly List<PurchaseOrder> _purchaseOrders;
    private readonly List<StockMovement> _stockMovements;
    private int _supplierCounter;
    private readonly Dictionary<int, Supplier> _suppliers;
    private decimal _totalInventoryValue;
    private readonly List<Warehouse> _warehouses;

    public AcceptableLengthFile()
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
            ReorderPoint = minStock + (maxStock - minStock) / 2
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
        foreach (var item in po.Items) AddStock(item.ProductId, item.Quantity, warehouseId, $"PO-{po.Id}");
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
            var orderQuantity = product.MaximumStock - product.CurrentStock;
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
                Console.WriteLine($"Warning: {product.Name} exceeds maximum stock");
        }
    }

    private void AutoGeneratePurchaseOrder(Product product)
    {
        if (product.PreferredSupplierId == 0)
            return;
        var po = CreatePurchaseOrder(product.PreferredSupplierId);
        var orderQuantity = product.MaximumStock - product.CurrentStock;
        AddPurchaseOrderItem(po.Id, product.Id, orderQuantity);
        Console.WriteLine($"Auto-generated PO {po.Id} for {product.Name}");
    }

    public void ExportInventoryReport(string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Product,SKU,CurrentStock,MinStock,MaxStock,Price,Value");
        foreach (var product in _products.Values)
            sb.AppendLine(
                $"{product.Name},{product.SKU},{product.CurrentStock},{product.MinimumStock},{product.MaximumStock},{product.Price},{product.CurrentStock * product.Price}");
        File.WriteAllText(filePath, sb.ToString());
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