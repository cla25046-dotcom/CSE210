using System;

namespace MultiBusinessTracker
{
    // Abstraction: shared contract for named records
    public abstract class BusinessEntity
    {
        public string Id { get; init; }
        public string Name { get; private set; }

        protected BusinessEntity(string name) { }

        public void Rename(string newName) { }

        public abstract string GetSummary();
    }
}