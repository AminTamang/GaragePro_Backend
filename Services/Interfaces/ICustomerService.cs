using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface ICustomerService
{
    Task<(bool Success, string Message, CustomerResponse? Data)> RegisterAsync(CustomerRegisterRequest request);
    Task<CustomerResponse?> GetByIdAsync(int id);
    Task<IEnumerable<CustomerResponse>> SearchCustomersAsync(string? query);
    Task<(bool Success, string Message, CustomerResponse? Data)> UpdateAsync(int id, UpdateCustomerRequest request);
    Task<(bool Success, string Message, VehicleResponse? Data)> AddVehicleAsync(int customerId, AddVehicleRequest request);
    Task<(bool Success, string Message, VehicleResponse? Data)> UpdateVehicleAsync(int customerId, string vehiclePlate, UpdateVehicleRequest request);
}
