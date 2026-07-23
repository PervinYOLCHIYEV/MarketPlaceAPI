using System.Net.WebSockets;
using Microsoft.EntityFrameworkCore;
using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Model.Domain;

namespace SmartMarketPlaceAPI.Repositories
{
    public class SQLCartRepository : ICartRepository
    {
        private readonly MarketDbContext dbContext;

        public SQLCartRepository(MarketDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        //Add to Cart
        public async Task<(Cart? cart, string? error)> AddToCartAsync(CartItem item ,  string userId)
        {
            var cart = await GetCartAsync(userId);
            if(cart == null)
            {
                cart = await CreateCartAsync(userId);
            }
            if (item.Quantity <= 0)
            {
                return (null, "Quantity must be greater than zero");
            }
            var product =await dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
            if(product==null)
            {
                return (null, "Product does not exist");
            }
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existingItem != null)
            {
                    if(existingItem.Quantity + item.Quantity <= product.Quantity)
                        {
                            existingItem .Quantity += item.Quantity;
                            await dbContext.SaveChangesAsync();
                            return (cart, null);
                        }
               return (null, "Not enough stock available");
            }
            else
            {
                if(item.Quantity > product.Quantity)
                {
                    return (null, "Not enough stock available");
                }
                var newitem = new CartItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    CartId = cart.Id,
                };
                cart.Items.Add(newitem);
                await dbContext.SaveChangesAsync();
                return (cart, null);
            }

        }

        //Delete Existing Cart 
        public async Task<string?> DeleteCartAsync(string userId)
        {
            var existingCart=await dbContext.Carts.Include(c => c.Items).FirstOrDefaultAsync(x=>x.UserId == userId);
            if (existingCart != null)
            {
                dbContext.Carts.Remove(existingCart);
                await dbContext.SaveChangesAsync();
                return ("Cart deleted succesfully");
            }
            else
            {
                return null;
            }
        }

        public async Task<Cart?> GetCartAsync(string userId)
        {
            var cart = await dbContext.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(c => c.UserId == userId);
            return cart;
        }


        public async Task<Cart> CreateCartAsync(string userId)
        {
            var cart = new Cart
            {
                UserId = userId 
            };
            await dbContext.Carts.AddAsync(cart);
            await dbContext.SaveChangesAsync();
            return cart;
        }
        //Remove item from cart
        public async Task<(Cart? cart, string? error)> RemoveFromCartAsync(CartItem item, Cart cart)
        {
            var itemToRemove = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);

            if (itemToRemove == null)
            {
                return (null, "Item not found in cart");
            }

            cart.Items.Remove(itemToRemove);

            await dbContext.SaveChangesAsync();

            return (cart, null);
        }

        //Update quantity of Cart Item
        public async Task<(Cart? cart, string? error)> UpdateCartItemAsync(CartItem item, Cart cart)
        {
            var product = await dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
            if (product == null)
            {
                return (null, "Product does not exist");
            }
            if (item.Quantity <= 0)
            {
                return (null, "Quantity must be greater than zero");
            }
            var itemToUpdate = cart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (itemToUpdate == null)
            {
                if (item.Quantity <= product.Quantity)
                {

                    var newitem = new CartItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        CartId = cart.Id,
                    };
                    cart.Items.Add(newitem);
                    await dbContext.SaveChangesAsync();
                    return (cart, null);
                }
                return (null, "Not enough stock available");
            }
            else
            {
                if(item.Quantity <= product.Quantity)
                {
                    itemToUpdate.Quantity = item.Quantity;
                    await dbContext.SaveChangesAsync();
                    return (cart, null);
                }

                return (null, "Not enough stock available");
            }
        }

    }
}
