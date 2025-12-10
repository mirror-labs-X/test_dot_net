using System;
using System.IO;

public class FileManager
{
    private string baseDirectory = @"C:\AppData\Files\";

    public string ReadFile(string fileName)
    {
        // Vulnerability: User-controlled file path is concatenated without validation
        string filePath = baseDirectory + fileName;

        if (File.Exists(filePath))
        {
            return File.ReadAllText(filePath);
        }
        else
        {
            return "File not found.";
        }
    }
}

