#include "StdAfx.h"
#include "rhinoSdkPlugInDeclare.h"
#include "SampleImportExportPluginPlugIn.h"
#include "Resource.h"

#include <algorithm>
#include <charconv>
#include <string>

// The plug-in object must be constructed before any plug-in classes derived
// from CRhinoCommand. The #pragma init_seg(lib) ensures that this happens.
#pragma warning( push )
#pragma warning( disable : 4073 )
#pragma init_seg( lib )
#pragma warning( pop )

// Rhino plug-in declaration
RHINO_PLUG_IN_DECLARE

// Rhino plug-in name
RHINO_PLUG_IN_NAME(L"SampleImportExportPlugin");

// Rhino plug-in id
RHINO_PLUG_IN_ID(L"6A8F7B21-5C4E-4A93-B0D7-2E1F9C63A845");

// Rhino plug-in version
RHINO_PLUG_IN_VERSION(__DATE__ "  " __TIME__)

// Rhino plug-in description
RHINO_PLUG_IN_DESCRIPTION(L"Rhino SDK Sample - SampleImportExportPlugin");

// Rhino plug-in icon resource id
RHINO_PLUG_IN_ICON_RESOURCE_ID(IDI_ICON1);

// Rhino plug-in developer declarations
RHINO_PLUG_IN_DEVELOPER_ORGANIZATION(L"Robert McNeel & Associates");
RHINO_PLUG_IN_DEVELOPER_ADDRESS(L"146 North Canal Street, Suite 320\r\nSeattle, WA 98103");
RHINO_PLUG_IN_DEVELOPER_COUNTRY(L"United States");
RHINO_PLUG_IN_DEVELOPER_PHONE(L"206-545-6877");
RHINO_PLUG_IN_DEVELOPER_FAX(L"206-545-7321");
RHINO_PLUG_IN_DEVELOPER_EMAIL(L"devsupport@mcneel.com");
RHINO_PLUG_IN_DEVELOPER_WEBSITE(L"http://www.rhino3d.com");
RHINO_PLUG_IN_UPDATE_URL(L"https://github.com/mcneel/rhino-developer-samples");

// The one and only CSampleImportExportPluginPlugIn object
static CSampleImportExportPluginPlugIn thePlugIn;

/////////////////////////////////////////////////////////////////////////////
// CSampleImportExportPluginPlugIn definition

CSampleImportExportPluginPlugIn& SampleImportExportPluginPlugIn()
{
  return thePlugIn;
}

CSampleImportExportPluginPlugIn::CSampleImportExportPluginPlugIn()
{
  m_plugin_version = RhinoPlugInVersion();
}

CSampleImportExportPluginPlugIn::~CSampleImportExportPluginPlugIn()
{
}

const wchar_t* CSampleImportExportPluginPlugIn::PlugInName() const
{
  return RhinoPlugInName();
}

const wchar_t* CSampleImportExportPluginPlugIn::PlugInVersion() const
{
  return m_plugin_version;
}

GUID CSampleImportExportPluginPlugIn::PlugInID() const
{
  return ON_UuidFromString(RhinoPlugInId());
}

BOOL CSampleImportExportPluginPlugIn::OnLoadPlugIn()
{
  return TRUE;
}

void CSampleImportExportPluginPlugIn::OnUnloadPlugIn()
{
}

BOOL CSampleImportExportPluginPlugIn::AddToPlugInHelpMenu() const
{
  return TRUE;
}

BOOL CSampleImportExportPluginPlugIn::OnDisplayPlugInHelp(HWND hWnd) const
{
  ON_wString url = RhinoPlugInUpdateURL();
  if (url.IsEmpty())
    return FALSE;
  ::ShellExecute(hWnd, L"open", url, nullptr, nullptr, SW_SHOWNORMAL);
  return TRUE;
}

const wchar_t* CSampleImportExportPluginPlugIn::FileHeader()
{
  return L"# Rhino SampleImportExportPlugin point file";
}

