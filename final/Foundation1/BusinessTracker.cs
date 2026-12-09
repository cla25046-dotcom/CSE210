using System;
using System.Collections.Generic;

namespace MultiBusinessTracker
{
    // Encapsulation: multi-business management and persistence
    public class BusinessTracker
    {
        private readonly Dictionary<string, Business> _businesses = new(StringComparer.OrdinalIgnoreCase);

        public IEnumerable<Business> AllBusinesses => _businesses.Values;

        public Business GetOrCreateBusiness(string businessName) => throw new NotImplementedException();
        public bool TryGetBusiness(string businessName, out Business? business) => throw new NotImplementedException();
        public void SaveToJson(string filePath) { }
    }
}