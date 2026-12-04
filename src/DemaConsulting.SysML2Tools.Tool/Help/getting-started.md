---
title: Getting started
summary: Install the tool, check that it works, and lint and render a first model.
aliases:
  - start
  - quickstart
  - examples
  - install
tags:
  - tutorial
order: 1
see-also:
  - commands
  - sysml-models
  - command-line
examples:
  - name: install-local
    kind: snippet
    language: shell
    save-as: install-local.sh
    description: Add the tool to the tool manifest of a repository.
    content: |
      dotnet new tool-manifest
      dotnet tool install --local DemaConsulting.SysML2Tools.Tool
  - name: ci-steps
    kind: snippet
    language: yaml
    save-as: ci-steps.yaml
    description: GitHub Actions steps that set up .NET and run the tool.
    content: |
      - name: Check out the repository
        uses: actions/checkout@v4
      - name: Set up .NET 10
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.x
      - name: Restore the local .NET tools
        run: dotnet tool restore
      - name: Run {{tool}}
        run: dotnet {{tool}} lint --strict-unresolved "docs/**/*.sysml"
      - name: Render the views
        run: dotnet {{tool}} render "docs/**/*.sysml" --output docs/generated
  - name: version
    kind: command
    language: shell
    description: Print the version and exit.
    content: '{{tool}} --version'
  - name: validate
    kind: command
    language: shell
    description: Run the built-in self-tests. Exits 0 when every test passes.
    content: '{{tool}} --validate'
    expect: 'Failed: 0'
  - name: lint
    kind: command
    language: shell
    description: Check the sample model for errors.
    content: '{{tool}} lint vehicle.sysml'
    expect: 'lint: no errors found.'
  - name: render
    kind: command
    language: shell
    description: Draw the views of the sample model as SVG files.
    content: '{{tool}} render vehicle.sysml --output out'
    expect: 'Rendered 1 view(s).'
  - name: topic
    kind: command
    language: shell
    description: Print a help topic, here the card of the lint command.
    content: '{{tool}} help lint'
    expect: '# lint command'
---
{{tool}} lints SysML v2 models, renders their views as diagrams, answers
questions about them, and exports them as JSON. It reads the SysML v2 files
that you name and writes only where you ask: render writes diagrams (to the
current folder by default), and --output, --log, and --results name the
other files it writes, creating their folders. --validate uses a temporary
folder.

1. Install it in your repository as a local tool. It needs the .NET 10 SDK
   and runs only on .NET 10, not on a later major version alone. A local
   tool runs as `dotnet {{tool}}`, as in every command below:

   ```shell
   dotnet new tool-manifest
   dotnet tool install --local DemaConsulting.SysML2Tools.Tool
   ```

2. Check it. The first command prints the version, and the second runs the
   built-in self-tests and exits 0 when all pass (more in
   [[self-validation]]):

   ```shell
   dotnet {{tool}} --version
   dotnet {{tool}} --validate
   ```

3. Save the sample model as vehicle.sysml (full file:
   [[sysml-models#sample]]), then lint it. It prints
   `lint: no errors found.` (every command: [[commands]]):

   ```shell
   dotnet {{tool}} lint vehicle.sysml
   ```

4. Render its views. This writes out/VehicleView.svg (more in [[views]]):

   ```shell
   dotnet {{tool}} render vehicle.sysml --output out
   ```

5. Ask about it: find elements and follow their dependencies and
   requirements (more in [[model-queries]]).

The other topics write commands as `{{tool}} ...`, the global form; with a
local tool, start them with `dotnet {{tool}}`.

## Help topics

Print any help topic with `{{tool}} help TOPIC`, and the card of a command
with `{{tool}} help COMMAND`, such as `{{tool}} help lint`. Add
`--search WORDS` to find a topic, and `--json` to get any help answer as
JSON.

## Install details

Skip `dotnet new tool-manifest` when .config/dotnet-tools.json already
exists, and commit that file. In GitHub Actions, set up .NET 10 with
actions/setup-dotnet, run `dotnet tool restore`, and then run
`dotnet {{tool}}` to lint the model and render its views (full steps:
[[#ci-steps]]).

For one machine, install it globally and run it as {{tool}}, without the
`dotnet` prefix:

```shell
dotnet tool install -g DemaConsulting.SysML2Tools.Tool
```

This help describes {{tool}} {{version}}.
