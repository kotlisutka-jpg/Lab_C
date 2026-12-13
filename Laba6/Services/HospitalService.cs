using System;
using System.Collections.Generic;
using System.Linq;
using BusinessObjects;
using DataObjects;

namespace Services
{
    public class HospitalService
    {
        private readonly IHospitalDao _dao;
        private List<MedicalRecord> _records;

        public List<Doctor> Doctors { get; }
        public List<Nurse> Nurses { get; }

        public HospitalService(IHospitalDao dao = null)
        {
            _dao = dao ?? new XmlHospitalDao();
            _records = _dao.LoadRecords();

            Doctors = new List<Doctor>
            {
                new Doctor { FullName = "Д-р Смирнов А.В. (Дежурный)", Position = "Дежурный врач", Department = DepartmentType.Therapy, IsDutyDoctor = true },
                new Doctor { FullName = "Д-р Ковалёва Е.С. (Кардиолог)", Position = "Кардиолог", Department = DepartmentType.Cardiology, IsDutyDoctor = false },
                new Doctor { FullName = "Д-р Новиков И.П. (Хирург)", Position = "Хирург", Department = DepartmentType.Surgery, IsDutyDoctor = false },
                new Doctor { FullName = "Д-р Морозова О.Д. (Невролог)", Position = "Невролог", Department = DepartmentType.Neurology, IsDutyDoctor = false },
                new Doctor { FullName = "Д-р Волков Д.М. (Терапевт)", Position = "Терапевт", Department = DepartmentType.Therapy, IsDutyDoctor = false }
            };

            Nurses = new List<Nurse>
            {
                new Nurse { FullName = "Медсестра Иванова М.И.", Position = "Процедурная медсестра", Department = DepartmentType.Therapy },
                new Nurse { FullName = "Медсестра Петрова А.К.", Position = "Палатная медсестра", Department = DepartmentType.Cardiology }
            };
        }

        public List<MedicalRecord> GetAllRecords() => _records;

        public string AdmitPatient(Patient patient, DepartmentType department, string diagnosis, Doctor dutyDoctor)
        {
            var attendingDoctor = Doctors.FirstOrDefault(d => !d.IsDutyDoctor && d.Department == department)
                                  ?? Doctors.First(d => !d.IsDutyDoctor);

            var record = new MedicalRecord
            {
                Patient = patient,
                Department = department,
                PrimaryDiagnosis = diagnosis,
                DutyDoctor = dutyDoctor,
                AttendingDoctor = attendingDoctor,
                AdmissionDate = DateTime.Now
            };

            _records.Add(record);
            _dao.SaveRecords(_records);
            return $"Пациент {patient.FullName} госпитализирован в отделение {department}.\nЛечащий врач: {attendingDoctor.FullName}";
        }

        public void AddPrescription(Guid recordId, Prescription prescription)
        {
            var record = _records.FirstOrDefault(r => r.Id == recordId)
                         ?? throw new HospitalException("Медкарта не найдена.");

            if (record.IsDischarged)
                throw new HospitalException("Нельзя добавлять назначения выписанному пациенту.");

            record.Prescriptions.Add(prescription);
            _dao.SaveRecords(_records);
        }

        public string ExecutePrescription(Guid recordId, Guid prescriptionId, MedicalStaff executor)
        {
            var record = _records.FirstOrDefault(r => r.Id == recordId)
                         ?? throw new HospitalException("Медкарта не найдена.");

            var prescription = record.Prescriptions.FirstOrDefault(p => p.Id == prescriptionId)
                               ?? throw new HospitalException("Назначение не найдено.");

            if (prescription.Status == PrescriptionStatus.Completed)
                throw new HospitalException("Это назначение уже выполнено.");

            if (!prescription.CanBePerformedBy(executor))
            {
                string requiredRole = prescription is MedicationPrescription ? "медицинская сестра" : "врач";
                throw new HospitalException($"Ошибка доступа: данное назначение может выполнить только {requiredRole}!");
            }

            prescription.Status = PrescriptionStatus.Completed;
            prescription.PerformedBy = executor.FullName;
            prescription.CompletedDate = DateTime.Now;

            _dao.SaveRecords(_records);
            return $"Назначение '{prescription.Title}' выполнено ({executor.FullName}).";
        }

        public string DischargePatient(Guid recordId)
        {
            var record = _records.FirstOrDefault(r => r.Id == recordId)
                         ?? throw new HospitalException("Медкарта не найдена.");

            record.DischargeDate = DateTime.Now;
            _dao.SaveRecords(_records);

            return record.GenerateDischargeSummary();
        }
    }
}
