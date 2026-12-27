using Microsoft.AspNetCore.Mvc;
using AdventureWorksWebAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace AdventureWorksWebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ShoppingCartController : ControllerBase
    {
        private readonly AdventureWorks2019Context _context;

        public ShoppingCartController(AdventureWorks2019Context context)
        {
            this._context = context;
        }

        [HttpGet()]
        [Description("GetShoppingCartItemsByID")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Product))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetShoppingCartItemsByID(string shoppingCartID)
        {
            List<ShoppingCartItem> shoppingCartItems = _context.ShoppingCartItems
                                                        .Include(p => p.Product)
                                                            .ThenInclude(ph => ph.ProductProductPhotos)
                                                            .ThenInclude(s => s.ProductPhoto)
                                                        .Where(f => f.ShoppingCartId == shoppingCartID)
                                                        .ToList();

            return shoppingCartItems == null ? NotFound() : Ok(shoppingCartItems);
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> CreateShoppingCartItem(string? shoppingCartID, int productID, int? quantity)
        {
            try
            {
                string cartId = string.Empty;
                if (string.IsNullOrWhiteSpace(shoppingCartID))
                {
                    cartId = await CreateNewShoppingCartAsync();
                }
                else
                {
                    cartId = shoppingCartID;
                }

                int itemQuantity = quantity ?? 1;

                ShoppingCartItem _item = new ShoppingCartItem()
                {
                    ShoppingCartId = cartId,                   
                   // DateCreated = DateTime.Now,
                    Quantity = itemQuantity,
                    ProductId = productID
                };

                await _context.ShoppingCartItems.AddAsync(_item);
                await _context.SaveChangesAsync();

                return Ok(cartId);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Description("Remove a shopping cart item from the specified cart.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveShoppingCartItem(
            int shoppingCartItemID,
            string shoppingCartID,
            CancellationToken cancellationToken)
        {
            ShoppingCartItem? item = await _context.ShoppingCartItems
                .SingleOrDefaultAsync(
                    shoppingCartItem => shoppingCartItem.ShoppingCartItemId == shoppingCartItemID
                        && shoppingCartItem.ShoppingCartId == shoppingCartID,
                    cancellationToken);

            if (item is null)
            {
                return NotFound();
            }

            _context.ShoppingCartItems.Remove(item);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
       
        private async Task<string> CreateNewShoppingCartAsync()
        {
            var newShoppingCartID = Guid.NewGuid().ToString();
            await _context.ShoppingCarts.AddAsync(new ShoppingCart()
            {
                ShoppingCartId = newShoppingCartID,
                DateCreated = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return newShoppingCartID;
        }
    }
}
