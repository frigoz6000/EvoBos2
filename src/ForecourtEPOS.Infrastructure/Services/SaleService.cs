using ForecourtEPOS.Application.DTOs;
using ForecourtEPOS.Application.Interfaces;
using ForecourtEPOS.Domain.Entities;
using ForecourtEPOS.Domain.Enums;
using ForecourtEPOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ForecourtEPOS.Infrastructure.Services;

public class SaleService : ISaleService
{
    private readonly ForecourtDbContext _db;

    public SaleService(ForecourtDbContext db) => _db = db;

    private static SaleDto ToDto(Sale sale) => new(
        sale.Id,
        sale.ReceiptNumber,
        sale.Timestamp,
        sale.PaymentMethod,
        sale.SubTotal,
        sale.TaxAmount,
        sale.TotalAmount,
        sale.Status,
        sale.CashierName,
        sale.Items.Select(i => new SaleItemDto(i.Id, i.ProductId, i.Product?.Name ?? "", i.Quantity, i.UnitPrice, i.TotalPrice)).ToList(),
        sale.FuelTransactions.Select(ft => new FuelTransactionSummaryDto(ft.Id, ft.Pump?.PumpNumber ?? 0, ft.FuelGrade?.Name ?? "", ft.VolumeLitres, ft.TotalAmount)).ToList()
    );

    public async Task<IList<SaleDto>> GetSalesAsync(DateTime? from = null, DateTime? to = null)
    {
        var query = _db.Sales
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.FuelTransactions).ThenInclude(ft => ft.Pump)
            .Include(s => s.FuelTransactions).ThenInclude(ft => ft.FuelGrade)
            .AsQueryable();

        if (from.HasValue) query = query.Where(s => s.Timestamp >= from.Value);
        if (to.HasValue) query = query.Where(s => s.Timestamp <= to.Value);

