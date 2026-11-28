# CsvOne

A lightweight C# console application demonstrating in-memory CRUD (Create, Read, Update, Delete) operations backed by a CSV file data store.

## Features

* **Strongly-Typed Data Model:** Uses an immutable C# `record` (`Item`) to represent inventory rows (`Id`, `Name`, `Quantity`, `Price`).
* **Safe File Persistence:** Implements atomic file saving by writing to a temporary `.tmp` file using UTF-8 (without BOM) encoding before overwriting the target CSV file.
* **Data Sanitization:** Automatically strips characters that could break simple CSV parsing (commas, quotes, tabs, and newlines) from string fields.
* **Culture-Invariant Parsing:** Uses `CultureInfo.InvariantCulture` to ensure consistent number and decimal formatting across different system locales.
* **Resilient Loading:** Gracefully handles missing files (returning an empty list) and skips blank lines while validating column counts and data types.