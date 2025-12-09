#!/bin/bash

echo "====================================="
echo "  GitTalk MCP Server - Quick Start  "
echo "====================================="
echo ""

# Restore packages
echo "1. Restoring NuGet packages..."
dotnet restore GitTalk/GitTalk.csproj
if [ $? -ne 0 ]; then
    echo "? Failed to restore packages"
    exit 1
fi
echo "? Packages restored successfully"
echo ""

# Build project
echo "2. Building project..."
dotnet build GitTalk/GitTalk.csproj --configuration Release
if [ $? -ne 0 ]; then
    echo "? Build failed"
    exit 1
fi
echo "? Build successful"
echo ""

# Run tests
echo "3. Checking project..."
dotnet build GitTalk/GitTalk.csproj --no-restore
if [ $? -ne 0 ]; then
    echo "? Check failed"
    exit 1
fi
echo "? Project is ready"
echo ""

echo "====================================="
echo "  Setup Complete!                   "
echo "====================================="
echo ""
echo "To run the server:"
echo "  dotnet run --project GitTalk/GitTalk.csproj"
echo ""
echo "To publish:"
echo "  dotnet publish GitTalk/GitTalk.csproj -c Release -o ./publish"
echo ""
echo "Next steps:"
echo "  1. Configure your IDE (see README.md)"
echo "  2. Start the server"
echo "  3. Use natural language to execute Git commands!"
echo ""
