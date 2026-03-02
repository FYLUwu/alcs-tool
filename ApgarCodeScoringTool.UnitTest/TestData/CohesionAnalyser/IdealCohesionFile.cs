using System;
using System.Collections.Generic;

public class PoorCohesionClass
{
    private string employeeName;
    private double salary;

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
}