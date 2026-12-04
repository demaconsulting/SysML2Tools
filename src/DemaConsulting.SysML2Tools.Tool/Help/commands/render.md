---
title: render command
summary: Draw the views of a SysML v2 model as SVG or PNG diagrams.
tags:
  - reference
see-also:
  - views
  - commands
  - workspaces
examples:
  - name: svg
    kind: command
    language: shell
    description: Render every view of the model as SVG into the folder out.
    content: '{{tool}} render vehicle.sysml --output out'
    expect: |
      VehicleView.svg
      Rendered 1 view(s).
  - name: png
    kind: command
    language: shell
    description: Render the views as PNG images instead.
    content: '{{tool}} render vehicle.sysml --output out --format png'
    expect: 'VehicleView.png'
  - name: view
    kind: command
    language: shell
    description: Render only the view with the given name.
    content: '{{tool}} render vehicle.sysml --view VehicleView --output out'
    expect: 'Rendered 1 view(s).'
  - name: missing-view
    kind: command
    language: shell
    description: A view name that the model lacks is an error. Exits 1.
    content: '{{tool}} render vehicle.sysml --view Nope --output out'
    exit: 1
    expect: "error: view 'Nope' not found"
---
render loads the files as one workspace and writes one diagram per view,
named after the view, such as VehicleView.svg:

```shell
{{tool}} render vehicle.sysml --output out
```

It prints `Writing PATH` for each file and then `Rendered N view(s).`
(example: [[#svg]]). The folder is created when it is missing, and existing
files are replaced.

## Options

The full form is `{{tool}} render [options] FILE...`.

- --output DIR: Folder for the diagrams; default the current folder.
- --format FORMAT: svg (default) or png.
- --view NAME: Render only the named view.
- --auto: Draw the main part def when the model declares no view.
- --view-type KIND: The kind of a view made on demand (more in [[views]]).
- --view-target NAME: The element that view draws.
- --filter EXPR: Narrow that view to the elements that match.
- --walk-depth N: Limit the nesting depth that is drawn.
- --strict-unresolved: Report unresolved references as errors.

## Selection

Without --view, every declared view is drawn; with it, only that view, and
a name that the model lacks is an error that lists the views it has
(example: [[#missing-view]]). A model with no view writes nothing and
prints `No view declarations found in the workspace`, unless --auto is
given. An interconnection view leaves out the connections between a
boundary port and a part inside the element. View kinds, expose, and the
views made on demand with --view-type and --view-target have their own
topic (more in [[views]]).

## Diagnostics

The problems that lint reports are printed the same way (more in
[[commands/lint]]), and the views are still drawn. The command exits 1
when any is an error: a syntax error, or an unresolved reference with
--strict-unresolved (exit code 1 for models that have any).
