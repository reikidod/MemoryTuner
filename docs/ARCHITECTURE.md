# Architecture

## Current 0.3.0
- WPF dark UI and explicit read-only mode.
- WMI hardware inventory and JSON export.
- Offline Thaiphoon Burner HTML/text report importer with provenance, extraction confidence and warnings.
- SPD fields remain separate from WMI hardware inventory.

## Planned adapters
1. Broader parser fixtures for Thaiphoon Burner versions and multilingual labels.
2. SPD binary dump parser with DDR4 byte-level decoding.
3. DRAM IC knowledge base for Samsung, SK Hynix and Micron with source/confidence metadata.
4. ZenTimings report importer for active MCLK/UCLK/FCLK and timings.
5. HWiNFO shared-memory sensor adapter.
6. OCCT/TM5 user-confirmed launcher and result import.
7. BIOS profile exporter: values and instructions only; no BIOS write.

## Data quality
- WMI speed fields are not direct SPD reads or live MCLK/UCLK/FCLK telemetry.
- SPD values come only from user-supplied reports. Missing values remain unknown; DRAM IC and Rank are never guessed from DIMM branding.
- Confidence reflects extraction completeness, not guaranteed hardware truth or stability.
- SMBIOS slot identifiers can be duplicated; physical slots are not inferred.
- Sensor readings cannot certify PSU health.

## Safety
No BIOS, SPD, SMBus or EEPROM writes. Tuning suggestions remain advisory.
