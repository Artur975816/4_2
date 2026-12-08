param(
    [string]$UnityEditorDirectory = 'C:/Program Files/Unity/Hub/Editor/6000.3.25f1/Editor',
    [string]$GradleCache = [Environment]::GetEnvironmentVariable('GRADLE_USER_HOME', 'User')
)

$ErrorActionPreference = 'Stop'
$project = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$signing = Join-Path (Split-Path $project -Parent) 'MossAndMoon-PrivateSigning'
$key = Join-Path $signing 'moss-and-moon.p12'
$credential = Join-Path $signing 'password.dpapi'
$unity = Join-Path $UnityEditorDirectory 'Unity.exe'
$keytool = Join-Path $UnityEditorDirectory 'Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin/keytool.exe'
if (!(Test-Path -LiteralPath $unity) -or !(Test-Path -LiteralPath $keytool)) {
    throw 'Supply the Unity Editor directory for this project with Android Build Support and OpenJDK installed.'
}
if ((Test-Path -LiteralPath $key) -ne (Test-Path -LiteralPath $credential)) {
    throw 'The signing directory needs both the key and its protected password. Restore the missing file from your backup.'
}

try {
    if (!(Test-Path -LiteralPath $key)) {
        $null = New-Item -Path $signing -ItemType Directory -Force
        $random = [byte[]]::new(24)
        $generator = [Security.Cryptography.RandomNumberGenerator]::Create()
        try { $generator.GetBytes($random) } finally { $generator.Dispose() }
        $env:MOON_RELEASE_PASSWORD = [Convert]::ToBase64String($random)
        & $keytool -genkeypair -storetype PKCS12 -keystore $key -storepass:env MOON_RELEASE_PASSWORD -keypass:env MOON_RELEASE_PASSWORD -keyalg RSA -keysize 2048 -validity 18250 -alias moss-moon-release -dname 'CN=Moss and Moon Coursework'
        if ($LASTEXITCODE -ne 0) { throw 'Could not create the Android signing key.' }
        ConvertTo-SecureString $env:MOON_RELEASE_PASSWORD -AsPlainText -Force | Export-Clixml -LiteralPath $credential
    }
    else {
        $saved = Import-Clixml -LiteralPath $credential
        $env:MOON_RELEASE_PASSWORD = [System.Net.NetworkCredential]::new('', $saved).Password
    }

    $env:MOON_RELEASE_KEYSTORE = $key
    if ($GradleCache) { $env:GRADLE_USER_HOME = $GradleCache }
    $log = Join-Path $project 'Logs/release-sprint-build.log'
    $null = New-Item -Path (Split-Path $log -Parent) -ItemType Directory -Force
    $arguments = '-batchmode -nographics -quit -projectPath "{0}" -buildTarget Android -executeMethod JuicePassBuild.BuildReleaseSprint -logFile "{1}"' -f $project, $log
    $result = Start-Process -FilePath $unity -ArgumentList $arguments -WindowStyle Hidden -Wait -PassThru
    if ($result.ExitCode -ne 0) { throw "Unity build failed. See $log." }
}
finally {
    Remove-Item Env:MOON_RELEASE_PASSWORD -ErrorAction SilentlyContinue
    Remove-Item Env:MOON_RELEASE_KEYSTORE -ErrorAction SilentlyContinue
}
