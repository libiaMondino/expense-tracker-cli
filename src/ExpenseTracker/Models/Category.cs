using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; private set; } = string.Empty;


        public Category() { }
        public Category(string name)
        {
            ModifyName(name);
        }
        public void ModifyName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required");
            Name = name.Trim();
        }
    }
}
