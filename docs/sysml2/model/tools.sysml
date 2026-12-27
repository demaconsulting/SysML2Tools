package OtsTools {
    private import SoftwareItemMetadata::*;

    doc /* Off-the-shelf (OTS) tools that build, test, document, and check SysML2Tools; none of them ships. The model is linted and rendered by the SysML2Tools tool built from this repository, which is not modeled as a dependency of itself. */

    part def Toolchain {
        doc /* The build, test, documentation, and compliance tools of the repository. */

        part apiMark : ApiMark;
        part buildMark : BuildMark;
        part canvasNet : CanvasNet;
        part fileAssert : FileAssert;
        part lintMark : LintMark;
        part printMark : PrintMark;
        part reqStream : ReqStream;
        part reviewMark : ReviewMark;
        part sarifMark : SarifMark;
        part sbomMark : SbomMark;
        part sonarMark : SonarMark;
        part sonarScanner : SonarScanner;
        part textLint : TextLint;
        part versionMark : VersionMark;
        part xunit : XUnit;
        part yamlLint : YamlLint;
    }

    part def ApiMark {
        doc /* OTS tool: DemaConsulting.ApiMark.MSBuild, MSBuild package that generates the Markdown API reference bundled in the library packages. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/apimark.md");
            verificationFiles = ("docs/verification/ots/tools/apimark.md");
            requirementFiles = ("docs/reqstream/ots/tools/apimark.yaml");
        }
    }

    part def BuildMark {
        doc /* OTS tool: DemaConsulting.BuildMark, build-notes documentation tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/buildmark.md");
            verificationFiles = ("docs/verification/ots/tools/buildmark.md");
            requirementFiles = ("docs/reqstream/ots/tools/buildmark.yaml");
        }
    }

    part def CanvasNet {
        doc /* OTS tool: DemaConsulting.CanvasNet.Tool, diagram and image tool that draws the README hero banner. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/canvasnet.md");
            verificationFiles = ("docs/verification/ots/tools/canvasnet.md");
            requirementFiles = ("docs/reqstream/ots/tools/canvasnet.yaml");
        }
    }

    part def FileAssert {
        doc /* OTS tool: DemaConsulting.FileAssert, document and package assertion tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/fileassert.md");
            verificationFiles = ("docs/verification/ots/tools/fileassert.md");
            requirementFiles = ("docs/reqstream/ots/tools/fileassert.yaml");
        }
    }

    part def LintMark {
        doc /* OTS tool: DemaConsulting.LintMark, Markdown lint and auto-fix tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/lintmark.md");
            verificationFiles = ("docs/verification/ots/tools/lintmark.md");
            requirementFiles = ("docs/reqstream/ots/tools/lintmark.yaml");
        }
    }

    part def PrintMark {
        doc /* OTS tool: DemaConsulting.PrintMark.Tool, Markdown-to-PDF document compiler. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/printmark.md");
            verificationFiles = ("docs/verification/ots/tools/printmark.md");
            requirementFiles = ("docs/reqstream/ots/tools/printmark.yaml");
        }
    }

    part def ReqStream {
        doc /* OTS tool: DemaConsulting.ReqStream, requirements traceability tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/reqstream.md");
            verificationFiles = ("docs/verification/ots/tools/reqstream.md");
            requirementFiles = ("docs/reqstream/ots/tools/reqstream.yaml");
        }
    }

    part def ReviewMark {
        doc /* OTS tool: DemaConsulting.ReviewMark, file review enforcement tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/reviewmark.md");
            verificationFiles = ("docs/verification/ots/tools/reviewmark.md");
            requirementFiles = ("docs/reqstream/ots/tools/reviewmark.yaml");
        }
    }

    part def SarifMark {
        doc /* OTS tool: DemaConsulting.SarifMark, SARIF report conversion tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/sarifmark.md");
            verificationFiles = ("docs/verification/ots/tools/sarifmark.md");
            requirementFiles = ("docs/reqstream/ots/tools/sarifmark.yaml");
        }
    }

    part def SbomMark {
        doc /* OTS tool: DemaConsulting.SbomMark.MSBuild and DemaConsulting.SbomMark.Tool, package SBOM generation and checking tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/sbommark.md");
            verificationFiles = ("docs/verification/ots/tools/sbommark.md");
            requirementFiles = ("docs/reqstream/ots/tools/sbommark.yaml");
        }
    }

    part def SonarMark {
        doc /* OTS tool: DemaConsulting.SonarMark, SonarCloud quality report tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/sonarmark.md");
            verificationFiles = ("docs/verification/ots/tools/sonarmark.md");
            requirementFiles = ("docs/reqstream/ots/tools/sonarmark.yaml");
        }
    }

    part def SonarScanner {
        doc /* OTS tool: dotnet-sonarscanner, SonarScanner for .NET that submits the analysis of the build to SonarCloud. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/sonarscanner.md");
            verificationFiles = ("docs/verification/ots/tools/sonarscanner.md");
            requirementFiles = ("docs/reqstream/ots/tools/sonarscanner.yaml");
        }
    }

    part def TextLint {
        doc /* OTS tool: DemaConsulting.TextLint.Tool, spell-checking tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/textlint.md");
            verificationFiles = ("docs/verification/ots/tools/textlint.md");
            requirementFiles = ("docs/reqstream/ots/tools/textlint.yaml");
        }
    }

    part def VersionMark {
        doc /* OTS tool: DemaConsulting.VersionMark, tool-version documentation tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/versionmark.md");
            verificationFiles = ("docs/verification/ots/tools/versionmark.md");
            requirementFiles = ("docs/reqstream/ots/tools/versionmark.yaml");
        }
    }

    part def XUnit {
        doc /* OTS tool: xunit.v3, unit-testing framework. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/xunit.md");
            verificationFiles = ("docs/verification/ots/tools/xunit.md");
            requirementFiles = ("docs/reqstream/ots/tools/xunit.yaml");
        }
    }

    part def YamlLint {
        doc /* OTS tool: DemaConsulting.YamlLint.Tool, YAML lint and auto-fix tool. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/tools/yamllint.md");
            verificationFiles = ("docs/verification/ots/tools/yamllint.md");
            requirementFiles = ("docs/reqstream/ots/tools/yamllint.yaml");
        }
    }
}
