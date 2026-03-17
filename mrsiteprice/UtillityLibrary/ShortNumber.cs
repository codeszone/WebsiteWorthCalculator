using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace mrsiteprice.UtillityLibrary
{
    public class ShortNumber
    {
        public string getShortPrice(double price)
        {
            if (price < 0) {
                return "0";
            }
            double tmp = price;
            Int64 i = 0;
            while (tmp >= 10) {
			tmp = Math.Round(tmp / 10);
			i++;
            }
            double mod = Math.Pow(10,i - (i % 3));
            return string.Format("{0}{1}", Math.Round(price / mod,2, MidpointRounding.AwayFromZero), getShortWordByZeroCount(i));
        }
        protected string getShortWordByZeroCount(Int64 cnt)
        {
            if (cnt < 3)
            {
                return null;
            }
            else if (cnt >= 3 && cnt <= 5)
            {
                return "K";
            }
            else if (cnt >= 6 && cnt <= 8)
            {
                return "MIL";
            }
            else if (cnt >= 9 && cnt <= 11)
            {
                return "BIL";
            }
            else if (cnt >= 12 && cnt <= 14)
            {
                return "TRL";
            }
            else
            {
                return "o.O";
            }
        }

    }
}