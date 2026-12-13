---
inclusion: always
---
# Zasady pracy z Unity

- Zawsze używaj narzędzi serwera `unityMCP` do odczytywania logów konsoli (`read_console`), sprawdzania kompilacji, zarządzania obiektami na scenie i uruchamiania testów w Unity.
- Nie używaj komend `Start-Sleep` w terminalu PowerShell do oczekiwania na kompilację Unity – sprawdzaj status bezpośrednio przez `unityMCP`.
