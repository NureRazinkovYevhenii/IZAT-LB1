using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace ConsoleApp2;
public class CalculatorTests
{
    public static IEnumerable<object[]> GetCsvData()
    {
        var lines = File.ReadAllLines("testdata.csv");

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("ID"))
                continue;

            var parts = line.Split(';');

            string testId = parts[0];
            string[] args = parts[1].Split('|');
            string expected = parts[2];

            yield return new object[] { testId, args, expected };
        }
    }

    [Theory]
    [MemberData(nameof(GetCsvData))]
    public void Main_WithCsvData_PrintsExpectedResult(string testId, string[] args, string expectedOutput)
    {
        using var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        Program.Main(args);

        var output = stringWriter.ToString().Trim();

        Assert.Equal(expectedOutput, output);
    }
}