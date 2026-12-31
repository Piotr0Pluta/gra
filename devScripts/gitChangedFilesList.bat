@echo off
setlocal enabledelayedexpansion

echo script working

:: Ścieżka do katalogu skryptu (GRA\devScripts) oraz katalogu głównego projektu (GRA)
set "SCRIPT_DIR=%~dp0"
set "TEMP_DIR=%SCRIPT_DIR%temp"

:: Wejście do katalogu głównego projektu (GRA) z zapamiętaniem poprzedniej ścieżki
pushd "%SCRIPT_DIR%.." >nul 2>&1
if errorlevel 1 (
    echo BLAD: Nie mozna przejsc do katalogu projektu.
    exit /b 1
)

:: Utworzenie folderu GRA\devScripts\temp jeśli nie istnieje
if not exist "%TEMP_DIR%" mkdir "%TEMP_DIR%"

:: Generowanie znacznika czasu (YYYYMMDD_HHMMSS)
for /f %%I in ('powershell -NoProfile -Command "Get-Date -Format 'yyyyMMdd_HHmmss'"') do set "TIMESTAMP=%%I"
set "OUT_FILE=%TEMP_DIR%\gitChanged_%TIMESTAMP%.txt"

:: Automatyczne wykrycie brancha bazowego (main lub master)
set "BASE_BRANCH=develop"
git show-ref --verify --quiet refs/heads/develop
if errorlevel 1 (
    git show-ref --verify --quiet refs/heads/develop
    if not errorlevel 1 set "BASE_BRANCH=develop"
)

:: Pobranie nazwy aktualnego brancha
for /f "delims=" %%B in ('git rev-parse --abbrev-ref HEAD 2^>nul') do set "CURRENT_BRANCH=%%B"
if not defined CURRENT_BRANCH set "CURRENT_BRANCH=UNKNOWN"

echo === RAPORT ZMIAN GIT === > "%OUT_FILE%"
echo Branch bazowy: %BASE_BRANCH% >> "%OUT_FILE%"
echo Aktualny branch: %CURRENT_BRANCH% >> "%OUT_FILE%"
echo Data: %TIMESTAMP% >> "%OUT_FILE%"
echo. >> "%OUT_FILE%"

echo [1. Pliki zmodyfikowane lub dodane na branchu oraz w katalogu roboczym (bez .meta)] >> "%OUT_FILE%"

powershell -NoProfile -Command ^
    "$base = git merge-base %BASE_BRANCH% HEAD 2>$null; " ^
    "if (-not $base) { $base = 'HEAD' }; " ^
    "$tracked = git diff --name-only --diff-filter=ACMR $base; " ^
    "$untracked = git ls-files --others --exclude-standard; " ^
    "$all = ($tracked + $untracked) | Where-Object { $_ -and ($_ -notmatch '\.meta$') } | Sort-Object -Unique; " ^
    "if ($all.Count -eq 0) { 'Brak zmienionych plików.' } else { $all }" >> "%OUT_FILE%"

echo. >> "%OUT_FILE%"
echo [2. Statystyka zmian w plikach C# (.cs)] >> "%OUT_FILE%"
powershell -NoProfile -Command ^
    "$base = git merge-base %BASE_BRANCH% HEAD 2>$null; " ^
    "if (-not $base) { $base = 'HEAD' }; " ^
    "git diff --stat $base -- '*.cs'" >> "%OUT_FILE%"

echo script done. created file: %OUT_FILE%

:: Powrót do katalogu, z którego uruchomiono skrypt
popd
endlocal
exit /b 0
