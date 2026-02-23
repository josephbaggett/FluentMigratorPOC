Param (
	#only pass in the working script directory if the script may be executed different from where the package may be used, which is the case with Octopus Deploy
	[Parameter(Mandatory=$False)]
	[string]$basePackageDirectory = '',
	[Parameter(Mandatory=$False)]
	[string]$dotNetExePath = 'C:\Program Files\dotnet\dotnet.exe'
)

Write-Host "Base Package Directory: $basePackageDirectory"
Write-Host "Invocation Directory: " + $(Get-Item $($MyInvocation.MyCommand.Path)).DirectoryName 

if ($basePackageDirectory.length -eq 0) {
    Write-Host "The base package directory was not set, so defaulting the local directory to be using the working directory"
    $basePackageDirectory = $(Get-Item $($MyInvocation.MyCommand.Path)).DirectoryName 
}

cls
Write-Output "Attempting to execute migrations.exe file"

Start-Process -FilePath $dotNetExePath -WorkingDirectory $basePackageDirectory -ArgumentList ' help'
Write-Output "dotnet help worked"

Write-Output "dotnet executing $basePackageDirectory\DatabaseMigrations.dll"

Start-Process -FilePath $dotNetExePath -WorkingDirectory "$basePackageDirectory" -ArgumentList ' DatabaseMigrations.dll' -Wait