using ExpenseTracker.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using ExpenseTracker.Storage;
using ExpenseTracker.Models;
namespace ExpenseTracker.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IStorage<Category> _storage;
        public CategoryService(IStorage<Category> storage)
        {
            _storage = storage; // Ver el tema de las rutas
        }
        public void AddCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName)) throw new ArgumentException("Category name is required");
            
            var categories = _storage.LoadJson();

            categoryName = categoryName.Trim();
            var isRepeated = categories.Any( c => c.Name.Equals(categoryName,StringComparison.OrdinalIgnoreCase));
            if (isRepeated) throw new InvalidOperationException($"{categoryName} already exists.");

            int id = GenerateNextId(categories);
            var newCategory = new Category(categoryName) { Id = id };

            categories.Add(newCategory);
            _storage.SaveJson(categories);
            
        }
        private int GenerateNextId(List<Category> categories)
        {
            var id = 1;
            if (categories.Count == 0) return id;
            id = categories.Max(c => c.Id) + 1;
            return id;
            // Another option: return categories.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1;
        }
    }
}
