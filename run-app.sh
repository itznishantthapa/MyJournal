#!/bin/bash

# MyJournal - MAUI Desktop App Run Script
# Use this to run your journal app for presentations

echo "Starting MyJournal..."
echo ""

cd "/Volumes/ext-ssd/Application Development/appdev/MyJournal"

# Use Microsoft's .NET SDK (required for MAUI)
/usr/local/share/dotnet/dotnet run -f net10.0-maccatalyst

echo ""
echo "MyJournal has closed"
