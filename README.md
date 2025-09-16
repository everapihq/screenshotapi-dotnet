# Screenshotbase .NET Client

C# client for the Screenshotbase API.

## Install

Once published to NuGet:
```bash
 dotnet add package Everapi.Screenshotbase
```

## Usage

```csharp
using System;
using System.Threading.Tasks;
using Screenshotbase;

class Program
{
    static async Task Main()
    {
        var client = new Client("YOUR-API-KEY");
        var status = await client.StatusAsync();
        Console.WriteLine(status);

        var img = await client.TakeAsync("https://bbc.com", format: "png", fullPage: true);
        System.IO.File.WriteAllBytes("screenshot.png", img);
    }
}

Docs: https://screenshotbase.com

License: MIT
