## SonarMark Verification

This document provides the verification evidence for the SonarMark OTS software item. Requirements
for this OTS item are defined in the SonarMark OTS Software Requirements document.

### Required Functionality

DemaConsulting.SonarMark retrieves quality-gate and metrics data from SonarCloud and renders it as
a markdown document included in the release artifacts. It runs in the same CI pipeline that produces
the TRX test results, so a successful pipeline run is evidence that SonarMark executed without
error.

### Verification Approach

SonarMark is verified by two complementary layers of evidence. First, the CI pipeline runs
`sonarmark --validate --results artifacts/sonarmark-self-validation.trx`, which exercises
SonarMark's built-in self-validation suite against mock SonarCloud data and records results
for ReqStream.

Second, the pipeline invokes SonarMark against the live SonarCloud API to generate
`docs/code_quality/generated/sonar-quality.md`. PrintMark compiles this file (along with the
SarifMark output) to a PDF; if the file were absent or malformed, the compilation would fail or the
content assertions would not hold. FileAssert asserts the PDF contains expected content
(`PrintMark_CodeQualityPdf`). A CI build failure at any step is evidence that SonarMark did
not retrieve and render quality data correctly.

### Test Scenarios

#### SonarMark_QualityGateRetrieval

**Scenario**: SonarMark queries the SonarCloud API for quality-gate status.

**Expected**: Exits 0 and retrieves quality-gate data.

**Requirement coverage**: `SysML2Tools-OTS-SonarMark`.

#### SonarMark_IssuesRetrieval

**Scenario**: SonarMark queries the SonarCloud API for issues.

**Expected**: Exits 0 and retrieves issues data.

**Requirement coverage**: `SysML2Tools-OTS-SonarMark`.

#### SonarMark_HotSpotsRetrieval

**Scenario**: SonarMark queries the SonarCloud API for hot spots.

**Expected**: Exits 0 and retrieves hot-spots data.

**Requirement coverage**: `SysML2Tools-OTS-SonarMark`.

#### SonarMark_MarkdownReportGeneration

**Scenario**: SonarMark renders quality-gate, issues, and hot-spots data as a markdown report.

**Expected**: Exits 0 and produces a non-empty markdown quality report.

**Requirement coverage**: `SysML2Tools-OTS-SonarMark`.
