using System;
using System.Collections.Generic;
using System.Text;

using StudentRecords.App.Services;

namespace StudentRecords.Tests;

public class TestLogger : ILogger
{
    public List<string> Messages { get; } = new();

    public void Log(string message)
    {
        Messages.Add(message);
    }

}