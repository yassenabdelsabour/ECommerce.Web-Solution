using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProdustModule;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataIntializer : IDataIntializer
    {
        private readonly StoreDbContext _dbContext;
        public DataIntializer(StoreDbContext DbContext) 
        {
            _dbContext = DbContext;
        }
        public async Task IntializeAsync()
        {
            try
            {
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasTypes = await _dbContext.ProductTypes.AnyAsync();
                if (HasBrands && HasTypes && HasProducts) return;

                if (!HasBrands)
                {
                   await SeedDataFromJsonAsync<ProductBrand,int>("brands.json", _dbContext.ProductBrands);
                }
                if (!HasTypes)
                {
                   await SeedDataFromJsonAsync<ProductType,int>("types.json", _dbContext.ProductTypes);
                }
                await _dbContext.SaveChangesAsync();

                if (!HasProducts)
                {
                   await SeedDataFromJsonAsync<Product,int>("products.json", _dbContext.Products);
                }
               await _dbContext.SaveChangesAsync();
            }
           
            catch (Exception ex)
            {
                Console.WriteLine($"Data Saad Is Faild :{ex.Message}");
            }
        }

        private async Task SeedDataFromJsonAsync<T,TKey>( string FileName , DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            var FilePath = @"..\E Commerce.Persistence\Data\DataSeed\JsonFiles\"+FileName;

            if (!File.Exists(FilePath)) throw new FileNotFoundException($"File {FileName} Is Not Exists");

            try
            {
               using var dataStreams = File.OpenRead(FilePath);
                var Data = await JsonSerializer.DeserializeAsync<List<T>>(dataStreams, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });
                if (Data != null)
                {
                    await dbset.AddRangeAsync(Data);
                    
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error While Reading Json File :{ex.Message}");
            }

        }
       

    }
}
