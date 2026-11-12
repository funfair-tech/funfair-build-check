using System.Diagnostics;
using System.Xml;

namespace FunFair.BuildCheck.ProjectChecks.Helpers;

[DebuggerDisplay("Imported: {Path}")]
internal sealed record ImportedProjectFile(string Path, XmlDocument Xml);