/////////////////////////////////////////////////////////////////////////////
// Option keys and defaults, used by the declarations and by ReadFile and WriteFile

namespace SampleOptions
{
  // Import
  constexpr const wchar_t* Scale = L"Scale";
  constexpr double DefaultScale = 1.0;
  constexpr const wchar_t* GroupPoints = L"GroupPoints";
  constexpr bool DefaultGroupPoints = false;

  // Export
  constexpr const wchar_t* Separator = L"Separator";
  constexpr const wchar_t* SeparatorComma = L"comma";
  constexpr const wchar_t* SeparatorSpace = L"space";
  constexpr const wchar_t* SeparatorTab = L"tab";
  constexpr const wchar_t* DefaultSeparator = SeparatorComma;
  constexpr const wchar_t* FullPrecision = L"FullPrecision";
  constexpr bool DefaultFullPrecision = true;
  constexpr const wchar_t* DecimalPlaces = L"DecimalPlaces";
  constexpr int DefaultDecimalPlaces = 6;
  constexpr int MinimumDecimalPlaces = 0;
  constexpr int MaximumDecimalPlaces = 15;

  static const char* SeparatorText(const ON_wString& separator)
  {
    if (separator == SeparatorSpace)
      return " ";
    if (separator == SeparatorTab)
      return "\t";
    return ",";
  }

  // Rhino puts every declared key in the dictionary. A plug-in that calls ReadFile or
  // WriteFile directly may leave keys out, so a missing key reads as its default.

  static bool GetBool(const ON_ArchivableDictionary& values, const wchar_t* key, bool default_value)
  {
    bool value = default_value;
    values.TryGetBool(key, value);
    return value;
  }

  static int GetInteger(const ON_ArchivableDictionary& values, const wchar_t* key, int default_value)
  {
    ON__INT32 value = default_value;
    values.TryGetInt32(key, value);
    return value;
  }

  static double GetNumber(const ON_ArchivableDictionary& values, const wchar_t* key, double default_value)
  {
    // Rhino passes a double. A direct caller may pass an ON__INT32.
    double value = default_value;
    ON__INT32 i = 0;
    if (!values.TryGetDouble(key, value) && values.TryGetInt32(key, i))
      value = i;
    return value;
  }

  static ON_wString GetString(const ON_ArchivableDictionary& values, const wchar_t* key, const wchar_t* default_value)
  {
    ON_wString value = default_value;
    values.TryGetString(key, value);
    return value;
  }
}

/////////////////////////////////////////////////////////////////////////////
// File types

void CSampleImportExportPluginPlugIn::AddFileType(ON_ClassArray<CRhinoFileType>& extensions, const CRhinoFileReadOptions& options)
{
  UNREFERENCED_PARAMETER(options);

  // The last argument adds an Options button to the file dialog. It opens the options
  // dialog Rhino builds from the declarations.
  CRhinoFileType ft(PlugInID(), L"Sample Point Files (*.samplepts)", L"samplepts", true);
  extensions.Append(ft);
}

void CSampleImportExportPluginPlugIn::AddFileType(ON_ClassArray<CRhinoFileType>& extensions, const CRhinoFileWriteOptions& options)
{
  UNREFERENCED_PARAMETER(options);

  // Deliberately the same description and extension as the read list. A format the
  // plug-in both reads and writes normally looks identical in both dialogs.
  CRhinoFileType ft(PlugInID(), L"Sample Point Files (*.samplepts)", L"samplepts", true);
  extensions.Append(ft);
}

/////////////////////////////////////////////////////////////////////////////
// Options