        return (await query.OrderByDescending(s => s.Timestamp).ToListAsync()).Select(ToDto).ToList();
    }

    public async Task<SaleDto?> GetSaleAsync(int id)
    {
        var sale = await _db.Sales
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.FuelTransactions).ThenInclude(ft => ft.Pump)
            .Include(s => s.FuelTransactions).ThenInclude(ft => ft.FuelGrade)
            .FirstOrDefaultAsync(s => s.Id == id);
        return sale == null ? null : ToDto(sale);
    }

    public async Task<SaleDto> CreateSaleAsync(CreateSaleRequest request)
    {
        decimal subTotal = 0;
        var items = new List<SaleItem>();

        foreach (var itemReq in request.Items)
        {
            var product = await _db.Products.FindAsync(itemReq.ProductId)
                ?? throw new InvalidOperationException($"Product {itemReq.ProductId} not found");

            if (product.StockQuantity < itemReq.Quantity)
                throw new InvalidOperationException($"Insufficient stock for {product.Name}");

            var lineTotal = product.UnitPrice * itemReq.Quantity;
            subTotal += lineTotal;

            items.Add(new SaleItem
            {
                ProductId = product.Id,
                Quantity = itemReq.Quantity,
                UnitPrice = product.UnitPrice,
                TotalPrice = lineTotal
            });

            product.StockQuantity -= itemReq.Quantity;
        }

        // Attach any completed fuel transactions
        var fuelTransactions = new List<FuelTransaction>();
        if (request.FuelTransactionIds != null)
        {
            foreach (var ftId in request.FuelTransactionIds)
            {
                var ft = await _db.FuelTransactions
                    .Include(t => t.Pump)
                    .Include(t => t.FuelGrade)
                    .FirstOrDefaultAsync(t => t.Id == ftId)
                    ?? throw new InvalidOperationException($"Fuel transaction {ftId} not found");

                if (ft.Status != FuelTransactionStatus.Completed)
                    throw new InvalidOperationException($"Fuel transaction {ftId} is not completed");

                subTotal += ft.TotalAmount;
                fuelTransactions.Add(ft);
            }
        }

        const decimal taxRate = 0.20m;
        var taxAmount = Math.Round(subTotal * taxRate / (1 + taxRate), 2);

        var receiptNumber = $"R{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";

        var sale = new Sale
        {
            ReceiptNumber = receiptNumber,
            PaymentMethod = request.PaymentMethod,
            CashierName = request.CashierName,
            SubTotal = subTotal,
            TaxAmount = taxAmount,
            TotalAmount = subTotal,
            Status = SaleStatus.Completed,
            Items = items
        };

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();

        // Link fuel transactions to sale
        foreach (var ft in fuelTransactions)
        {
            ft.SaleId = sale.Id;
        }

        // Generate receipt
        var receipt = new Receipt
        {
            SaleId = sale.Id,
            Content = await BuildReceiptTextAsync(sale, fuelTransactions)
        };
        _db.Receipts.Add(receipt);

        await _db.SaveChangesAsync();

        return await GetSaleAsync(sale.Id) ?? throw new InvalidOperationException("Failed to retrieve created sale");
    }

    public async Task<SaleDto?> VoidSaleAsync(int id, VoidSaleRequest request)
    {
        var sale = await _db.Sales
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.FuelTransactions)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale == null) return null;
        if (sale.Status == SaleStatus.Voided)
            throw new InvalidOperationException("Sale is already voided");

        sale.Status = SaleStatus.Voided;
        sale.VoidReason = request.Reason;
        sale.VoidedAt = DateTime.UtcNow;

        // Restore stock
        foreach (var item in sale.Items)
        {
            if (item.Product != null)
                item.Product.StockQuantity += item.Quantity;
        }

        await _db.SaveChangesAsync();
        return await GetSaleAsync(id);
    }

    public async Task<string> GenerateReceiptAsync(int saleId)
    {
        var sale = await _db.Sales
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.FuelTransactions).ThenInclude(ft => ft.Pump)
            .Include(s => s.FuelTransactions).ThenInclude(ft => ft.FuelGrade)
            .FirstOrDefaultAsync(s => s.Id == saleId)
            ?? throw new InvalidOperationException($"Sale {saleId} not found");

        return await BuildReceiptTextAsync(sale, sale.FuelTransactions.ToList());
    }

    private static Task<string> BuildReceiptTextAsync(Sale sale, IList<FuelTransaction> fuelTransactions)
    {
        var lines = new List<string>
        {
            "========================================",
            "        FORECOURT EPOS SYSTEM",
            "========================================",
            $"Receipt: {sale.ReceiptNumber}",
            $"Date:    {sale.Timestamp:dd/MM/yyyy HH:mm:ss}",
            $"Cashier: {sale.CashierName ?? "N/A"}",
            "----------------------------------------"
        };

        if (fuelTransactions.Any())
        {
            lines.Add("FUEL:");
            foreach (var ft in fuelTransactions)
            {
                lines.Add($"  Pump {ft.Pump?.PumpNumber} {ft.FuelGrade?.Name}");
                lines.Add($"  {ft.VolumeLitres:F3}L @ {ft.UnitPricePerLitre:C}/L   {ft.TotalAmount:C}");
            }
        }

        if (sale.Items.Any())
        {
            lines.Add("SHOP ITEMS:");
            foreach (var item in sale.Items)
            {
                lines.Add($"  {item.Product?.Name ?? "Product"}");
                lines.Add($"  {item.Quantity} x {item.UnitPrice:C}           {item.TotalPrice:C}");
            }
        }

        lines.Add("----------------------------------------");
        lines.Add($"Sub Total:                     {sale.SubTotal:C}");
        lines.Add($"VAT (20%):                     {sale.TaxAmount:C}");
        lines.Add($"TOTAL:                         {sale.TotalAmount:C}");
        lines.Add($"Payment:                       {sale.PaymentMethod}");
        lines.Add("========================================");
        lines.Add("        Thank you for your visit!");
        lines.Add("========================================");

        return Task.FromResult(string.Join("\n", lines));
    }
}
