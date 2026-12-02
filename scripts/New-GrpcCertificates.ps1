#Requires -Version 7.2

using namespace System.Security.Cryptography
using namespace System.Security.Cryptography.X509Certificates

$ErrorActionPreference = 'Stop'

$certificateRoot = Join-Path (Split-Path -Parent $PSScriptRoot) '.grpc-tls'
$certificateDirectory = Join-Path $certificateRoot 'mtls'
$serverAuthentication = '1.3.6.1.5.5.7.3.1'
$clientAuthentication = '1.3.6.1.5.5.7.3.2'
$certificatePurposes = [ordered]@{
    userservice = $serverAuthentication
    notificationservice = $serverAuthentication
    authservice = $clientAuthentication
    taskservice = $clientAuthentication
    chatservice = $clientAuthentication
}

$requiredFiles = @('ca.crt')
foreach ($serviceName in $certificatePurposes.Keys)
{
    $requiredFiles += "$serviceName.crt", "$serviceName.key"
}

if (Test-Path -LiteralPath $certificateDirectory)
{
    $missingFiles = @($requiredFiles | Where-Object {
        -not (Test-Path -LiteralPath (Join-Path $certificateDirectory $_) -PathType Leaf)
    })
    if ($missingFiles.Count -gt 0)
    {
        throw "Incomplete gRPC certificates in $certificateDirectory. Missing: $($missingFiles -join ', '). Move the directory before generating a new set."
    }

    Write-Output "gRPC certificates already exist in $certificateDirectory."
    return
}

$caKey = [RSA]::Create(2048)
$caCertificate = $null
$workingDirectory = $null

try
{
    $validFrom = [DateTimeOffset]::UtcNow.AddMinutes(-5)
    $caRequest = [CertificateRequest]::new(
        'CN=TMApi Development gRPC CA', $caKey, [HashAlgorithmName]::SHA256, [RSASignaturePadding]::Pkcs1)
    $caRequest.CertificateExtensions.Add([X509BasicConstraintsExtension]::new($true, $true, 0, $true))
    $caUsage = [X509KeyUsageFlags]::KeyCertSign -bor [X509KeyUsageFlags]::CrlSign
    $caRequest.CertificateExtensions.Add([X509KeyUsageExtension]::new($caUsage, $true))
    $caCertificate = $caRequest.CreateSelfSigned($validFrom, $validFrom.AddYears(1))

    [void][IO.Directory]::CreateDirectory($certificateRoot)
    $temporaryPath = Join-Path $certificateRoot ('mtls-' + [Guid]::NewGuid().ToString('N'))
    $workingDirectory = (New-Item -ItemType Directory -Path $temporaryPath).FullName
    [IO.File]::WriteAllText((Join-Path $workingDirectory 'ca.crt'), $caCertificate.ExportCertificatePem())

    foreach ($serviceName in $certificatePurposes.Keys)
    {
        $serviceKey = [RSA]::Create(2048)
        $serviceCertificate = $null
        try
        {
            $purpose = $certificatePurposes[$serviceName]
            $serviceRequest = [CertificateRequest]::new(
                "CN=$serviceName", $serviceKey, [HashAlgorithmName]::SHA256, [RSASignaturePadding]::Pkcs1)
            $serviceRequest.CertificateExtensions.Add([X509BasicConstraintsExtension]::new($false, $false, 0, $true))

            $keyUsage = [X509KeyUsageFlags]::DigitalSignature
            if ($purpose -eq $serverAuthentication)
            {
                $keyUsage = $keyUsage -bor [X509KeyUsageFlags]::KeyEncipherment
            }
            $serviceRequest.CertificateExtensions.Add([X509KeyUsageExtension]::new($keyUsage, $true))

            $enhancedUsage = [OidCollection]::new()
            [void]$enhancedUsage.Add([Oid]::new($purpose))
            $serviceRequest.CertificateExtensions.Add([X509EnhancedKeyUsageExtension]::new($enhancedUsage, $false))

            $subjectNames = [SubjectAlternativeNameBuilder]::new()
            $subjectNames.AddDnsName($serviceName)
            $serviceRequest.CertificateExtensions.Add($subjectNames.Build())

            $serialNumber = [RandomNumberGenerator]::GetBytes(16)
            $serviceCertificate = $serviceRequest.Create($caCertificate, $validFrom, $validFrom.AddDays(90), $serialNumber)
            [IO.File]::WriteAllText((Join-Path $workingDirectory "$serviceName.crt"), $serviceCertificate.ExportCertificatePem())
            [IO.File]::WriteAllText((Join-Path $workingDirectory "$serviceName.key"), $serviceKey.ExportPkcs8PrivateKeyPem())
        }
        finally
        {
            if ($serviceCertificate) { $serviceCertificate.Dispose() }
            $serviceKey.Dispose()
        }
    }

    [IO.Directory]::Move($workingDirectory, $certificateDirectory)
    Write-Output "Created local gRPC certificates in $certificateDirectory."
}
finally
{
    if ($caCertificate) { $caCertificate.Dispose() }
    $caKey.Dispose()

    if ($workingDirectory -and [IO.Directory]::Exists($workingDirectory))
    {
        foreach ($fileName in $requiredFiles)
        {
            [IO.File]::Delete((Join-Path $workingDirectory $fileName))
        }
        [IO.Directory]::Delete($workingDirectory)
    }
}
