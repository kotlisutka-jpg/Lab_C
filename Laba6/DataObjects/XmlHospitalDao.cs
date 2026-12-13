using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using BusinessObjects;

namespace DataObjects
{
    public class XmlHospitalDao : IHospitalDao
    {
        private readonly string _filePath;

        public XmlHospitalDao(string filePath = "hospital_data.xml")
        {
            _filePath = filePath;
        }

        public List<MedicalRecord> LoadRecords()
        {
            if (!File.Exists(_filePath))
            {
                return new List<MedicalRecord>();
            }

            try
            {
                var serializer = new XmlSerializer(typeof(List<MedicalRecord>));
                using (var reader = new StreamReader(_filePath))
                {
                    return (List<MedicalRecord>)serializer.Deserialize(reader) ?? new List<MedicalRecord>();
                }
            }
            catch (Exception)
            {
                return new List<MedicalRecord>();
            }
        }

        public void SaveRecords(List<MedicalRecord> records)
        {
            var serializer = new XmlSerializer(typeof(List<MedicalRecord>));
            using (var writer = new StreamWriter(_filePath))
            {
                serializer.Serialize(writer, records);
            }
        }
    }
}
