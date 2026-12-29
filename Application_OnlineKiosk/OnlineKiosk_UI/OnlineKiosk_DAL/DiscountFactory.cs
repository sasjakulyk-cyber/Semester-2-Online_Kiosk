using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineKiosk_Logic.Interfaces;
using OnlineKiosk_Logic.Data;

namespace OnlineKiosk_DAL
{
    internal class DiscountFactory
    {
        public static IDiscountCalc CreateDiscountCalc(int discountType,int discountPercent,int productId)
        {
            switch (discountType)
            {
                case 1:
                    return new WeeklyDiscount(discountPercent);
                case 2:
                    return new OnePlusOneDiscount(productId);
                default:
                    throw new ArgumentException("Invalid discount type");
            }
        }
    }
}
