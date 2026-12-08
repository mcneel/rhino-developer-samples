SampleImportExportPluginCS
==========================

Sample C# RhinoCommon plug-in that both reads and writes a file format from a single
plug-in class, `Rhino.PlugIns.ImportExportPlugIn`.

The C++ counterpart is `cpp/SampleImportExportPlugin`.

What it does
--------------------
Reads and writes `.sampleptscs`, a text file holding one `x,y,z` point per line. Export
writes the selected point objects; Save writes all of them. Both file dialogs show an
Options button, which reaches a different override per direction.

`ImportExportPlugIn` is a sibling of `FileImportPlugIn` and `FileExportPlugIn`, not a
child of either, so a plug-in derives from one of the three. Its two `AddFileTypes`
overloads build two separately indexed lists: the same index means different things to
`ReadFile` and to `WriteFile`.

Building Sample
--------------------
`Rhino.PlugIns.ImportExportPlugIn` is not in a published RhinoCommon package yet, so the
project references a Rhino source tree instead of the NuGet package. Point it at yours:

    dotnet build -p:RhinoSourceBin=C:\mcneel\rhino9x\src4\bin\Debug\netcore
    dotnet build -p:RhinoSourceBin=$HOME/mcneel/rhino9x/src4/bin/DebugMacRhino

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
