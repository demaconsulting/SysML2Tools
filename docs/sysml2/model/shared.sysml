package SharedPackages {
    private import SoftwareItemMetadata::*;

    doc /* Shared Packages consumed by SysML2Tools. */

    part def SysML2ToolsSharedPackage {
        doc /* Shared Package: an earlier SysML2Tools release consumed as a CI dependency of this repository's own build pipeline, to lint and render the architecture model under docs/sysml2 (distinct from the in-repository build under test). */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/shared/sysml2tools.md");
            verificationFiles = ("docs/verification/shared/sysml2tools.md");
            requirementFiles = ("docs/reqstream/shared/sysml2tools.yaml");
        }
    }
}
