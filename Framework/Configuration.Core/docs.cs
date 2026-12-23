// ReSharper disable UnusedType.Global
#pragma warning disable IDE0130 // Namespace != folder
#pragma warning disable IDE1006 // Naming rule

namespace JJ.Framework.Configuration.Core.docs;

/// <summary>
/// Incomplete replacement for classic System.Configuration AppSettings.
/// Only supports the Get method, indexer, no writing.
/// </summary>
public struct _appsettingscoreinmanager;

/// <summary>
/// Gets an appSetting the classic way as strings.
/// </summary>
public struct _appsettingscore;

/// <summary>
/// Gets an appSetting using a strongly typed interface.
/// </summary>
public struct _appsettingscoreoft;

/// <summary>
/// Returns the section name used if none is provided expicitly.
/// Used internally to derive section names from the config object
/// or Assembly.
/// </summary>
public struct _getsectionname;

/// <summary>
/// <para>
/// Provides <c>System.Configuration</c>-like behavior,
/// so we can use <c>XML</c> configs like we're used to,
/// without legacy baggage nor painful migration to JSON.
/// </para>
/// 
/// <para>
/// Will not provide everything <c>System.Configuration</c> did.
/// Will find configs where you're used to.
/// And map to objects using <c>JJ.Framework.Xml</c>'s convenient mapping style.
/// </para>
/// </summary>
public struct _customconfigmanagercore;

/// <summary>
/// <para>
/// Gets an <c>appSetting</c> from the configuration file.
/// </para>
/// 
/// <para>
/// File is expected to be located next to the <c>exe</c> or entry-point <c>dll</c>.
/// </para>
/// 
/// <para>
/// Supported config file names: <c>app.config | web.config | {YourProjectName}.dll.config | 
/// testhost.dll.config | nCrunch.TaskRunner.DotNetCore.20.x64.dll.config</c>
/// </para>
/// 
/// <para>
/// A custom file name or location can be added using <c>CustomConfigManagerCore.SupportedConfigFilePaths.Add(...)</c>.
/// </para>
/// 
/// <para>
/// Example of config file content:
/// </para>
/// <code>
/// &lt;?xml version="1.0" encoding="utf-8"?&gt;
/// &lt;configuration&gt;
///   &lt;appSettings&gt;
///     &lt;add key="MySetting" value="10" /&gt;
///   &lt;/appSettings&gt;
/// &lt;/configuration&gt;
/// </code>
/// </summary>
public struct _get;

/// <summary>
/// <para>
/// Returns the config file name/path (in the <c>CurrentDirectory</c>)
/// from which <c>GetSection</c> will automatically read
/// (unless cached or overridden by <c>SetSection</c>.)
/// </para>
/// 
/// <para>
/// The <c>TryGet</c> variant will return null if no config file was found in the expected locations.<br/>
/// The <c>Get</c> variant will throw an exception if no file was found.
/// </para>
/// </summary>
public struct _getconfigfilepath;

/// <summary>
/// <para>
/// Gets an object with the config's data in it.<br/>
/// Returns what's provided using <c>SetSection</c> (with explicit options).
/// </para>
/// 
/// <para>
/// Or reads automatically from common files:<br/>
/// <c>app.config | web.config | {YourProjectName}.dll.config | 
/// testhost.dll.config | nCrunch.TaskRunner.DotNetCore.20.x64.dll.config</c>
/// </para>
/// 
/// <para>
/// Config sections optional; You can simply map any XML.<br/>
/// Use config sections with:
/// </para>
/// <list type="bullet">
///   <item><c>sectionName</c> (maps to any element name)</item>
///   <item><c>Assembly</c> name in lower case<br/>
///     <c>"MyAssembly.MyNamespace"</c> => <c>"myassembly.mynamespace"</c></item>
///   <item><c>TConfig</c>'s assembly name<br/>
///     (<c>MyAssembly.MyNamespace.MyConfigType</c> => <c>"myassembly.mynamespace"</c>)</item>
/// </list>
/// 
/// </summary>
/// <inheritdoc cref="_parameters" />
public struct _getsection;

/// <inheritdoc cref="_get" />
public struct _indexer;

/// <param name= "sectionName">
/// The name of the configuration section.
/// </param>
/// <param name= "assembly">
/// The Assembly provided would only
/// be used to derive the section name:
/// the assembly name converted to lower case letters.
/// </param>
/// <param name="obj">
/// An explicit config object, which omits XML parsing or reading out files altogether.
/// </param>
/// <param name="xml">
/// The XML content as string data, whose content will be parsed to a config object.
/// Providing this omits reading out files.
/// </param>
/// <param name="bytes">
/// The byte array from which XML can be read and parsed to a config object.
/// Providing this omits reading out an XML file and just uses the provided bytes.
/// </param>
/// <param name="stream">
/// The stream from which to read out the config XML which is then parsed to an object.
/// Providing this omits reading out an XML file and just uses the provided stream data.
/// </param>
/// <param name="filePath">
/// The relative or absolue file name or path.
/// This allows you to decide where your file is, instead of relying on assumptions about
/// standard names and locations.
/// </param>
/// <typeparam name="TConfig">
/// The object type to which the XML content will be mapped.
/// The properties are set to the content of the XML,
/// The section name is assumed to be this mapper type's
/// assembly name converted to lowercase,
/// unless a section name or Assembly parameter are provided explicitly.
/// </typeparam>
public struct _parameters;

/// <inheritdoc cref="_refreshsection" />
public struct _refreshallsections;

/// <summary>
/// Drops a cached configuration.
/// When you call <c>(Try)GetSecton</c> the XML will be re-read from disk.
/// Or call <c>SetSection</c> to provide the new config object.
/// </summary>
public struct _refreshsection;

/// <summary>
/// Configs are read from files automatically unless you provide 
/// a config object explicitly using <c>SetSection</c>.
/// You can directly provide a config object that is hashed under its type and (optional) section name.
/// You can also provide string, byte[] or Stream data or a file name or path (related to <c>CurrentDirectory</c>) to explicitly say where the config's coming from.
/// </summary>
/// <inheritdoc cref="_parameters" />
public struct _setsection;

/// <summary>
/// Gets or sets the config file names / paths (related to the CurrentDirectory).
/// Beware this is global state and can affect the whole configuration system.
/// </summary>
public struct _supportedconfigfilepaths;

/// <remarks>The <c>TryGetSection</c> variant returns null in case no config section was found.</remarks>
/// <inheritdoc cref="_getsection" />
public struct _trygetsection;

/// <inheritdoc cref="_getconfigfilepath"/>
public struct _trygetconfigfilepath;