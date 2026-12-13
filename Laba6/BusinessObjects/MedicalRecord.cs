using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessObjects
{
    public class MedicalRecord : BusinessObject
    {
        public Patient Patient { get; set; }
        public DepartmentType Department { get; set; }

        private string _primaryDiagnosis;
        public string PrimaryDiagnosis
        {
            get => _primaryDiagnosis;
            set
            {
                _primaryDiagnosis = value;
                ValidateProperty(nameof(PrimaryDiagnosis));
            }
        }

        public Doctor DutyDoctor { get; set; }
        public Doctor AttendingDoctor { get; set; }
        public DateTime AdmissionDate { get; set; } = DateTime.Now;
        public DateTime? DischargeDate { get; set; }
        public bool IsDischarged => DischargeDate.HasValue;

        public List<Prescription> Prescriptions { get; set; } = new List<Prescription>();

        public MedicalRecord()
        {
            AddRule(new ValidateRequired(nameof(PrimaryDiagnosis), "Первичный диагноз при поступлении обязателен."));
        }

        public string GenerateDischargeSummary()
        {
            var sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("           ВЫПИСНОЙ ЭПИКРИЗ               ");
            sb.AppendLine("==========================================");
            sb.AppendLine($"Пациент: {Patient?.FullName} (Возраст: {Patient?.Age})");
            sb.AppendLine($"Отделение: {Department}");
            sb.AppendLine($"Дата поступления: {AdmissionDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Дата выписки: {(DischargeDate ?? DateTime.Now):dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Диагноз: {PrimaryDiagnosis}");
            sb.AppendLine($"Дежурный врач: {DutyDoctor?.FullName}");
            sb.AppendLine($"Лечащий врач: {AttendingDoctor?.FullName}");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine("Проведённое лечение и процедуры:");
            
            foreach (var p in Prescriptions)
            {
                string executor = string.IsNullOrEmpty(p.PerformedBy) ? "Не выполнено" : $"Выполнил: {p.PerformedBy}";
                sb.AppendLine($" - {p.GetDetails()} ({executor})");
            }
            sb.AppendLine("==========================================");
            return sb.ToString();
        }
    }
}