bool CSampleImportExportPluginPlugIn::GetFileIOOptionDeclarations(const CRhinoFileIOOptionsContext& context, CRhinoFileIOOptionDeclarations& declarations)
{
  // Interactive reads and writes show the options dialog. This lets the dialog offer
  // "don't show this dialog again"; the Options button in the file dialog still opens it,
  // and the ResetMessageBoxes command clears it.
  declarations.SetOfferDontShowAgain(true);

  if (CRhinoFileType::FileTypeDirection::Import == context.Direction())
  {
    declarations.AddNumber(RHCMDOPTNAME(SampleOptions::Scale), SampleOptions::DefaultScale, 1.0e-6, 1.0e6)
      .SetDescription(L"Multiplies every coordinate that is read");
    declarations.AddBool(RHCMDOPTNAME(SampleOptions::GroupPoints), RHCMDOPTVALUE(L"No"), RHCMDOPTVALUE(L"Yes"), SampleOptions::DefaultGroupPoints)
      .SetLabel(L"Put the points in a group");
    return true;
  }

  // Called again after every change, with the values so far in CurrentValues(), so an
  // option can follow another one. Declare the same keys every time; SetAvailable(false)
  // on one that does not apply.
  bool full_precision = SampleOptions::DefaultFullPrecision;
  if (nullptr != context.CurrentValues())
    context.CurrentValues()->GetBool(SampleOptions::FullPrecision, full_precision);

  declarations.AddList(RHCMDOPTNAME(SampleOptions::Separator), SampleOptions::DefaultSeparator)
    .AddChoice(RHCMDOPTVALUE(L"Comma"), SampleOptions::SeparatorComma)
    .AddChoice(RHCMDOPTVALUE(L"Space"), SampleOptions::SeparatorSpace)
    .AddChoice(RHCMDOPTVALUE(L"Tab"), SampleOptions::SeparatorTab);
  declarations.AddBool(RHCMDOPTNAME(SampleOptions::FullPrecision), RHCMDOPTVALUE(L"No"), RHCMDOPTVALUE(L"Yes"), SampleOptions::DefaultFullPrecision)
    .SetLabel(L"Full precision")
    .SetGroup(L"Numbers")
    .SetDescription(L"Write each coordinate with as many digits as it takes to read it back unchanged");
  declarations.AddInteger(RHCMDOPTNAME(SampleOptions::DecimalPlaces), SampleOptions::DefaultDecimalPlaces,
      SampleOptions::MinimumDecimalPlaces, SampleOptions::MaximumDecimalPlaces)
    .SetLabel(L"Decimal places")
    .SetGroup(L"Numbers")
    .SetAvailable(!full_precision);
  return true;
}

/////////////////////////////////////////////////////////////////////////////
// Reading

// Any of the separators WriteFile writes: comma, space or tab. std::from_chars and
// std::to_chars do not depend on the locale, so the file reads the same on every machine.
static bool ParsePoint(const char* line, ON_3dPoint& point)
{
  const char* separators = ", \t\r\n";
  const char* s = line + strspn(line, separators);
  if ('#' == *s)
    return false;

  double xyz[3] = {};
  int count = 0;
  while (0 != *s)
  {
    const size_t length = strcspn(s, separators);
    if (3 == count)
      return false;
    const std::from_chars_result r = std::from_chars(s, s + length, xyz[count]);
    if (std::errc() != r.ec || s + length != r.ptr)
      return false;
    count++;
    s += length;
    s += strspn(s, separators);
  }
  if (3 != count)
    return false;

  point = ON_3dPoint(xyz[0], xyz[1], xyz[2]);
  return true;
}

