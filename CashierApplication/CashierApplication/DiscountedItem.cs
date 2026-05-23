using System;

namespace ItemNamespace
{
	public class DiscountedItem : Item
	{
		private double item_discount;
		private double discounted_price;
		private double payment_amount;
		private double change;

		public DiscountedItem(string name, double price, int quantity, double discount)
			: base(name, price, quantity)
		{
			item_discount = discount;
		}

		public override double getTotalPrice()
		{
			double discountRate = item_discount * 0.01;
			discounted_price = item_price - (discountRate * item_price);
			return discounted_price * item_quantity;
		}

		public override void setPayment(double amount)
		{
			payment_amount = amount;
		}

		public double getChange()
		{
			change = payment_amount - getTotalPrice();
			return change;
		}
	}
}