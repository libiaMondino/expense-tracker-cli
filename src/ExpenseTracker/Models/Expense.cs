using System;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ExpenseTracker.Models
{
	public class Expense
	{
		public int Id { get; set; }

		[JsonInclude]
		public string Description { get; private set; } = string.Empty;
		
		[JsonInclude]
		public decimal Amount { get; private set; }
		
		public DateTime Date { get; set; } = DateTime.Now;
		//public int CategoryId { get; set; } 

		public Expense() { }

		public Expense(string description, decimal amount)
		{
			ModifyDescription(description);
			ModifyAmount(amount);
		}

		public void ModifyDescription(string description)
		{
			if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required");
			Description = description.Trim();

		}
		public void ModifyAmount(decimal amount)
		{
			if (amount <= 0) throw new ArgumentException("Amount must be greater than zero");
			Amount = amount;

		}
	}
}
