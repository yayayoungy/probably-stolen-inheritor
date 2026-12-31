# Pops a Windows toast notification (top-right corner / action center) so the user knows the next test step is ready.
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File notify.ps1 -Title "..." -Message "..."
# NOTE: The toast box is a FIXED size on Windows: title 1 line, body 2 lines (~24 CJK chars/line
#       at 125% scaling, i.e. about 45-48 CJK chars total). Anything longer overflows the box.
#       The user wants notifications SHORT: one conclusion + one next step, no details.
#       Defaults match that box: title max ~15 CJK chars, message max ~45 CJK chars (90 units).
#       This script collapses -Title / -Message to one line and, when still too long, trims at a
#       sentence/clause boundary and appends "..." (or stops cleanly at a full sentence).
#       Write the full details in the chat reply / docs instead of the toast.
param(
    [Parameter(Mandatory=$true)][string]$Title,
    [Parameter(Mandatory=$true)][string]$Message,
    [ValidateSet('short', 'long')][string]$Duration = 'long',
    [string]$Tag = 'ps-inheritance',
    [int]$MaxTitleUnits = 30,      # ~15 CJK chars
    [int]$MaxMessageUnits = 90,    # ~45 CJK chars / 90 ASCII chars
    [switch]$FallbackBox
)
$ErrorActionPreference = 'Stop'

function ConvertTo-XmlText([string]$s) {
    return $s.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;')
}

function Get-TextUnits([string]$s) {
    $n = 0
    foreach ($ch in $s.ToCharArray()) {
        if ([int]$ch -gt 0x2E7F) { $n += 2 } else { $n += 1 }   # CJK / full-width count as 2, ASCII as 1
    }
    return $n
}

function ConvertTo-ToastText([string]$s) {
    if ($null -eq $s) { return '' }
    $sep = ' ' + [char]0x00B7 + ' '
    $t = ($s -replace '\r\n|\r|\n', $sep) -replace '\s{2,}', ' '
    return $t.Trim()
}

function Limit-ToastText([string]$s, [int]$maxUnits) {
    $t = ConvertTo-ToastText $s
    if ((Get-TextUnits $t) -le $maxUnits) { return $t }
    $budget = $maxUnits - 2      # leave room for the trailing ellipsis
    $cut = 0
    $units = 0
    $chars = $t.ToCharArray()
    for ($i = 0; $i -lt $chars.Length; $i++) {
        $w = if ([int]$chars[$i] -gt 0x2E7F) { 2 } else { 1 }
        if ($units + $w -gt $budget) { break }
        $units += $w
        $cut = $i + 1
    }
    $head = $t.Substring(0, $cut)
    # prefer stopping right after a full sentence (CJK and ASCII sentence-end marks)
    $sentenceEnd = [char[]](0x3002, 0xFF01, 0xFF1F, 0xFF1B, 0x21, 0x3F, 0x3B)
    $clauseBreak = [char[]](0xFF0C, 0x2C, 0x3001, 0xFF1A, 0x3A)
    $lastEnd = $head.LastIndexOfAny($sentenceEnd)
    if ($lastEnd -ge [int]($cut * 0.5)) { return $head.Substring(0, $lastEnd + 1) }
    $lastClause = $head.LastIndexOfAny($clauseBreak)
    if ($lastClause -ge [int]($cut * 0.5)) { $head = $head.Substring(0, $lastClause) }
    return ($head.TrimEnd() + [char]0x2026)
}

$toastTitle = Limit-ToastText $Title $MaxTitleUnits
$toastMessage = Limit-ToastText $Message $MaxMessageUnits

$sent = $false
try {
    [Windows.UI.Notifications.ToastNotificationManager, Windows.UI.Notifications, ContentType = WindowsRuntime] | Out-Null
    [Windows.Data.Xml.Dom.XmlDocument, Windows.Data.Xml.Dom.XmlDocument, ContentType = WindowsRuntime] | Out-Null

    $xmlText = '<toast duration="' + $Duration + '"><visual><binding template="ToastGeneric"><text>' +
        (ConvertTo-XmlText $toastTitle) + '</text><text>' + (ConvertTo-XmlText $toastMessage) +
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
    Write-Output ('TOAST_TITLE: ' + $toastTitle)
    Write-Output ('TOAST_MESSAGE: ' + $toastMessage)
}
catch {
    Write-Output ("TOAST_FAILED: " + $_.Exception.Message)
}

if (-not $sent -and $FallbackBox) {
    try {
        Add-Type -AssemblyName System.Windows.Forms
        # the message box can show the full text, so use the original (untrimmed) message
        [System.Windows.Forms.MessageBox]::Show($Message, $Title, 'OK', 'Information', 'TopMost') | Out-Null
        Write-Output 'FALLBACK_BOX_SHOWN'
    }
    catch {
        Write-Output ("FALLBACK_FAILED: " + $_.Exception.Message)
    }
}
