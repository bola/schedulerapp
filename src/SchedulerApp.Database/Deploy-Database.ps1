# Deploy WellnessSpa Database
# This PowerShell script deploys the WellnessSpa database to your SQL Server instance

param(
    [string]$ServerInstance = "DESKTOP-EIO2JN4\SQLEXPRESS01",
    [string]$DatabaseName = "SchedulerDB",
    [string]$ProjectPath = "WellnessSpa.Database.sqlproj",
    [string]$PublishProfile = "PublishProfiles\Local.publish.xml"
)

Write-Host "Starting WellnessSpa Database Deployment..." -ForegroundColor Green
Write-Host "Server: $ServerInstance" -ForegroundColor Yellow
Write-Host "Database: $DatabaseName" -ForegroundColor Yellow

try {
    # Check if SqlPackage is available
    $sqlPackage = Get-Command SqlPackage.exe -ErrorAction SilentlyContinue
    if (-not $sqlPackage) {
        Write-Host "SqlPackage.exe not found in PATH. Trying common locations..." -ForegroundColor Yellow
        
        $commonPaths = @(
            "${env:ProgramFiles}\Microsoft SQL Server\160\DAC\bin\SqlPackage.exe",
            "${env:ProgramFiles}\Microsoft SQL Server\150\DAC\bin\SqlPackage.exe",
            "${env:ProgramFiles(x86)}\Microsoft SQL Server\160\DAC\bin\SqlPackage.exe",
            "${env:ProgramFiles(x86)}\Microsoft SQL Server\150\DAC\bin\SqlPackage.exe"
        )
        
        foreach ($path in $commonPaths) {
            if (Test-Path $path) {
                $sqlPackage = $path
                Write-Host "Found SqlPackage at: $path" -ForegroundColor Green
                break
            }
        }
        
        if (-not $sqlPackage) {
            throw "SqlPackage.exe not found. Please install SQL Server Data Tools (SSDT) or SQL Server Management Studio."
        }
    } else {
        $sqlPackage = $sqlPackage.Source
    }

    # Test SQL Server connection
    Write-Host "Testing connection to SQL Server..." -ForegroundColor Yellow
    $connectionString = "Server=$ServerInstance;Database=master;Integrated Security=true;TrustServerCertificate=true;"
    
    try {
        $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
        $connection.Open()
        $connection.Close()
        Write-Host "Connection successful!" -ForegroundColor Green
    }
    catch {
        throw "Failed to connect to SQL Server: $_"
    }

    # Create database if it doesn't exist
    Write-Host "Checking if database exists..." -ForegroundColor Yellow
    $checkDbQuery = "SELECT database_id FROM sys.databases WHERE name = '$DatabaseName'"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    $command = New-Object System.Data.SqlClient.SqlCommand($checkDbQuery, $connection)
    $result = $command.ExecuteScalar()
    $connection.Close()

    if (-not $result) {
        Write-Host "Database '$DatabaseName' does not exist. Creating..." -ForegroundColor Yellow
        $createDbQuery = "CREATE DATABASE [$DatabaseName]"
        $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
        $connection.Open()
        $command = New-Object System.Data.SqlClient.SqlCommand($createDbQuery, $connection)
        $command.ExecuteNonQuery()
        $connection.Close()
        Write-Host "Database created successfully!" -ForegroundColor Green
    } else {
        Write-Host "Database '$DatabaseName' already exists." -ForegroundColor Green
    }

    # Build the database project
    Write-Host "Building database project..." -ForegroundColor Yellow
    $buildResult = & dotnet build $ProjectPath --configuration Release
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to build database project. Error: $buildResult"
    }
    Write-Host "Build successful!" -ForegroundColor Green

    # Deploy using SqlPackage if available, otherwise provide manual instructions
    if (Test-Path "bin\Release\WellnessSpa.Database.dacpac") {
        Write-Host "Deploying database using SqlPackage..." -ForegroundColor Yellow
        
        $deployConnectionString = "Server=$ServerInstance;Database=$DatabaseName;Integrated Security=true;TrustServerCertificate=true;"
        
        $deployArgs = @(
            "/Action:Publish",
            "/SourceFile:bin\Release\WellnessSpa.Database.dacpac",
            "/TargetConnectionString:$deployConnectionString",
            "/p:IncludeCompositeObjects=True"
        )
        
        & $sqlPackage $deployArgs
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "Database deployment completed successfully!" -ForegroundColor Green
        } else {
            throw "Database deployment failed with exit code: $LASTEXITCODE"
        }
    } else {
        Write-Host "DACPAC file not found. Using alternative deployment method..." -ForegroundColor Yellow
        
        # Alternative: Deploy using publish profile if Visual Studio is available
        if (Test-Path $PublishProfile) {
            Write-Host "Using publish profile for deployment..." -ForegroundColor Yellow
            # This would require MSBuild with SSDT targets
            Write-Host "Please use Visual Studio to publish using the profile: $PublishProfile" -ForegroundColor Cyan
        }
    }

    Write-Host "" -ForegroundColor White
    Write-Host "✓ Database deployment process completed!" -ForegroundColor Green
    Write-Host "✓ Connection String: Server=$ServerInstance;Database=$DatabaseName;Integrated Security=true;" -ForegroundColor Cyan
    Write-Host "" -ForegroundColor White

} catch {
    Write-Host "❌ Deployment failed: $_" -ForegroundColor Red
    Write-Host "" -ForegroundColor White
    Write-Host "Manual Deployment Instructions:" -ForegroundColor Yellow
    Write-Host "1. Open Visual Studio" -ForegroundColor White
    Write-Host "2. Load the WellnessSpa.Database.sqlproj project" -ForegroundColor White
    Write-Host "3. Right-click the project and select 'Publish...'" -ForegroundColor White
    Write-Host "4. Use the Local.publish.xml profile or create a new one with:" -ForegroundColor White
    Write-Host "   - Server: $ServerInstance" -ForegroundColor White
    Write-Host "   - Database: $DatabaseName" -ForegroundColor White
    Write-Host "5. Click 'Publish' to deploy the database" -ForegroundColor White
    exit 1
}