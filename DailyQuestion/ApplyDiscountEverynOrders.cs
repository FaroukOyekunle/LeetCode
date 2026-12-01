using System;
using System.Collections.Generic;

namespace DailyQuestion
{
    public class ApplyDscountEverynOrders
    {

        public class Cashier
        {
            private readonly int discountPercentage;
            private readonly int customerIntervalForDiscount;
            private readonly Dictionary<int, int> priceByProductId;
            private int totalCustomersServed;

            public Cashier(int customerIntervalForDiscount, int discountPercentage, int[] productIds, int[] productPrices)
            {
                this.customerIntervalForDiscount = customerIntervalForDiscount;
                this.discountPercentage = discountPercentage;
                totalCustomersServed = 0;

                priceByProductId = new Dictionary<int, int>();

                for (int productIndex = 0; productIndex < productIds.Length; productIndex++)
                {
                    int currentProductId = productIds[productIndex];
                    int currentProductPrice = productPrices[productIndex];

                    priceByProductId[currentProductId] = currentProductPrice;
                }
            }

            public double GetBill(int[] purchasedProductIds, int[] purchasedQuantities)
            {
                totalCustomersServed++;

                double totalBillBeforeDiscount = 0;

                for (int purchasedProductIndex = 0; purchasedProductIndex < purchasedProductIds.Length; purchasedProductIndex++)
                {
                    int currentProductId = purchasedProductIds[purchasedProductIndex];
                    int purchasedQuantity = purchasedQuantities[purchasedProductIndex];

                    int currentProductUnitPrice = priceByProductId[currentProductId];

                    totalBillBeforeDiscount += currentProductUnitPrice * purchasedQuantity;
                }

                if (totalCustomersServed % customerIntervalForDiscount == 0)
                {
                    totalBillBeforeDiscount *= (100 - discountPercentage) / 100.0;
                }

                return totalBillBeforeDiscount;
            }
        }
    }

    /**
     * Your Cashier object will be instantiated and called as such:
     * Cashier obj = new Cashier(n, discount, products, prices);
     * double param_1 = obj.GetBill(product,amount);
     */
}