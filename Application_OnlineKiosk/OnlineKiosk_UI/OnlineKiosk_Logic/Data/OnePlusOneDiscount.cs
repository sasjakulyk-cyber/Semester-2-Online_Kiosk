using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using OnlineKiosk_Logic.Interfaces;

namespace OnlineKiosk_Logic.Data
{
    public class OnePlusOneDiscount : IDiscountCalc
    {
        private int productId;
        public OnePlusOneDiscount(int productId)
        {
            this.productId = productId;
        }
        public decimal CalculateDiscount(Product product)
        {
            return 0m;
        }
    }
}
