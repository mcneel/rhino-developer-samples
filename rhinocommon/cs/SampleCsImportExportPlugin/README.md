SampleCsImportExportPlugin
==========================

Sample C# RhinoCommon plug-in that both reads and writes a file format from a single
plug-in class, `Rhino.PlugIns.ImportExportPlugIn`.

The C++ counterpart is `cpp/SampleImportExportPlugin`.

What it does
--------------------
Reads and writes `.sampleptscs`, a text file holding one point per line. Export
writes the selected point objects; Save writes all of them.

`ImportExportPlugIn` is a sibling of `FileImportPlugIn` and `FileExportPlugIn`, not a
child of either, so a plug-in derives from one of the three. Its two `AddFileTypes`
overloads build two separately indexed lists: the same index means different things to
`ReadFile` and to `WriteFile`.

Options
--------------------
The plug-in declares its options instead of asking for them: `CreateFileIOOptionsProvider`
returns a `Rhino.FileIO.FileIOOptionsProvider`, and Rhino passes the resolved values to
`ReadFile` and `WriteFile` in the `OptionsDictionary`.

| Direction | Key | Type | Default |
| --- | --- | --- | --- |
| Import | `Scale` | Number, 0.000001 to 1000000 | 1.0 |
| Import | `GroupPoints` | Bool | false |
| Export | `Separator` | List: `comma`, `space`, `tab` | `comma` |
| Export | `FullPrecision` | Bool | true |
| Export | `DecimalPlaces` | Integer, 0 to 15; available when `FullPrecision` is false | 6 |

From the declarations Rhino provides:

- the options dialog of an interactive Import, Open, Export or Save As, and of the Options
  button in the file dialog, with "don't show this dialog again";
- the command line options of `-Import` and `-Export`;
- saving the values in the plug-in's settings;
- the same options for a script or plug-in that passes them in an options dictionary, for
  example `RhinoDoc.Export(path, dictionary)`.

`ReadFile` and `WriteFile` read every key with a default, because a plug-in that calls them
directly may leave keys out.

Not shown here: localized option names (`LocalizeStringPair`), an Action option, a
MeshParameters option, `OnFileIOOptionChanged`, keeping existing settings keys
(`LoadFileIOOptions`/`SaveFileIOOptions`), and a provider's own options dialog
(`ShowFileIOOptionsDialog`).

Building Sample
--------------------
`Rhino.PlugIns.ImportExportPlugIn` and `Rhino.FileIO.FileIOOptionsProvider` are in Rhino 10
and not in a published RhinoCommon package yet, so the project references a Rhino 10 source
tree instead of the NuGet package. Point it at yours:

    dotnet build -p:RhinoSourceBin=C:\mcneel\rhino10x\src4\bin\Debug\netcore
    dotnet build -p:RhinoSourceBin=$HOME/mcneel/rhino10x/src4/bin/DebugMacRhino

Without the property, the project uses the path above for the operating system it builds on.
Replace the `Reference` group in the `.csproj` with a
`PackageReference` to RhinoCommon once the class ships, and add the project to
`SamplesCs.sln` then — adding it now would break that solution for anyone without a source
tree at the path above.

The project targets `net9.0` with no UI framework, so it builds and runs on Windows, Mac
and Linux.

Legal Stuff
--------------------
Copyright © 2026, Robert McNeel & Associates. All Rights Reserved.

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to use,
copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the
Software.

THIS SOFTWARE IS PROVIDED "AS IS" WITHOUT EXPRESS OR IMPLIED WARRANTY. ALL IMPLIED
WARRANTIES OF FITNESS FOR ANY PARTICULAR PURPOSE AND OF MERCHANTABILITY ARE HEREBY
DISCLAIMED.
