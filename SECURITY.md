# Security Policy

## Supported versions

| Version | Supported |
|---------|-----------|
| 0.1.x   | Yes       |
| < 0.1.0 | No        |

## Reporting a vulnerability

Please report security issues privately through GitHub Security Advisories on this repository (Security tab, "Report a vulnerability"). Do not open a public issue with exploit details.

Include what you found, where it lives (file and function), and how to reproduce it. You can expect an acknowledgement within a few days. Fixes ship as a new patch release with a changelog entry.

## Scope notes for reporters

- Nocxur makes no network calls from game code and has no accounts, backend, or analytics.
- Save data lives in the player's own browser local storage. A checksum rejects tampered payloads; it is an integrity check, not encryption, and tampering with your own local save only affects your own progress.
- The repository has zero runtime dependencies. Reports about third party dependencies are out of scope.
