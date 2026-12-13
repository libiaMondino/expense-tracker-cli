using ExpenseTracker.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ExpenseTracker.Storage;
    public class JsonStorage<T> : IStorage<T> where T : class
    {
        private readonly string _route;
        private static readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
        };
        public JsonStorage(string route)
        {
            if (string.IsNullOrWhiteSpace(route)) throw new ArgumentException("Route is required");
            _route = route;
            VerifyDirectory();
           
        }
      
        public List<T> LoadJson()
        {
            List<T> listItems = [];
            if (File.Exists(_route))
            {
                string jsonContent = File.ReadAllText(_route);
                if (!string.IsNullOrWhiteSpace(jsonContent))
                {
                    listItems = JsonSerializer.Deserialize<List<T>>(jsonContent, _options) ?? [];
                }
            }
            return listItems;

        } 

        public void SaveJson(List<T> updatedListItems)
        { 
            var json = JsonSerializer.Serialize(updatedListItems, _options);
            File.WriteAllText(_route, json);
        }

        private void VerifyDirectory()
        {
            string? directory = Path.GetDirectoryName(_route);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }

