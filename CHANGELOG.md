# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-11-10

### Added
- Initial release of the Exception Handling Library
- Base exception class `ApplicationExceptionBase` with extensible properties
- Built-in exception types:
  - `NotFoundException` (404)
  - `ValidationException` (400)
  - `BusinessRuleException` (422)
  - `UnauthorizedException` (401)
  - `ForbiddenException` (403)
  - `ConflictException` (409)
  - `ServiceUnavailableException` (503)
- Global exception handling middleware for ASP.NET Core
- RFC 7807 Problem Details support
- Configurable exception handling options
- Development and production preset configurations
- Custom exception handler support
- Structured logging integration
- Comprehensive unit tests
- Sample API demonstrating usage
- Complete documentation and README

### Features
- Fluent API for exception customization
- Extension property support for additional context
- Validation error aggregation
- Environment-specific configuration
- XML documentation for all public APIs
- NuGet packaging support

[1.0.0]: https://github.com/yourorg/exception-handling/releases/tag/v1.0.0
