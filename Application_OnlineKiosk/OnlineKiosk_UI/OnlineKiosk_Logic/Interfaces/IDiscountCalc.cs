using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineKiosk_Logic.Data;

namespace OnlineKiosk_Logic.Interfaces
{
    public interface IDiscountCalc
    {
        abstract decimal CalculateDiscount(Product product);
    }
}
