## PrintMark Verification

This document provides the verification evidence for the `PrintMark` OTS software item.

### Required Functionality

DemaConsulting.PrintMark.Tool compiles the Markdown source of each documentation collection directly to a PDF
document as part of the documentation build pipeline, drawing the diagrams and pictures of the Markdown itself.
FileAssert validates that each generated PDF file exists, carries the expected title, author, and subject metadata,
contains at least one page, and includes expected document content in the rendered text. Passing FileAssert assertions
for each document type proves PrintMark executed correctly and produced meaningful output.

### Verification Approach

PrintMark is verified by evidence from the CI pipeline. Each scenario is a FileAssert assertion that runs after
PrintMark compiles a specific documentation collection to PDF with `--strict`. A passing pipeline run for all
scenarios constitutes evidence that the requirement is satisfied.

### Test Scenarios

#### PrintMark_BuildNotesPdf

**Scenario**: FileAssert asserts the build-notes PDF file exists, carries the expected metadata, contains at least
one page, and includes expected document content.

**Expected**: FileAssert exits 0 for the build-notes PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_CodeQualityPdf

**Scenario**: FileAssert asserts the code-quality PDF file exists, carries the expected metadata, contains at least
one page, and includes expected document content.

**Expected**: FileAssert exits 0 for the code-quality PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_ReviewPlanPdf

**Scenario**: FileAssert asserts the review plan PDF file exists, carries the expected metadata, contains at least
one page, and includes expected document content.

**Expected**: FileAssert exits 0 for the review plan PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_ReviewReportPdf

**Scenario**: FileAssert asserts the review report PDF file exists, carries the expected metadata, contains at least
one page, and includes expected document content.

**Expected**: FileAssert exits 0 for the review report PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_DesignPdf

**Scenario**: FileAssert asserts the design document PDF file exists, carries the expected metadata, contains at
least three pages, includes expected document content, and contains no placeholder for a diagram that PrintMark could
not find or read.

**Expected**: FileAssert exits 0 for the design PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_VerificationPdf

**Scenario**: FileAssert asserts the verification PDF file exists, carries the expected metadata, contains at least
three pages, and includes expected verification document content.

**Expected**: FileAssert exits 0 for the verification PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_UserGuidePdf

**Scenario**: FileAssert asserts the user guide PDF file exists, carries the expected metadata, contains at least
three pages, includes expected document content, and contains no placeholder for a picture that PrintMark could not
find or read.

**Expected**: FileAssert exits 0 for the user guide PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_LayoutGuidePdf

**Scenario**: FileAssert asserts the layout guide PDF file exists, carries the expected metadata, contains at least
three pages, includes expected document content, and contains no placeholder for a picture that PrintMark could not
find or read.

**Expected**: FileAssert exits 0 for the layout guide PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_RequirementsPdf

**Scenario**: FileAssert asserts the requirements PDF file exists, carries the expected metadata, contains at least
one page, and includes expected document content. The requirements documents are compiled after ReqStream pass 1,
so this result is available to the final ReqStream enforcement.

**Expected**: FileAssert exits 0 for the requirements PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

#### PrintMark_TraceMatrixPdf

**Scenario**: FileAssert asserts the trace matrix PDF file exists, carries the expected metadata, contains at least
one page, and includes expected document content. Like the requirements document, it is compiled after ReqStream
pass 1 and its result is available to the final ReqStream enforcement.

**Expected**: FileAssert exits 0 for the trace matrix PDF document.

**Requirement coverage**: `SysML2Tools-OTS-PrintMark`.

### Requirements Coverage

- **`SysML2Tools-OTS-PrintMark`**: PrintMark_BuildNotesPdf, PrintMark_CodeQualityPdf, PrintMark_ReviewPlanPdf,
  PrintMark_ReviewReportPdf, PrintMark_DesignPdf, PrintMark_VerificationPdf, PrintMark_UserGuidePdf,
  PrintMark_LayoutGuidePdf, PrintMark_RequirementsPdf, PrintMark_TraceMatrixPdf
