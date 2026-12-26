# Architecture

## Current 0.1.0
- WPF presentation layer.
- HardwareScanner: read-only WMI queries to Win32_Processor, Win32_BaseBoard, Win32_BIOS, Win32_VideoController and Win32_PhysicalMemory.
- HardwareReport domain model.
- JSON report exporter.

## Planned adapters
1. SPD HTML importer for user-exported Thaiphoon Burner reports.
2. DRAM IC knowledge base for Samsung, SK Hynix and Micron with source/confidence metadata.
3. ZenTimings report importer for active MCLK/UCLK/FCLK and timings.
4. HWiNFO sensor adapter using its documented shared-memory interface.
5. OCCT/TM5 launcher: user-confirmed launch only.
6. BIOS profile exporter: values and instructions only; no BIOS write in read-only mode.

## Data quality
Every future property should carry source, timestamp and confidence. Never infer DRAM IC solely from DIMM brand. WMI reported configured speed is not a substitute for live MCLK/UCLK/FCLK telemetry. Sensor readings cannot certify PSU health.
