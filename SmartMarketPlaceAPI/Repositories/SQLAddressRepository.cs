using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SmartMarketPlaceAPI.Repositories
{
    public class SQLAddressRepository : IAddressRepository
    {
        private readonly MarketDbContext dbContext;
        private readonly MarketAuthDbContext authContext;

        public SQLAddressRepository(MarketDbContext dbContext , MarketAuthDbContext authContext)
        {
            this.dbContext = dbContext;
            this.authContext = authContext;
        }
        public async Task<UserAddress?> AddUserAddressByUserIdAsync(string userId, UserAddress addUserAddressDto)
        {
            var userExist = await authContext.Users.AnyAsync(x => x.Id == userId);
            if (!userExist)
            {
                return null;
            }
            var defaultuserAddressExist = await dbContext.UserAddresses.FirstOrDefaultAsync(x => x.UserId == userId && x.IsDefault);
            if (defaultuserAddressExist != null)
            {
                addUserAddressDto.IsDefault = false;
            }
            else
            {
                addUserAddressDto.IsDefault = true;
            }
            addUserAddressDto.UserId = userId;
            await dbContext.UserAddresses.AddAsync(addUserAddressDto);
            await dbContext.SaveChangesAsync();
            return addUserAddressDto;
        }

        public async Task<List<UserAddress>?> GetUserAddressesByUserIdAsync(string userId)
        {
            var addresses = await dbContext.UserAddresses.Where(x => x.UserId == userId).ToListAsync();
            return addresses;
        }

        public async Task<UserAddress?> GetUserAddressByIdAsync(string userId, int id)
        {
            return await dbContext.UserAddresses
                .FirstOrDefaultAsync(x =>
                x.Id == id && x.UserId == userId);
        }

        public async Task<UserAddress?> UpdateUserAddressByIdAsync(string userId, int id, UserAddress userAddress)
        {
            var existingAddress = await dbContext.UserAddresses
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (existingAddress == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(userAddress.Street))
            {
                existingAddress.Street = userAddress.Street;
            }

            if (!string.IsNullOrWhiteSpace(userAddress.City))
            {
                existingAddress.City = userAddress.City;
            }

            if (!string.IsNullOrWhiteSpace(userAddress.State))
            {
                existingAddress.State = userAddress.State;
            }

            if (!string.IsNullOrWhiteSpace(userAddress.Country))
            {
                existingAddress.Country = userAddress.Country;
            }

            if (!string.IsNullOrWhiteSpace(userAddress.PostalCode))
            {
                existingAddress.PostalCode = userAddress.PostalCode;
            }

            await dbContext.SaveChangesAsync();

            return existingAddress;
        }

        public async Task<UserAddress?> GetDefaultAddressAsync(string userId)
        {
            return await dbContext.UserAddresses
                .FirstOrDefaultAsync(x => x.UserId == userId && x.IsDefault);
        }

        public async Task<(UserAddress? useraddress, string? error)> SetDefaultAddressAsync(string userId, int id)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var previousdefaultadress = await GetDefaultAddressAsync(userId);
                if (previousdefaultadress != null && previousdefaultadress.Id != id)
                {
                    previousdefaultadress.IsDefault = false;
                }
                var newdefaultadress = await dbContext.UserAddresses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
                if (newdefaultadress == null)
                {
                    return (null, "Address not found");
                }
                newdefaultadress.IsDefault = true;
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return (newdefaultadress, null);
            }
            catch(Exception ex)
            {
               await transaction.RollbackAsync();
               return (null, ex.Message);  
            }
        }

        public async Task<(UserAddress? useraddress , string? error)> DeleteUserAddressByIdAsync(string userId, int id)
        {
           
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var userAddress = await dbContext.UserAddresses
               .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
                if (userAddress == null)
                {
                    return (null, "Failed to delete user address");
                }

                if (userAddress.IsDefault)
                {
                    var anotherAddress = await dbContext.UserAddresses.OrderBy(x=>x.Id)
                        .FirstOrDefaultAsync(x => x.UserId == userId && x.Id != id);
                    if (anotherAddress != null)
                    {
                        anotherAddress.IsDefault = true;
                    }
                }

                dbContext.UserAddresses.Remove(userAddress);
                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                return (userAddress , null);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (null,ex.Message);
            }

        }
    }
}

