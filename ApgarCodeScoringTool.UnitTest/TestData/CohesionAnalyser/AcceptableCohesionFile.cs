using System;
using System.Collections.Generic;

public class PoorCohesionClass
{
    private string employeeName;
    private double salary;
    private List<string> logMessages;

    public PoorCohesionClass()
    {
        logMessages = new List<string>();
    }

    // Employee management - uses only employeeName and salary
    public void SetEmployee(string name, double sal)
    {
        employeeName = name;
        salary = sal;
        Log("Employee set");
    }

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
}