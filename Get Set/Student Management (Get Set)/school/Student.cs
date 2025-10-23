using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management__Get_Set_.school
{
    internal class Student
    {
        private string _name;
        public string Name{
            get { return _name; }
            set 
            {
                if (!string.IsNullOrEmpty(value))
                {
                    _name = value;
                }
                else 
                {
                    _name = "Unknown";
                } 
                
            }
        
        }
        private int _age;
        public int Age
        {
            get { return _age; }
            set
            {
                if (value>100 || value < 0)
                {
                    _age = 0;
                    return;
                }
                _age = value;
            }
        }
        private double _grade;
        public double Grade
        {
            get { return _grade; }
            set
            {
                if (value <=100 && value >= 0)
                {
                    _grade = value;
                    
                    return;
                }
                _grade = 0;
            }
        }


        public Student(string name, int age, double grade)
        {
            Name=name;
            Age=age;
            Grade=grade;

        }
 public Student()
        {
            
        }
        public void GetInfo()
        {
            Console.WriteLine($"Name: {_name} ,Age:{_age} ,Grade: {_grade}");
        }






    }
}