BOOL CSampleImportExportPluginPlugIn::ReadFile(const wchar_t* filename, int index, CRhinoDoc& doc, const CRhinoFileReadOptions& options)
{
  UNREFERENCED_PARAMETER(index);

  if (nullptr == filename || 0 == filename[0])
    return FALSE;

  const ON_ArchivableDictionary& values = options.OptionsDictionary();
  const double scale = SampleOptions::GetNumber(values, SampleOptions::Scale, SampleOptions::DefaultScale);
  const bool group_points = SampleOptions::GetBool(values, SampleOptions::GroupPoints, SampleOptions::DefaultGroupPoints);

  FILE* fp = nullptr;
  if (0 != _wfopen_s(&fp, filename, L"r"))
    fp = nullptr;
  if (nullptr == fp)
    return FALSE;

  ON_SimpleArray<const CRhinoObject*> points;
  char buffer[1024];
  while (nullptr != fgets(buffer, (int)sizeof(buffer), fp))
  {
    ON_3dPoint point;
    if (ParsePoint(buffer, point))
    {
      const CRhinoPointObject* point_obj = doc.AddPointObject(point * scale);
      if (nullptr != point_obj)
        points.Append(point_obj);
    }
  }

  fclose(fp);

  if (group_points && points.Count() > 0)
    doc.m_group_table.AddGroup(points);

  if (points.Count() > 0)
    doc.Redraw();

  RhinoApp().Print(L"Read %d points from %s\n", points.Count(), filename);

  return TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// Writing

// places < 0 appends the shortest text that reads back as the same double.
static void AppendNumber(std::string& text, double value, int places)
{
  // Fixed notation of the largest double with 15 decimal places is 326 characters.
  char buffer[400];
  const std::to_chars_result r = places < 0
    ? std::to_chars(buffer, buffer + sizeof(buffer), value)
    : std::to_chars(buffer, buffer + sizeof(buffer), value, std::chars_format::fixed, places);
  text.append(buffer, r.ptr);
}

int CSampleImportExportPluginPlugIn::WriteFile(const wchar_t* filename, int index, CRhinoDoc& doc, const CRhinoFileWriteOptions& options)
{
  UNREFERENCED_PARAMETER(index);

  if (nullptr == filename || 0 == filename[0])
    return 0;

  const ON_ArchivableDictionary& values = options.OptionsDictionary();
  const char* separator = SampleOptions::SeparatorText(
    SampleOptions::GetString(values, SampleOptions::Separator, SampleOptions::DefaultSeparator));
  int places = -1;
  if (!SampleOptions::GetBool(values, SampleOptions::FullPrecision, SampleOptions::DefaultFullPrecision))
  {
    places = SampleOptions::GetInteger(values, SampleOptions::DecimalPlaces, SampleOptions::DefaultDecimalPlaces);
    // Rhino keeps the value in the declared range; a plug-in calling WriteFile directly may not.
    places = std::clamp(places, SampleOptions::MinimumDecimalPlaces, SampleOptions::MaximumDecimalPlaces);
  }

  // Export writes only what is selected; Save writes everything.
  const bool bSelectedOnly = options.SelectedObjectFilter() ? true : false;

  ON_SimpleArray<ON_3dPoint> points;
  CRhinoObjectIterator it(doc, CRhinoObjectIterator::normal_objects, CRhinoObjectIterator::active_objects);
  it.SetObjectFilter(ON::point_object);
  for (const CRhinoObject* obj = it.First(); nullptr != obj; obj = it.Next())
  {
    if (bSelectedOnly && !obj->IsSelected())
      continue;
    const CRhinoPointObject* point_obj = CRhinoPointObject::Cast(obj);
    if (nullptr != point_obj)
      points.Append(point_obj->Point().point);
  }

  FILE* fp = nullptr;
  if (0 != _wfopen_s(&fp, filename, L"w"))
    fp = nullptr;
  if (nullptr == fp)
    return 0;

  fprintf(fp, "%ls\n", FileHeader());
  std::string line;
  for (int i = 0; i < points.Count(); i++)
  {
    line.clear();
    AppendNumber(line, points[i].x, places);
    line += separator;
    AppendNumber(line, points[i].y, places);
    line += separator;
    AppendNumber(line, points[i].z, places);
    line += '\n';
    fputs(line.c_str(), fp);
  }

  fclose(fp);

  RhinoApp().Print(L"Wrote %d points to %s\n", points.Count(), filename);

  return 1;
}
