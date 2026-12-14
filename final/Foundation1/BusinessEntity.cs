using System;

namespace BusinessManagerApp
{
    public abstract class BusinessEntity
    {
        private string _id;
        private string _name;

        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        protected BusinessEntity()
        {
            _id = Guid.NewGuid().ToString();
            _name = string.Empty;
        }

        protected BusinessEntity(string name)
        {
            _id = Guid.NewGuid().ToString();
            _name = name;
        }

        public virtual string GetSummary()
        {
            return $"{Name} (ID: {Id})";
        }
    }
}