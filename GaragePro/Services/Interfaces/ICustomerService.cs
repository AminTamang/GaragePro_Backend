using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface ICustomerService
{
    Task<List<CustomerResponse>> GetAllAsync();
    Task<(bool Success, string Message, CustomerResponse? Data)> RegisterAsync(CustomerRegisterRequest request);
    Task<CustomerResponse?> GetByIdAsync(int id);
    Task<List<PurchaseHistoryResponse>> GetPurchaseHistoryAsync(int customerId);
    Task<List<ServiceHistoryResponse>> GetServiceHistoryAsync(int customerId);
    Task<(bool Success, string Message, CustomerResponse? Data)> UpdateAsync(int id, UpdateCustomerRequest request);
    Task<(bool Success, string Message, VehicleResponse? Data)> AddVehicleAsync(int customerId, AddVehicleRequest request);
    Task<(bool Success, string Message, VehicleResponse? Data)> UpdateVehicleAsync(int customerId, string vehiclePlate, UpdateVehicleRequest request);
}
