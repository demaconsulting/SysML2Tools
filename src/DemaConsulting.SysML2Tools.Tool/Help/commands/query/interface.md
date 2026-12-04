---
title: query interface verb
summary: List the ports and typed features that an element exposes.
tags:
  - reference
order: 8
see-also:
  - commands/query/connections
examples:
  - name: run
    kind: command
    language: shell
    description: List the ports of the part definition Engine.
    content: '{{tool}} query interface -e Vehicle::Engine vehicle.sysml'
    expect: '| Vehicle::Engine::fuelIn | port | FuelPort |'
---
interface lists the ports and the other typed features of one element:

```shell
{{tool}} query interface -e Vehicle::Engine vehicle.sysml
```

The Markdown report has a `**Ports & Typed Features**` table; Kind is the
feature keyword, such as `port`, `part`, or `attribute`, and Detail the
type with its multiplicity (example: [[#run]]). The common options of
query apply (more in [[commands/query]]).
