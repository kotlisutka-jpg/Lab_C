using System;

namespace BusinessObjects
{
    public abstract class BusinessRule
    {
        public string Property { get; set; }
        public string Error { get; set; }

        protected BusinessRule(string property, string error)
        {
            Property = property;
            Error = error;
        }

        public abstract bool Validate(BusinessObject businessObject);

        protected object GetPropertyValue(BusinessObject businessObject) 
        {
            return businessObject.GetType().GetProperty(Property)?.GetValue(businessObject, null);
        }
    }

    public class ValidateRequired : BusinessRule
    {
        public ValidateRequired(string propertyName)
            : base(propertyName, $"Поле '{propertyName}' обязательно для заполнения.") { }

        public ValidateRequired(string propertyName, string errorMessage)
            : base(propertyName, errorMessage) { }

        public override bool Validate(BusinessObject businessObject)
        {
            var value = GetPropertyValue(businessObject)?.ToString();
            return !string.IsNullOrWhiteSpace(value);
        }
    }

    public class ValidatePositiveNumber : BusinessRule
    {
        public ValidatePositiveNumber(string propertyName, string errorMessage)
            : base(propertyName, errorMessage) { }

        public override bool Validate(BusinessObject businessObject)
        {
            var val = GetPropertyValue(businessObject);
            if (val is int i) return i > 0;
            if (val is double d) return d > 0;
            return false;
        }
    }
}
