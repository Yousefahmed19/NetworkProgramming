# 🗜️ Multi-threaded File Compression System

A client-server application for compressing files over a network using C# .NET 8.

## 📁 Project Structure

```
CompressionProject/
├── CompressionServer/      ← C# Console App (Server)
│   ├── Program.cs
│   └── CompressionServer.csproj
├── CompressionClient/      ← Windows Forms App (Client)
│   ├── Program.cs
│   ├── MainForm.cs
│   ├── MainForm.Designer.cs
│   └── CompressionClient.csproj
└── CompressionProject.sln
```

## ⚙️ How It Works

### Server (Console App)
- Listens on **TCP port 9000**
- Accepts **multiple simultaneous clients** using threads (`Thread` per client)
- **Protocol:**
  1. Client sends file size (8 bytes, `long`)
  2. Client sends raw file bytes
  3. Server compresses data using **GZip**
  4. Server sends compressed size (8 bytes, `long`)
  5. Server sends compressed bytes

### Client (Windows Forms)
- Browse and select any file
- Configure Server IP and Port
- Click **Send & Compress** to upload and receive compressed file
- Displays original size, compressed size, and space saved %
- Saves compressed file as `<original_filename>.gz`

## 🚀 Running the Project

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Windows OS (for the WinForms client)

### Step 1 – Start the Server
```bash
cd CompressionServer
dotnet run
```

### Step 2 – Start the Client
```bash
cd CompressionClient
dotnet run
```

Or open `CompressionProject.sln` in **Visual Studio 2022** and run both projects.

## 🧵 Multi-threading

Each client connection is handled in a **dedicated background thread**, allowing the server to serve multiple clients simultaneously without blocking.

```csharp
Thread clientThread = new Thread(() => HandleClient(client, clientId));
clientThread.IsBackground = true;
clientThread.Start();
```

## 📦 Compression

Uses `System.IO.Compression.GZipStream` — part of the .NET standard library, no external packages needed.

## 📸 Screenshot

![Client UI](.github/screenshot.png)

---
Made with C# .NET 8 | Console Server + Windows Forms Client
