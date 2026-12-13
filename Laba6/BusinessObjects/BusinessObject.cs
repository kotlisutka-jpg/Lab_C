using System;
using System.Collections.Generic;

namespace BusinessObjects
{
    public abstract class BusinessObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        private readonly List<BusinessRule> _rules = new List<BusinessRule>();

        protected void AddRule(BusinessRule rule)
        {
            _rules.Add(rule);
        }
        
        protected void ValidateProperty(string propertyName)
        {
            foreach (var rule in _rules)
            {
                if (rule.Property == propertyName && !rule.Validate(this))
                {
                    throw new HospitalException(rule.Error);
                }
            }
        }
    }
}
