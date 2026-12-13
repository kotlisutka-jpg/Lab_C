using System;

namespace BusinessObjects
{
    public enum DepartmentType
    {
        Cardiology,
        Surgery,
        Neurology,
        Therapy
    }

    public abstract class Person : BusinessObject
    {
        private string _fullName;
        public string FullName
        {
            get => _fullName;
            set
            {
                _fullName = value;
                ValidateProperty(nameof(FullName));
            }
        }

        protected Person()
        {
            AddRule(new ValidateRequired(nameof(FullName), "ФИО не может быть пустым."));
        }

        public override string ToString() => FullName;
    }

    public class Patient : Person
    {
        private int _age;
        public int Age
        {
            get => _age;
            set
            {
                _age = value;
                ValidateProperty(nameof(Age));
            }
        }

        public string Phone { get; set; }

        public Patient()
        {
            AddRule(new ValidatePositiveNumber(nameof(Age), "Возраст пациента должен быть больше 0."));
        }
    }

    public abstract class MedicalStaff : Person
    {
        public string Position { get; set; }
        public DepartmentType Department { get; set; }
    }

    public class Doctor : MedicalStaff
    {
        public bool IsDutyDoctor { get; set; }
    }

    public class Nurse : MedicalStaff
    {
    }
}
