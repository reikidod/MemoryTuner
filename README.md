# MemoryTuner

**Ryzen Memory Tuner** — локальная Windows-утилита для инвентаризации ПК и последующего анализа SPD/DDR4/DDR5.

Текущая версия: **0.2.0** (read-only hardware scanner with improved memory data provenance).

## Что умеет текущая версия
- Сканирование CPU, motherboard, BIOS, GPU и модулей RAM через Windows WMI.
- Раздельное отображение WMI/SMBIOS ConfiguredClockSpeed и Speed; эти значения не выдаются за прямое чтение SPD.
- Отображение дополнительных идентификаторов памяти: DeviceLocator, BankLabel, DeviceID и Tag.
- Предупреждение о повторяющихся WMI/SMBIOS slot labels без угадывания физических слотов.
- Экспорт аппаратного снимка в JSON.

## Дальнейшие модули
- Импорт SPD HTML из Thaiphoon Burner.
- База DRAM IC Samsung/SK Hynix/Micron с источниками и уровнем уверенности.
- Импорт ZenTimings для MCLK/UCLK/FCLK и активных таймингов.
- Мониторинг HWiNFO.
- Запуск OCCT/TM5 только по явному действию пользователя.
- Генерация BIOS-профилей в виде отчётов/инструкций; без записи BIOS/SMBus/EEPROM.

## Требования
- Windows 10/11 x64
- .NET 8 SDK или Visual Studio 2022 с workload .NET desktop development для сборки из исходников.
- Для готового self-contained ZIP отдельная установка .NET Runtime не требуется.

## Сборка
```powershell
dotnet restore .\MemoryTuner.sln
dotnet build .\MemoryTuner.sln -c Release
dotnet run --project .\src\MemoryTuner\MemoryTuner.csproj
```

Self-contained публикация:
```powershell
dotnet publish .\src\MemoryTuner\MemoryTuner.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## Ограничения
WMI/SMBIOS зависит от BIOS и может возвращать неполные, обобщённые или повторяющиеся значения. Он не гарантирует точные DRAM IC, rank, полные SPD или активные тайминги MCLK/UCLK/FCLK. Неизвестные данные так и маркируются — программа не угадывает чипы по названию бренда.

Программа в режиме read-only не меняет частоты, напряжения, BIOS, SPD или SMBus. Показания датчиков не доказывают качество или исправность блока питания.

## Архитектура
- Models: модели данных оборудования.
- Services: WMI scanner и JSON exporter.
- Views: WPF UI.
- .github/workflows: Windows CI и сборка релиза.

Подробности: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).
