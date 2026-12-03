package OtsDependencies {
    private import SoftwareItemMetadata::*;

    doc /* Runtime off-the-shelf (OTS) dependencies that ship with SysML2Tools, plus the previous SysML2Tools release that lints and renders this model. The build, test, and compliance tools are in tools.sysml. */

    part def Antlr4 {
        doc /* OTS: ANTLR4 runtime (Antlr4.Runtime.Standard) used by the generated lexer, parser, and visitor. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/antlr4.md");
            verificationFiles = ("docs/verification/ots/antlr4.md");
            requirementFiles = ("docs/reqstream/ots/antlr4.yaml");
        }
    }

    part def DemaRendering {
        doc /* OTS: DemaConsulting.Rendering: SysML-agnostic layout intermediate representation, layered and containment layout algorithms, notation styling, and SVG/PNG renderers. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/dema-rendering.md");
            verificationFiles = ("docs/verification/ots/dema-rendering.md");
            requirementFiles = ("docs/reqstream/ots/dema-rendering.yaml");
        }
    }

    part def FileSystemGlobbing {
        doc /* OTS: Microsoft.Extensions.FileSystemGlobbing, the glob matcher that resolves the input file patterns. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/file-system-globbing.md");
            verificationFiles = ("docs/verification/ots/file-system-globbing.md");
            requirementFiles = ("docs/reqstream/ots/file-system-globbing.yaml");
        }
    }

    part def HelpCards {
        doc /* OTS: DemaConsulting.HelpCards library that serves the built-in help of the tool from help cards embedded in the assembly. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/help-cards.md");
            verificationFiles = ("docs/verification/ots/help-cards.md");
            requirementFiles = ("docs/reqstream/ots/help-cards.yaml");
        }
    }

    part def SysML2Tools {
        doc /* OTS: SysML2Tools published tool used to lint and render the architecture model under docs/sysml2 (distinct from the in-repository build under test). */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/shared/sysml2tools.md");
            verificationFiles = ("docs/verification/shared/sysml2tools.md");
            requirementFiles = ("docs/reqstream/shared/sysml2tools.yaml");
        }
    }

    part def TestResults {
        doc /* OTS: DemaConsulting.TestResults library that writes the self-validation results as TRX or JUnit files. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/test-results.md");
            verificationFiles = ("docs/verification/ots/test-results.md");
            requirementFiles = ("docs/reqstream/ots/test-results.yaml");
        }
    }
}
