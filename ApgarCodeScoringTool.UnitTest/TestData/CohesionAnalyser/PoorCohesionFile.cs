using System;
using System.Collections.Generic;

public class PoorCohesionClass
{
    // Multiple unrelated fields
    private int numberValue;
    private string employeeName;
    private double salary;
    private List<string> logMessages;

    public PoorCohesionClass()
    {
        logMessages = new List<string>();
    }

    // Math operation - uses only numberValue
    public void SquareNumber()
    {
        numberValue = numberValue * numberValue;
        Log("Squared the number");
    }

    public int GetNumber() => numberValue;

    // Employee management - uses only employeeName and salary
    public void SetEmployee(string name, double sal)
    {
        employeeName = name;
        salary = sal;
        Log("Employee set");
    }

    public string GetEmployeeInfo() => $"{employeeName}: {salary:C}";

    // Logging - uses only logMessages
    public void Log(string message)
    {
        logMessages.Add($"{DateTime.Now}: {message}");
    }

    public void PrintLogs()
    {
        foreach (var msg in logMessages)
            Console.WriteLine(msg);
    }

    // Unrelated utility - uses nothing
    public void PrintHello()
    {
        Console.WriteLine("Hello World!");
        Log("Printed hello");
    }
}