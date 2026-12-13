using System.Collections.Generic;
using BusinessObjects;

namespace DataObjects
{
    public interface IHospitalDao
    {
        List<MedicalRecord> LoadRecords();
        void SaveRecords(List<MedicalRecord> records);
    }
}
