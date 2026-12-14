using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace BusinessManagerApp
{
    public class BusinessTracker
    {
        private readonly Dictionary<string, Business> _businesses =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly string _filePath =
            Path.Combine(AppContext.BaseDirectory, "businesses.json");

        public IEnumerable<Business> AllBusinesses => _businesses.Values;

        public Business GetOrCreateBusiness(string businessName)
        {
            if (string.IsNullOrWhiteSpace(businessName))
            {
                throw new ArgumentException("Business name cannot be empty.", nameof(businessName));
            }

            string name = businessName.Trim();
            if (!_businesses.TryGetValue(name, out Business? business))
            {
                business = new Business(name);
                _businesses.Add(name, business);
            }

            return business;
        }

        public bool TryGetBusiness(string businessName, out Business? business)
        {
            if (string.IsNullOrWhiteSpace(businessName))
            {
                business = null;
                return false;
            }

            return _businesses.TryGetValue(businessName.Trim(), out business);
        }

        public void LoadFromJson()
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            Dictionary<string, Business>? businesses =
                JsonSerializer.Deserialize<Dictionary<string, Business>>(json, options);

            if (businesses == null)
            {
                return;
            }

            _businesses.Clear();
            foreach (KeyValuePair<string, Business> entry in businesses)
            {
                if (!string.IsNullOrWhiteSpace(entry.Key) && entry.Value != null)
                {
                    _businesses[entry.Key] = entry.Value;
                }
            }
        }

        public void SaveToJson()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_businesses, options);
            File.WriteAllText(_filePath, json);
        }
    }
}