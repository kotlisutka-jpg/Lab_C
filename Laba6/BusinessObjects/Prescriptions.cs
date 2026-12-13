using System;
using System.Xml.Serialization;

namespace BusinessObjects
{
    public enum PrescriptionStatus
    {
        Assigned,
        Completed
    }

    [XmlInclude(typeof(MedicationPrescription))]
    [XmlInclude(typeof(DiagnosticPrescription))]
    [XmlInclude(typeof(PreventivePrescription))]
    public abstract class Prescription : BusinessObject
    {
        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                ValidateProperty(nameof(Title));
            }
        }

        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Assigned;
        public string PerformedBy { get; set; }
        public DateTime? CompletedDate { get; set; }

        protected Prescription()
        {
            AddRule(new ValidateRequired(nameof(Title), "Название назначения обязательно."));
        }

        public abstract bool CanBePerformedBy(MedicalStaff staff);
        public abstract string GetDetails();
    }

    public class MedicationPrescription : Prescription
    {
        public bool IsInjection { get; set; }
        public string Dosage { get; set; }

        private int _quantityOrDays;
        public int QuantityOrDays
        {
            get => _quantityOrDays;
            set
            {
                _quantityOrDays = value;
                ValidateProperty(nameof(QuantityOrDays));
            }
        }

        public MedicationPrescription()
        {
            AddRule(new ValidatePositiveNumber(nameof(QuantityOrDays), "Количество инъекций или дней приёма должно быть > 0."));
        }

        public override bool CanBePerformedBy(MedicalStaff staff) => staff is Nurse;

        public override string GetDetails()
        {
            string type = IsInjection ? $"Инъекции ({QuantityOrDays} шт.)" : $"Таблетки ({Dosage}, {QuantityOrDays} дн.)";
            return $"[Медикаменты] {Title} — {type} | Статус: {Status}";
        }
    }

    public class DiagnosticPrescription : Prescription
    {
        public string ResultNotes { get; set; }

        public override bool CanBePerformedBy(MedicalStaff staff) => staff is Doctor;

        public override string GetDetails()
        {
            return $"[Диагностика] {Title} | Статус: {Status}";
        }
    }

    public class PreventivePrescription : Prescription
    {
        private int _sessionsCount;
        public int SessionsCount
        {
            get => _sessionsCount;
            set
            {
                _sessionsCount = value;
                ValidateProperty(nameof(SessionsCount));
            }
        }

        public PreventivePrescription()
        {
            AddRule(new ValidatePositiveNumber(nameof(SessionsCount), "Количество сеансов должно быть > 0."));
        }

        public override bool CanBePerformedBy(MedicalStaff staff) => staff is Doctor;

        public override string GetDetails()
        {
            return $"[Профилактика] {Title} ({SessionsCount} сеансов) | Статус: {Status}";
        }
    }
}
