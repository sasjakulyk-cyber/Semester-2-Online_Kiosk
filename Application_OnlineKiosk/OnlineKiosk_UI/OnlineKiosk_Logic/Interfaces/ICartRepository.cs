using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineKiosk_Logic.Data;

namespace OnlineKiosk_Logic.Interfaces
{
    public interface ICartRepository
    {
        public int CompleteOrder(Cart cart, int? userId);
        public ProductVariant? GetProductVariantById(int id);
        public Dictionary<int, Product> GetProductsInCart(List<CartItem> cartItems);
    }
}
