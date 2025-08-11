using System;
using System.Collections.Generic;
using System.Linq;

namespace DCIT318_Assignments.Q2_Healthcare
{
    public class HealthSystemApp
    {
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();
        private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
            _patientRepo.Add(new Patient(1, "Alice Smith", 30, "F"));
            _patientRepo.Add(new Patient(2, "Bob Johnson", 45, "M"));
            _patientRepo.Add(new Patient(3, "Carol Aden", 27, "F"));

            _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Now.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Vitamin C", DateTime.Now.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Metformin", DateTime.Now.AddDays(-10)));
            _prescriptionRepo.Add(new Prescription(4, 3, "Ibuprofen", DateTime.Now.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(5, 2, "Atorvastatin", DateTime.Now.AddDays(-3)));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap.Clear();
            var all = _prescriptionRepo.GetAll();
            foreach (var p in all)
            {
                if (!_prescriptionMap.ContainsKey(p.PatientId))
                    _prescriptionMap[p.PatientId] = new List<Prescription>();
                _prescriptionMap[p.PatientId].Add(p);
            }
        }

        public void PrintAllPatients()
        {
            var patients = _patientRepo.GetAll();
            Console.WriteLine("\nPatients:");
            foreach (var p in patients) Console.WriteLine(p);
        }

        public void PrintPrescriptionsForPatient(int patientId)
        {
            Console.WriteLine($"\nPrescriptions for Patient ID {patientId}:");
            if (_prescriptionMap.TryGetValue(patientId, out var list))
            {
                foreach (var pres in list) Console.WriteLine(pres);
            }
            else
            {
                Console.WriteLine("No prescriptions found for this patient.");
            }
        }

        public void Run()
        {
            SeedData();
            BuildPrescriptionMap();
            PrintAllPatients();
            Console.WriteLine("\nEnter a patient ID to view prescriptions:");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                PrintPrescriptionsForPatient(id);
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
}