using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using BusinessObjects;
using DataObjects;
using Services;

namespace HospitalTests
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Запуск модульных тестов для ИС «Больница»...");

            string testXmlPath = "test_hospital_data.xml";
            if (File.Exists(testXmlPath)) File.Delete(testXmlPath);

            try
            {
                TestValidationExceptions();
                TestHospitalWorkflowAndRoles(testXmlPath);

                Console.WriteLine("ВСЕ ТЕСТЫ УСПЕШНО ПРОЙДЕНЫ!");
            }
            finally
            {
                if (File.Exists(testXmlPath)) File.Delete(testXmlPath);
            }
        }

        static void TestValidationExceptions()
        {
            bool caughtEmptyName = false;
            try
            {
                var p = new Patient { FullName = "" };
            }
            catch (HospitalException)
            {
                caughtEmptyName = true;
            }
            Debug.Assert(caughtEmptyName, "Ошибка: пустое ФИО должно выбрасывать HospitalException");

            bool caughtZeroAge = false;
            try
            {
                var p = new Patient { FullName = "Иванов И.И.", Age = 0 };
            }
            catch (HospitalException)
            {
                caughtZeroAge = true;
            }
            Debug.Assert(caughtZeroAge, "Ошибка: возраст 0 должен выбрасывать HospitalException");

            Console.WriteLine("[OK] Тест 1: Мгновенная валидация и исключения работают корректно.");
        }

        static void TestHospitalWorkflowAndRoles(string xmlPath)
        {
            var dao = new XmlHospitalDao(xmlPath);
            var service = new HospitalService(dao);

            var patient = new Patient { FullName = "Петров Пётр", Age = 45, Phone = "123-45-67" };
            var dutyDoc = service.Doctors.First(d => d.IsDutyDoctor);

            service.AdmitPatient(patient, DepartmentType.Cardiology, "Стенокардия", dutyDoc);
            var record = service.GetAllRecords().First();
            Debug.Assert(record.AttendingDoctor.Department == DepartmentType.Cardiology, "Должен быть назначен кардиолог");

            var injection = new MedicationPrescription { Title = "Гепарин", IsInjection = true, QuantityOrDays = 5 };
            var ecg = new DiagnosticPrescription { Title = "ЭКГ сердца" };

            service.AddPrescription(record.Id, injection);
            service.AddPrescription(record.Id, ecg);

            var nurse = service.Nurses.First();
            var doctor = service.Doctors.First(d => !d.IsDutyDoctor);

            bool nurseBlockedFromDiagnostic = false;
            try
            {
                service.ExecutePrescription(record.Id, ecg.Id, nurse);
            }
            catch (HospitalException)
            {
                nurseBlockedFromDiagnostic = true;
            }
            Debug.Assert(nurseBlockedFromDiagnostic, "Медсестра не должна иметь права выполнять диагностику");

            service.ExecutePrescription(record.Id, injection.Id, nurse);
            service.ExecutePrescription(record.Id, ecg.Id, doctor);

            Debug.Assert(injection.Status == PrescriptionStatus.Completed, "Укол должен быть выполнен");
            Debug.Assert(ecg.Status == PrescriptionStatus.Completed, "ЭКГ должно быть выполнено");

            string summary = service.DischargePatient(record.Id);
            Debug.Assert(record.IsDischarged, "Пациент должен быть помечен как выписанный");
            Debug.Assert(summary.Contains("Петров Пётр") && summary.Contains("Гепарин"), "Эпикриз должен содержать данные пациента и лечения");

            var reloadedService = new HospitalService(new XmlHospitalDao(xmlPath));
            Debug.Assert(reloadedService.GetAllRecords().Count == 1, "Данные должны сохраняться и загружаться из XML");

            Console.WriteLine("[OK] Тест 2: Бизнес-логика больницы, права доступа, XML и выписка работают корректно.");
        }
    }
}
