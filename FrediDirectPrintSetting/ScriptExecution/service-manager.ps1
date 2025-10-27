param(
    [ValidateSet("Install", "Uninstall")]
    [string]$Action,

    [string]$ServiceName,
    [string]$DisplayName = "",
    [string]$ExecutablePath = "",
    [string]$Description = "Default service description"
)

function Is-ServiceInstalled {
    return (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue) -ne $null
}

function Install-Service {
    if (-not (Test-Path $ExecutablePath)) {
        Write-Error "Executable not found at $ExecutablePath"
        exit 1
    }

    if (Is-ServiceInstalled) {
        Write-Host "Service '$ServiceName' is already installed. Reinstalling..."

        try {
            # Stop and delete existing service
            $service = Get-Service -Name $ServiceName
            if ($service.Status -ne 'Stopped') {
                Stop-Service -Name $ServiceName -Force -ErrorAction Stop
            }

            sc.exe delete $ServiceName | Out-Null
            Start-Sleep -Seconds 2
        }
        catch {
            Write-Error "Failed to stop or delete existing service: $_"
            exit 1
        }
    }

    try {
        New-Service -Name $ServiceName `
                    -BinaryPathName "`"$ExecutablePath`"" `
                    -DisplayName $DisplayName `
                    -StartupType Automatic

        Set-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName" -Name Description -Value $Description

        Write-Host "Service '$ServiceName' installed successfully."
    }
    catch {
        Write-Error "Failed to install service: $_"
        exit 1
    }
}

function Uninstall-Service {
    if (-not (Is-ServiceInstalled)) {
        Write-Host "Service '$ServiceName' is not installed. Nothing to uninstall."
        exit 0
    }

    try {
        $service = Get-Service -Name $ServiceName

        if ($service.Status -ne 'Stopped') {
            Stop-Service -Name $ServiceName -Force -ErrorAction Stop
        }

        sc.exe delete $ServiceName | Out-Null
        Write-Host "Service '$ServiceName' deleted successfully."
    }
    catch {
        Write-Error "Failed to uninstall service '$ServiceName': $_"
        exit 1
    }
}

# Dispatcher
switch ($Action) {
    "Install"   { Install-Service }
    "Uninstall" { Uninstall-Service }
    default     {
        Write-Error "Invalid action specified. Use -Action Install or Uninstall."
        exit 1
    }
}
