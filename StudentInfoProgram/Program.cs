// See https://aka.ms/new-console-template for more information


using System;

class Student
{
    public String Name;
    public int Age;
    public int Marks;
    public Student(String name, int age, int marks)
    {
        Name = name;
        Age = age;
        Marks = marks;
    }
    public string Grade()
    {
        if (Marks >= 90)
            return "A";
        else if (Marks >= 75)
            return "B";
        else if (Marks >= 50)
            return "C";
        else
            return "Fail";
    }
    public void Display()
    {
        Console.WriteLine("Student Details:");
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Marks: " + Marks);
        Console.WriteLine("Grade: " + Grade());
    }
}

class Demo
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of students:");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Enter Name: ");
            String name = Console.ReadLine();
            Console.WriteLine("Enter Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Marks: ");
            int marks = int.Parse(Console.ReadLine());
            Student student = new Student(name, age, marks);
            student.Display();
        }
    }
}
