#!/bin/bash

# Set basePackageDirectory to current working directory
basePackageDirectory=$(pwd)
dotNetExePath="/usr/bin/dotnet"

echo "Base Package Directory: $basePackageDirectory"
echo "Invocation Directory: $(dirname "$(readlink -f "$0")")"

if [ -z "$dotNetExePath" ]; then
  echo "dotNetExePath is not set. Please make sure the .NET SDK is installed."
  exit 1
fi

clear
echo "Attempting to execute migrations.exe file"

"$dotNetExePath" --help
echo "dotnet help worked"

echo "dotnet executing $basePackageDirectory/DatabaseMigrations.dll"

"$dotNetExePath" "$basePackageDirectory/DatabaseMigrations.dll"
