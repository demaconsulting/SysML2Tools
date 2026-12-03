## FileSystemGlobbing Verification

This document provides the verification evidence for the FileSystemGlobbing OTS software item.
Requirements for this OTS item are defined in the FileSystemGlobbing OTS Software Requirements document.

### Required Functionality

FileSystemGlobbing (`SysML2Tools-OTS-FileSystemGlobbing-Match`) shall match include and exclude glob
patterns, including recursive `**` segments, against the files under a directory.

### Verification Approach

FileSystemGlobbing is a runtime library with no self-validation mode, so it is verified by integration test
evidence from the `GlobFileCollector` tests, which resolve patterns with the real package against files
created in a temporary directory.

### Test Scenarios

**Basic glob**: A single-folder glob returns the matching files. This scenario is tested by
`GlobFileCollector_Collect_BasicGlob_ReturnsMatchingFiles`.

**Recursive glob**: A `**` glob returns the files of nested folders. This scenario is tested by
`GlobFileCollector_Collect_RecursiveGlob_ReturnsNestedFiles`.

**Exclusion**: An exclusion pattern removes a previously included file. This scenario is tested by
`GlobFileCollector_Collect_ExclusionPattern_RemovesPreviouslyIncludedFile`.
