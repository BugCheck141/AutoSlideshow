# AutoSlideshow

AutoSlideshow is a Windows desktop application for automatically displaying images as a slideshow. It scans directories for images, updates the slideshow in real-time, and provides utilities for image handling.

## Features
- Automatic scanning of folders for images
- Real-time updates when images are added or removed
- Efficient image loading and display
- Windows 10+ support (.NET 8)

## Getting Started

### Prerequisites
- Windows 10 or later
- .NET 8 SDK

### Build and Run
1. Clone the repository:
   ```powershell
   git clone <your-repo-url>
   ```
2. Open the solution `AutoSlideshow.sln` in Visual Studio.
3. Build and run the project.

### Publish
To create a standalone executable:
```powershell
# From the project directory
dotnet publish -c Release -r win-x64 --self-contained true
```
The output will be in `AutoSlideshow/bin/Release/net8.0-windows10.0.26100.0/publish/`.

## Project Structure
- `Program.cs` — Main entry point
- `ImageUtil.cs` — Image processing utilities
- `Scanner.cs` — Directory scanning logic
- `Updater.cs` — Handles real-time updates

## Contributing
Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

## License
This project is licensed under the MIT License.
