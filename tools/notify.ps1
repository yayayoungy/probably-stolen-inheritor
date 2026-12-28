# Pops a Windows toast notification (top-right corner / action center) so the user knows the next test step is ready.
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File notify.ps1 -Title "..." -Message "..."
param(
    [Parameter(Mandatory=$true)][string]$Title,
    [Parameter(Mandatory=$true)][string]$Message,
    [ValidateSet('short', 'long')][string]$Duration = 'long',
    [string]$Tag = 'ps-inheritance',
    [switch]$FallbackBox
)
$ErrorActionPreference = 'Stop'

function ConvertTo-XmlText([string]$s) {
    return $s.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;')
}

$sent = $false
try {
    [Windows.UI.Notifications.ToastNotificationManager, Windows.UI.Notifications, ContentType = WindowsRuntime] | Out-Null
    [Windows.Data.Xml.Dom.XmlDocument, Windows.Data.Xml.Dom.XmlDocument, ContentType = WindowsRuntime] | Out-Null

    $xmlText = '<toast duration="' + $Duration + '"><visual><binding template="ToastGeneric"><text>' +
        (ConvertTo-XmlText $Title) + '</text><text>' + (ConvertTo-XmlText $Message) +
        '</text></binding></visual></toast>'
    $xml = New-Object Windows.Data.Xml.Dom.XmlDocument
    $xml.LoadXml($xmlText)
    $toast = New-Object Windows.UI.Notifications.ToastNotification $xml
    $toast.Tag = $Tag
    $toast.Group = 'ps-pawnshop-tests'
    $appId = '{1AC14E77-02E7-4E5D-B744-2EB1AE5198B7}\WindowsPowerShell\v1.0\powershell.exe'
    [Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier($appId).Show($toast)
    $sent = $true
    Write-Output 'TOAST_SENT'
}
catch {
    Write-Output ("TOAST_FAILED: " + $_.Exception.Message)
}

if (-not $sent -and $FallbackBox) {
    try {
        Add-Type -AssemblyName System.Windows.Forms
        [System.Windows.Forms.MessageBox]::Show($Message, $Title, 'OK', 'Information', 'TopMost') | Out-Null
        Write-Output 'FALLBACK_BOX_SHOWN'
    }
    catch {
        Write-Output ("FALLBACK_FAILED: " + $_.Exception.Message)
    }
}
