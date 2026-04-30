using ForecourtEPOS.Client.Models;
using System.Net.Http.Json;

namespace ForecourtEPOS.Client.Services;

public class EposApiService
{
    private readonly HttpClient _http;

    public EposApiService(HttpClient http) => _http = http;

    // Fuel Grades
    public Task<IList<FuelGradeDto>?> GetFuelGradesAsync() =>
        _http.GetFromJsonAsync<IList<FuelGradeDto>>("api/fuelgrades");

    // Pumps
    public Task<IList<PumpDto>?> GetPumpsAsync() =>
        _http.GetFromJsonAsync<IList<PumpDto>>("api/pumps");

    public async Task<FuelTransactionSummaryDto?> AuthorisePumpAsync(int pumpId)
    {
        var response = await _http.PostAsync($"api/pumps/{pumpId}/authorise", null);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<FuelTransactionSummaryDto>()
            : null;
    }

    public async Task<FuelTransactionSummaryDto?> CompleteFuelDeliveryAsync(int pumpId, decimal volumeLitres)
    {
        var response = await _http.PostAsJsonAsync($"api/pumps/{pumpId}/complete", new { pumpId, volumeLitres });
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<FuelTransactionSummaryDto>()
            : null;
    }

    // Products
    public Task<IList<ProductDto>?> GetProductsAsync(string? search = null) =>
        _http.GetFromJsonAsync<IList<ProductDto>>($"api/products{(search != null ? $"?search={Uri.EscapeDataString(search)}" : "")}");

    public Task<ProductDto?> GetProductByBarcodeAsync(string barcode) =>
        _http.GetFromJsonAsync<ProductDto>($"api/products/barcode/{Uri.EscapeDataString(barcode)}");

    // Sales
    public Task<IList<SaleDto>?> GetSalesAsync(DateTime? from = null, DateTime? to = null)
    {
        var url = "api/sales";
        if (from.HasValue) url += $"?from={from.Value:O}";
        if (to.HasValue) url += $"{(from.HasValue ? "&" : "?")}to={to.Value:O}";
        return _http.GetFromJsonAsync<IList<SaleDto>>(url);
    }

    public async Task<SaleDto?> CreateSaleAsync(CreateSaleRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/sales", request);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<SaleDto>()
            : null;
    }

    public async Task<SaleDto?> VoidSaleAsync(int id, string reason)
    {
        var response = await _http.PostAsJsonAsync($"api/sales/{id}/void", new { reason });
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<SaleDto>()
            : null;
    }

    public async Task<string?> GetReceiptAsync(int saleId)
    {
        var result = await _http.GetFromJsonAsync<Dictionary<string, string>>($"api/sales/{saleId}/receipt");
        return result?.GetValueOrDefault("content");
    }

    // Shifts
    public Task<ShiftReportDto?> GetCurrentShiftAsync() =>
        _http.GetFromJsonAsync<ShiftReportDto>("api/reports/shift/current");

    public async Task<ShiftReportDto?> OpenShiftAsync(decimal openingFloat, string? openedBy)
    {
        var response = await _http.PostAsJsonAsync("api/reports/shift/open", new { openingFloat, openedBy });
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<ShiftReportDto>()
            : null;
    }

    public async Task<ShiftReportDto?> CloseShiftAsync(decimal closingFloat, string? closedBy)
    {
        var response = await _http.PostAsJsonAsync("api/reports/shift/close", new { closingFloat, closedBy });
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<ShiftReportDto>()
            : null;
    }

    public Task<IList<ShiftReportDto>?> GetShiftsAsync() =>
        _http.GetFromJsonAsync<IList<ShiftReportDto>>("api/reports/shifts");
}
