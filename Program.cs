using System;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace SerializationDemo
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double GPA { get; set; }

        public Student() { }

        public Student(int id, string name, double gpa)
        {
            Id = id;
            Name = name;
            GPA = gpa;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student(101, "Dominique", 3.85);

            // File paths
            string binaryFile = "student.bin";
            string xmlFile = "student.xml";
            string jsonFile = "student.json";

            // -------------------------------
            // Binary Serialization
            // -------------------------------
            SerializeBinary(student, binaryFile);
            Student binaryStudent = DeserializeBinary(binaryFile);

            Console.WriteLine("Binary Deserialized Object:");
            PrintStudent(binaryStudent);
            Console.WriteLine();

            // -------------------------------
            // XML Serialization
            // -------------------------------
            SerializeXml(student, xmlFile);
            Student xmlStudent = DeserializeXml(xmlFile);

            Console.WriteLine("XML Deserialized Object:");
            PrintStudent(xmlStudent);
            Console.WriteLine();

            // -------------------------------
            // JSON Serialization
            // -------------------------------
            SerializeJson(student, jsonFile);
            Student jsonStudent = DeserializeJson(jsonFile);

            Console.WriteLine("JSON Deserialized Object:");
            PrintStudent(jsonStudent);
            Console.WriteLine();

            Console.WriteLine("Files created successfully.");
        }

        // ===============================
        // Binary Serialization
        // ===============================
        static void SerializeBinary(Student student, string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(student.Id);
                writer.Write(student.Name);
                writer.Write(student.GPA);
            }
        }

        static Student DeserializeBinary(string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                int id = reader.ReadInt32();
                string name = reader.ReadString();
                double gpa = reader.ReadDouble();

                return new Student(id, name, gpa);
            }
        }

        
        // XML Serialization
        
        static void SerializeXml(Student student, string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Student));

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(fs, student);
            }
        }

        static Student DeserializeXml(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Student));

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                return (Student)serializer.Deserialize(fs);
            }
        }

        
        // JSON Serialization
        
        static void SerializeJson(Student student, string filePath)
        {
            string json = JsonSerializer.Serialize(student, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, json);
        }

        static Student DeserializeJson(string filePath)
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Student>(json);
        }

        
        // Helper Method
       
        static void PrintStudent(Student student)
        {
            Console.WriteLine($"Id   : {student.Id}");
            Console.WriteLine($"Name : {student.Name}");
            Console.WriteLine($"GPA  : {student.GPA}");
        }
    }
}