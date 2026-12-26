# Architecture

## Current 0.2.0
- WPF presentation layer with dark theme and explicit read-only status.
- HardwareScanner: read-only WMI queries to Win32_Processor, Win32_BaseBoard, Win32_BIOS, Win32_VideoController and Win32_PhysicalMemory.
- HardwareReport domain model with separate WMI/SMBIOS memory fields and identifiers.
- JSON report exporter.
- Duplicate WMI/SMBIOS slot labels are surfaced as ambiguous; records are preserved and no physical slot positions are guessed.

## Planned adapters
1. SPD HTML importer for user-exported Thaiphoon Burner reports.
2. DRAM IC knowledge base for Samsung, SK Hynix and Micron with source/confidence metadata.
3. ZenTimings report importer for active MCLK/UCLK/FCLK and timings.
4. HWiNFO sensor adapter using its documented shared-memory interface.
5. OCCT/TM5 launcher: user-confirmed launch only.
6. BIOS profile exporter: values and instructions only; no BIOS write in read-only mode.

## Data quality
- ConfiguredClockMHz and SmbiosReportedSpeedMHz are sourced from Windows WMI Win32_PhysicalMemory. They are not direct SPD reads and are not live MCLK/UCLK/FCLK telemetry.
- SPD-rated profile values must only be populated by a genuine SPD source/import and must retain the source report and confidence.
- DeviceLocator, BankLabel, DeviceID and Tag are SMBIOS/WMI identifiers. Firmware may duplicate or omit them; MemoryTuner warns about duplicate locators and does not invent physical slot positions.
- Never infer DRAM IC solely from DIMM brand or part number without a validated database match.
- Sensor readings cannot certify PSU health.

## Safety
The application does not write BIOS, SPD, SMBus or EEPROM settings. Future tuning recommendations remain advisory and require user confirmation outside the application.
