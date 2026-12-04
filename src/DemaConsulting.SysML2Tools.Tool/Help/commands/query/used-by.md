---
title: query used-by verb
summary: List the elements that use a given element, the reverse of uses.
tags:
  - reference
order: 2
see-also:
  - commands/query/uses
  - commands/query/impact
examples:
  - name: run
    kind: command
    language: shell
    description: List what uses the part definition Engine.
    content: '{{tool}} query used-by -e Vehicle::Engine vehicle.sysml'
    expect: '| Vehicle::Car::engine | typing | part |'
---
used-by follows the incoming references of one element:

```shell
{{tool}} query used-by -e Vehicle::Engine vehicle.sysml
```

It answers "what depends on this element?" with the elements that
reference it directly, such as subtypes, features typed by it, and the
sources of dependency statements. Only direct references count; impact
reports everything a change reaches (more in [[commands/query/impact]]).
Imports are not reported: a package that imports the element is not
listed.

The Markdown report has a `**Used By**` table; Kind is the kind of the
reference and Detail the kind of the user (example: [[#run]]). The common
options of query apply (more in [[commands/query]]).
