# SPD report import

MemoryTuner 0.3.0 adds a read-only importer for user-exported Thaiphoon Burner reports.

## Supported input
- HTML: .html, .htm
- Text exports: .txt, .log
- UTF-8 text is expected. The importer HTML-decodes and strips markup, then extracts labelled fields.

## Important limitations
- This is report-file parsing, not direct SPD/SMBus/EEPROM access.
- Binary SPD dumps are not parsed in this release.
- Thaiphoon Burner report layouts vary by version and memory generation. A field is populated only when a labelled value can be extracted.
- Missing DRAM manufacturer, die revision, density or rank remains "Not found". MemoryTuner must never guess IC type from the DIMM brand or part number alone.
- Confidence describes extraction completeness, not electrical validation or guaranteed hardware truth. Always compare extracted values with the original report.
- XMP/DOCP data is not the same as the current overclock. Active MCLK/UCLK/FCLK and live timings require a separate telemetry/import adapter.

## Safety
Import is offline and read-only. The application does not access or write SPD, SMBus, EEPROM or BIOS settings.
