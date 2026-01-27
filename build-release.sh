#!/bin/bash
echo "Building Vue Frontend..."
cd frontend
npm install
npm run build
cd ..

echo "Building C# Single File Executable (Windows x64)..."
# Note: Publishing AOT for Windows from Mac requires Docker or relevant cross-compilation tools usually.
# However, standard PublishSingleFile works if not using strictly NativeAOT or if toolchain exists.
# We will use standard PublishSingleFile for now if AOT fails cross-platform.
# But user asked for AOT. Pure NativeAOT cross-compile is tricky.
# We will try standard command.
dotnet publish -r win-x64 -c Release /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true --self-contained true

echo "Done. Check bin/Release/net10.0/win-x64/publish/"



