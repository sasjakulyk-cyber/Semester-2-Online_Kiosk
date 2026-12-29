using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineKiosk_Logic.Interfaces;

namespace OnlineKiosk_Logic.Data
{
    public class WeeklyDiscount : IDiscountCalc
    {
        private int discountPercent;
        public WeeklyDiscount(int discountPercent)
        {
            this.discountPercent = discountPercent;
        }
        public decimal CalculateDiscount(Product product)
        {
            return 0m;
        }
    }
}
