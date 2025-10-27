param(
    [ValidateSet("Install", "Uninstall")]
    [string]$Action,

    [string]$ServiceName,
    [string]$DisplayName = "",
    [string]$ExecutablePath = "",
    [string]$Description = "Default service description"
)

function Install-Service {
    if (-not (Test-Path $ExecutablePath)) {
        Write-Error "Executable not found at $ExecutablePath"
        exit 1
    }

    if (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue) {
        Write-Host "Service '$ServiceName' already exists."
        exit 0
    }

    New-Service -Name $ServiceName `
                -BinaryPathName "`"$ExecutablePath`"" `
                -DisplayName $DisplayName `
                -StartupType Automatic

    Set-ItemProperty "HKLM:\SYSTEM\CurrentControlSet\Services\$ServiceName" -Name Description -Value $Description

    Write-Host "Service '$ServiceName' installed successfully."
}

function Uninstall-Service {
    $service = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
    if ($null -eq $service) {
        Write-Host "Service '$ServiceName' does not exist."
        exit 0
    }

    try {
        if ($service.Status -ne 'Stopped') {
            Stop-Service -Name $ServiceName -Force -ErrorAction Stop
        }

        sc.exe delete $ServiceName
        Write-Host "Service '$ServiceName' deleted successfully."
    }
    catch {
        Write-Error "Failed to uninstall service '$ServiceName'. $_"
        exit 1
    }
}

# Dispatcher
switch ($Action) {
    "Install" {
        Install-Service
    }
    "Uninstall" {
        Uninstall-Service
    }
    default {
        Write-Error "Invalid action specified. Use -Action Install or Uninstall."
        exit 1
    }
}
