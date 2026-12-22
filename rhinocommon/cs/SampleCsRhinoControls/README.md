SampleCsRhinoControls
=====================

A Rhino 9 plug-in that adds a **Rhino Controls** panel. The panel shows the public controls in `Rhino.UI.Controls`, the same controls Rhino builds its own panels from, laid out with Rhino's own padding and spacing. Each control has an info button next to it that opens its section of the [Rhino Controls guide](https://developer.rhino3d.com/guides/eto/rhino-specific/controls/).

The panel covers:

- **Top row**: `TopRowButtonLayout`, above the sections
- **Buttons**: `ImageButton`, `ImageToolTipButton`, `LockButton`, `SegmentedButton` (Eto), `OSnapButtonToggle`, `AddRemoveButton`
- **Labels and Dividers**: `LabelSeparator`, `Divider`, `StaticAlignedLabel`
- **Input**: `CheckBox` and `RadioButtonList` (Eto), `Slider`, `NumericUpDownWithUnitParsing`, `DisplayAndPrintColorPicker`, `RichTextAreaWithAlternateText`
- **Grouping**: `RhinoGroupBox`, `RhinoIndentedPanel`, `PanelWithBorder`
- **Layout**: `RhinoLayout`, `RhinoPanelTableLayout`, `RhinoButtonRow`, `EtoCollapsibleSectionHolder`
- **Rhino Icons**: Rhino's general-purpose icons from `Rhino.Resources.ResourceIds`
- **Viewport**: `ViewportControl`, in a window of its own

Building Sample
---------------
To build the sample, you are going to need:

* Rhinoceros 9 (http://www.rhino3d.com)
* Microsoft Visual C# 2022, or the .NET 9 SDK

Open `SamplesCs.sln`, or build from this folder:

```
dotnet build -c Release
```

Like the other samples in this folder, this builds into the shared `rhinocommon/cs/bin` folder: `bin/net48/SampleCsRhinoControls.rhp` for Rhino on Windows and `bin/net9.0/SampleCsRhinoControls.rhp` for Rhino on Windows and Mac.

Package with Yak
----------------

Copy the files from `rhinocommon/cs/bin` into a folder for the package, with the manifest and icon at the top and one folder per target framework:

```
dist/
├── manifest.yml
├── icon.png                      (from Resources/)
├── net48/
│   └── SampleCsRhinoControls.rhp
└── net9.0/
    ├── SampleCsRhinoControls.rhp
    ├── SampleCsRhinoControls.deps.json
    └── SampleCsRhinoControls.runtimeconfig.json
```

Then run Yak in that folder:

```
# Windows
"C:\Program Files\Rhino 9\System\Yak.exe" build --platform any

# Mac
"/Applications/Rhino 9.app/Contents/Resources/bin/yak" build --platform any
```

This creates `samplecsrhinocontrols-9.0.0-rh9_0-any.yak`. Drag it onto Rhino to install it, or see [Creating a Multi-targeted Rhino Plug-In Package](https://developer.rhino3d.com/guides/yak/creating-a-multi-targeted-rhino-plugin-package/) to publish it.

Run
---

Run the `SampleCsRhinoControls` command to open the panel.

Legal Stuff
-----------
Copyright © 2013-2026, Robert McNeel & Associates. All Rights Reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to use,
copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the
Software.

THIS SOFTWARE IS PROVIDED "AS IS" WITHOUT EXPRESS OR IMPLIED WARRANTY. ALL IMPLIED
WARRANTIES OF FITNESS FOR ANY PARTICULAR PURPOSE AND OF MERCHANTABILITY ARE HEREBY
DISCLAIMED.

Rhinoceros is a registered trademark of Robert McNeel & Associates.
