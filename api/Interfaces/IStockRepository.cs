using System;
using api.Dtos.Stock;
using api.Helpers;
using api.Models;

namespace api.Repository;

public interface IStockRepository
{
    Task<List<Stock>> GetAllAsync(QueryObject query);
    Task<Stock?> GetByIdAsync(int id);
    Task<Stock> CreateAsync(Stock stock);
    Task<Stock?> UpdateAsync(int id, UpdateDtoRequest stockDto);
    Task<Stock?> DeleteAsync(int id);
    Task<bool> StockExists(int id);
    Task<Stock?> GetBySymbolAsync(string symbol);
}
