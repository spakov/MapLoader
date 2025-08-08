using MapLoader.DataHelper;
using MapLoader.DataHelper.Exceptions;
using MapLoader.Fields;
using MapLoader.JsonUtil;
using MapLoader.Models;
using MapLoader.SMAPI.ContentPacks;
using StardewModdingAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MapLoader.SMAPI
{
    /// <summary>
    /// Manages interfacing with the SMAPI console API.
    /// </summary>
    internal class ConsoleManager
    {
        /// <summary>
        /// Sets the terminal to bright yellow, useful for highlighting text.
        /// </summary>
        internal const string AnsiHighlight = "\u001b[96m";

        /// <summary>
        /// Sets the terminal to bright cyan, useful for highlighting text.
        /// </summary>
        /// <remarks>Used to emphasize text that the user can type.</remarks>
        internal const string AnsiEntryHighlight = "\u001b[93m";

        /// <summary>
        /// Resets the terminal to its standard configuration.
        /// </summary>
        internal const string AnsiReset = "\u001b[0m";

        /// <summary>
        /// The name of a <c>help</c> subcommand to handle.
        /// </summary>
        private const string HelpSubcommand = "Help";

        /// <summary>
        /// The name of an <c>info</c> subcommand to handle.
        /// </summary>
        private const string InfoSubcommand = "Info";

        /// <summary>
        /// The name of a <c>runtime</c> subcommand to handle.
        /// </summary>
        private const string RuntimeSubcommand = "Runtime";

        /// <summary>
        /// The name of a <c>schema</c> subcommand to handle.
        /// </summary>
        private const string SchemaSubcommand = "Schema";

        /// <summary>
        /// Commands to register with SMAPI.
        /// </summary>
        /// <remarks>These are all aliases of the single command that the mod
        /// implements.</remarks>
        private static readonly string[] s_commands =
        {
            "MapLoader",
            "ml"
        };

        private readonly ModManager _modManager;
        private ContentPackManager? _contentPackManager;

        /// <summary>
        /// Initializes a <see cref="ConsoleManager"/>.
        /// </summary>
        /// <param name="modManager">The <see cref="ModManager"/>.</param>
        public ConsoleManager(ModManager modManager)
        {
            _modManager = modManager;
        }

        public void ContentPacksInitialized(ContentPackManager contentPackManager)
        {
            _contentPackManager = contentPackManager;

            try
            {
                foreach (string command in s_commands)
                {
                    _modManager.AddConsoleCommand(
                        command,
                        I18n.ConsoleManager_Summary(
                            name: _modManager.Name
                        ),
                        HandleCommand
                    );
                }
            }
            catch (ArgumentException)
            {
            }
        }

        /// <summary>
        /// Handles a console command.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <param name="args">Arguments to the command.</param>
        private void HandleCommand(string command, string[] args)
        {
            StringBuilder output = new();

            if (args.Length == 0)
            {
                output.Append(
                    I18n.ConsoleManager_Summary(
                        name: _modManager.Name
                    )
                );
                output.Append("\r\n\r\n");
                output.Append(
                    I18n.ConsoleManager_Usage(
                        name: _modManager.Name,
                        hl: AnsiEntryHighlight,
                        nohl: AnsiReset,
                        command: command
                    )
                );
                output.Append("\r\n\r\n");
                output.Append(
                    I18n.ConsoleManager_Help_Usage(
                        name: _modManager.Name,
                        command: command,
                        subcommand: HelpSubcommand
                    )
                );

                Log(output.ToString());

                return;
            }

            HandleSubcommand(command, args);
        }

        /// <summary>
        /// Handles a console subcommand.
        /// </summary>
        /// <remarks>This mod defines a subcommand as the argument immediately
        /// after the command, i.e., <c>args[0]</c>.</remarks>
        /// <param name="command"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='command']"/></param>
        /// <param name="args"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='args']"/></param>
        private void HandleSubcommand(string command, string[] args)
        {
            if (string.Equals(args[0], HelpSubcommand, StringComparison.OrdinalIgnoreCase))
            {
                Log(Help(command));
                return;
            }

            if (string.Equals(args[0], InfoSubcommand, StringComparison.OrdinalIgnoreCase))
            {
                HandleInfo(command, args);
                return;
            }

            if (string.Equals(args[0], RuntimeSubcommand, StringComparison.OrdinalIgnoreCase))
            {
                HandleRuntime(command, args);
                return;
            }

            if (string.Equals(args[0], SchemaSubcommand, StringComparison.OrdinalIgnoreCase))
            {
                HandleSchema(command, args);
                return;
            }

            Error(
                I18n.ConsoleManager_UnknownSubcommand(
                    command: command,
                    subcommand: args[0],
                    help: HelpSubcommand
                )
            );
        }

        /// <summary>
        /// Generates help information.
        /// </summary>
        /// <param name="command"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='command']"/></param>
        /// <returns>Help information.</returns>
        private string Help(string command)
        {
            StringBuilder helpText = new();

            helpText.Append(I18n.ConsoleManager_Summary(name: _modManager.Name));
            helpText.Append("\r\n\r\n");

            helpText.Append(
                I18n.ConsoleManager_Info_Usage(
                    name: _modManager.Name,
                    command: command,
                    subcommand: InfoSubcommand
                )
            );
            helpText.Append("\r\n\r\n");

            helpText.Append(
                I18n.ConsoleManager_Runtime_Usage(
                    name: _modManager.Name,
                    command: command,
                    subcommand: RuntimeSubcommand
                )
            );
            helpText.Append("\r\n\r\n");

            helpText.Append(
                I18n.ConsoleManager_Schema_Usage(
                    name: _modManager.Name,
                    command: command,
                    subcommand: SchemaSubcommand
                )
            );
            helpText.Append("\r\n\r\n");

            helpText.Append(
                I18n.ConsoleManager_Help_Usage(
                    name: _modManager.Name,
                    command: command,
                    subcommand: HelpSubcommand
                )
            );

            return helpText.ToString();
        }

        /// <summary>
        /// Handles the <c>info</c> subcommand or prints an error if its
        /// arguments are invalid.
        /// </summary>
        /// <remarks>This mod defines a subcommand as the argument immediately
        /// after the command, i.e., <c>args[0]</c>.</remarks>
        /// <param name="command"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='command']"/></param>
        /// <param name="args"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='args']"/></param>
        private void HandleInfo(string command, string[] args)
        {
            if (args.Length == 3)
            {
                Log(
                    I18n.ConsoleManager_Schema_Usage(
                        name: _modManager.Name,
                        command: command,
                        subcommand: SchemaSubcommand
                    )
                );

                return;
            }

            if (args.Length < 2)
            {
                // TODO: replace this with something else
                Log(
                    I18n.ConsoleManager_Info_Info(
                        name: _modManager.Name,
                        command: command,
                        subcommand: InfoSubcommand,
                        runtime: RuntimeSubcommand,
                        schema: SchemaSubcommand,
                        hl: AnsiHighlight,
                        hle: AnsiEntryHighlight,
                        nohl: AnsiReset,
                        pathSeparator: Data.PathSeparator,
                        configurationMap: _contentPackManager!.PrototypeData.AsTree()
                    )
                );

                return;
            }

            if (!DispatchInfo(args))
            {
                Error(
                    I18n.ConsoleManager_Schema_Unknown(
                        command: command,
                        path: args[1],
                        subcommand: SchemaSubcommand
                    )
                );
            }
        }

        /// <summary>
        /// Prints informative documentation to the console for the supplied
        /// key.
        /// </summary>
        /// <remarks>The action is run against the argument immediately after
        /// the subcommand, i.e., <c>args[1]</c>.</remarks>
        /// <param name="args"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='args']"/></param>
        /// <returns><c>true</c> if the action was executed successfully (i.e.,
        /// the key the user provided exists) or <c>false</c>
        /// otherwise.</returns>
        private bool DispatchInfo(string[] args)
        {
            System.Console.WriteLine("DispatchSchema()");
            try
            {
                Model model = _contentPackManager!.PrototypeData.As<Model>(args[1]);
                Log($"\r\n{Json.Serialize(model.GenerateSchemaJson())}");
                return true;
            }
            catch (InternalDataException)
            {
            }

            try
            {
                Field field = _contentPackManager!.PrototypeData.As<Field>(args[1]);
                Log($"\r\n{Json.Serialize(field.GenerateSchemaJson())}");
                return true;
            }
            catch (InternalDataException)
            {
            }

            return false;
        }

        /// <summary>
        /// Handles the <c>runtime</c> subcommand or prints an error if its
        /// arguments are invalid.
        /// </summary>
        /// <remarks>This mod defines a subcommand as the argument immediately
        /// after the command, i.e., <c>args[0]</c>.</remarks>
        /// <param name="command"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='command']"/></param>
        /// <param name="args"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='args']"/></param>
        private void HandleRuntime(string command, string[] args)
        {
            // We need a mod ID
            if (args.Length < 2)
            {
                Log(
                    I18n.ConsoleManager_Runtime_Info(
                        name: _modManager.Name,
                        command: command,
                        subcommand: RuntimeSubcommand,
                        hl: AnsiEntryHighlight,
                        nohl: AnsiReset,
                        contentPackList: _contentPackManager!.ContentPacks.List(AnsiEntryHighlight, AnsiReset)
                    )
                );

                return;
            }

            // We need a data path
            if (args.Length < 3)
            {
                if (_contentPackManager!.ContentPacks.ContainsKey(args[1]))
                {
                    Log(
                        I18n.ConsoleManager_Runtime_Map(
                            name: _modManager.Name,
                            command: command,
                            subcommand: RuntimeSubcommand,
                            contentPackID: args[1],
                            patchedIndicator: DataTreeGenerator.PatchedIndicator,
                            hl: AnsiEntryHighlight,
                            nohl: AnsiReset,
                            runtimeMap: _contentPackManager!.ContentPacks[args[1]].Data.AsTree(considerPatching: true)
                        )
                    );
                }
                else
                {
                    Error(
                        I18n.ConsoleManager_Runtime_UnknownContentPackId(
                            command: command,
                            subcommand: RuntimeSubcommand,
                            contentPackID: args[1]
                        )
                    );
                }

                return;
            }

            // We have everything we need
            if (_contentPackManager!.ContentPacks.ContainsKey(args[1]))
            {
                if (!DispatchRuntime(_contentPackManager!.ContentPacks[args[1]].Data, args))
                {
                    Error(
                        I18n.ConsoleManager_Runtime_UnknownPath(
                            command: command,
                            subcommand: RuntimeSubcommand,
                            contentPackID: args[1],
                            path: args[2]
                        )
                    );
                }
            }
            else
            {
                Error(
                    I18n.ConsoleManager_Runtime_UnknownContentPackId(
                        command: command,
                        subcommand: RuntimeSubcommand,
                        contentPackID: args[1]
                    )
                );
            }
        }

        /// <summary>
        /// Prints runtime values to the console for the supplied key.
        /// </summary>
        /// <remarks>The action is run against the argument immediately after
        /// the content pack ID, i.e., <c>args[2]</c>.</remarks>
        /// <param name="data">The <see cref="Data"/> object for which to print
        /// runtime values.</param>
        /// <param name="args"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='args']"/></param>
        /// <returns><c>true</c> if the action was executed successfully (i.e.,
        /// the key the user provided exists) or <c>false</c>
        /// otherwise.</returns>
        private bool DispatchRuntime(Data data, string[] args)
        {
            try
            {
                Model model = data.As<Model>(args[2]);
                Log($"\r\n{Json.Serialize(model.GenerateRuntimeJson())}");
                return true;
            }
            catch (InternalDataException)
            {
            }

            try
            {
                Field field = data.As<Field>(args[2]);
                Log($"\r\n{Json.Serialize(field.GenerateRuntimeJson())}");
                return true;
            }
            catch (InternalDataException)
            {
            }

            return false;
        }

        /// <summary>
        /// Handles the <c>schema</c> subcommand or prints an error if its
        /// arguments are invalid.
        /// </summary>
        /// <remarks>This mod defines a subcommand as the argument immediately
        /// after the command, i.e., <c>args[0]</c>.</remarks>
        /// <param name="command"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='command']"/></param>
        /// <param name="args"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='args']"/></param>
        private void HandleSchema(string command, string[] args)
        {
            if (args.Length == 3)
            {
                Log(
                    I18n.ConsoleManager_Schema_Usage(
                        name: _modManager.Name,
                        command: command,
                        subcommand: SchemaSubcommand
                    )
                );

                return;
            }

            if (args.Length < 2)
            {
                Log(
                    I18n.ConsoleManager_Schema_Info(
                        name: _modManager.Name,
                        command: command,
                        subcommand: SchemaSubcommand,
                        hle: AnsiEntryHighlight,
                        nohl: AnsiReset,
                        schemaMap: _contentPackManager!.PrototypeData.AsTree()
                    )
                );

                return;
            }

            if (!DispatchJsonSchema(args))
            {
                Error(
                    I18n.ConsoleManager_Schema_Unknown(
                        command: command,
                        path: args[1],
                        subcommand: SchemaSubcommand
                    )
                );
            }
        }

        /// <summary>
        /// Prints JSON Schema to the console for the supplied key.
        /// </summary>
        /// <remarks>The action is run against the argument immediately after
        /// the subcommand, i.e., <c>args[1]</c>.</remarks>
        /// <param name="args"><inheritdoc cref="HandleCommand"
        /// path="/param[@name='args']"/></param>
        /// <returns><c>true</c> if the action was executed successfully (i.e.,
        /// the key the user provided exists) or <c>false</c>
        /// otherwise.</returns>
        private bool DispatchJsonSchema(string[] args)
        {
            System.Console.WriteLine("DispatchJsonSchema()");
            try
            {
                Model model = _contentPackManager!.PrototypeData.As<Model>(args[1]);
                Log($"\r\n{Json.Serialize(model.GenerateSchemaJsonSchema())}");
                return true;
            }
            catch (InternalDataException)
            {
            }

            return false;
        }

        /// <summary>
        /// Logs a message at <see cref="LogLevel.Trace"/>.
        /// </summary>
        /// <param name="message"><inheritdoc cref="IMonitor.Log"
        /// path="/param[@name='message']"/></param>
        public void Trace(string message) => _modManager.Log(message, LogLevel.Trace);

        /// <summary>
        /// Logs a message at <see cref="LogLevel.Debug"/>.
        /// </summary>
        /// <param name="message"><inheritdoc cref="IMonitor.Log"
        /// path="/param[@name='message']"/></param>
        public void Debug(string message) => _modManager.Log(message, LogLevel.Debug);

        /// <summary>
        /// Logs a message at <see cref="LogLevel.Info"/>.
        /// </summary>
        /// <param name="message"><inheritdoc cref="IMonitor.Log"
        /// path="/param[@name='message']"/></param>
        public void Log(string message) => _modManager.Log(message, LogLevel.Info);

        /// <summary>
        /// Logs a message at <see cref="LogLevel.Warn"/>.
        /// </summary>
        /// <param name="message"><inheritdoc cref="IMonitor.Log"
        /// path="/param[@name='message']"/></param>
        /// <param name="prettyPrint">Whether to format the message directly
        /// for output to the user.</param>
        public void Warn(string message, bool prettyPrint = false)
        {
            if (prettyPrint)
            {
                _modManager.Log(I18n.Warning_PrettyPrint(message), LogLevel.Warn);
            }
            else
            {
                _modManager.Log(message, LogLevel.Warn);
            }
        }

        /// <summary>
        /// Logs a message at <see cref="LogLevel.Error"/>.
        /// </summary>
        /// <param name="message"><inheritdoc cref="IMonitor.Log"
        /// path="/param[@name='message']"/></param>
        /// <param name="prettyPrint">Whether to format the message directly
        /// for output to the user.</param>
        public void Error(string message, bool prettyPrint = false)
        {
            if (prettyPrint)
            {
                _modManager.Log(I18n.Error_PrettyPrint(message), LogLevel.Error);
            }
            else
            {
                _modManager.Log(message, LogLevel.Error);
            }
        }
    }

    /// <summary>
    /// Implements methods associated with textual tree generation.
    /// </summary>
    internal static class DataTreeGenerator
    {
        /// <summary>
        /// A marker to append to tree nodes indicating that it has been
        /// patched.
        /// </summary>
        internal const string PatchedIndicator = "\u001b[92m✓\u001b[0m";

        /// <summary>
        /// Used to track which "bars" need to be displayed.
        /// </summary>
        private static List<int>? s_skipBars;

        /// <summary>
        /// Prints a <see cref="Data"/> in a textual tree representation.
        /// </summary>
        /// <remarks>
        /// <para>This is an extension method.</para>
        /// <para>Relies on recursion. Heavily inspired by the Windows
        /// <c>TREE</c> program, though I have no idea if it achieves its goal
        /// in a similar way.</para>
        /// </remarks>
        /// <param name="data">The <see cref="Data"/> to print.</param>
        /// <param name="considerPatching">Whether to append
        /// <see cref="PatchedIndicator"/> to the node if it has been patched
        /// into the game.</param>
        /// <param name="indentLevel">The indent level for this
        /// invocation.</param>
        /// <returns>A tree.</returns>
        public static string AsTree(this Data data, bool considerPatching = false, int indentLevel = 0)
        {
            StringBuilder tree = new();

            if (indentLevel == 0)
            {
                s_skipBars = new();

                tree.Append(Indent(indentLevel));
                tree.Append(Basename(data.Path));

                if (considerPatching && data.IsPatched())
                {
                    tree.Append(' ');
                    tree.Append(PatchedIndicator);
                }

                tree.Append("\r\n");
            }

            Data children = data.Children();

            int i = 0;
            foreach (Data child in children)
            {
                tree.Append(Indent(indentLevel));

                if (i < children.Count - 1)
                {
                    tree.Append('├');
                }
                else
                {
                    tree.Append('└');
                    s_skipBars!.Add(indentLevel);
                }

                tree.Append("───");
                tree.Append(Basename(child.Path, withLeadingPathSeparator: false));

                if (considerPatching && child.IsPatched())
                {
                    tree.Append(' ');
                    tree.Append(PatchedIndicator);
                }

                tree.Append("\r\n");
                tree.Append(child.AsTree(considerPatching, indentLevel + 1));

                i++;
            }

            s_skipBars!.Remove(indentLevel);

            return tree.ToString();
        }

        /// <summary>
        /// Strips all leading portions of a <see cref="Data"/> path, keeping
        /// only the key portion.
        /// </summary>
        /// <param name="path">The path to strip.</param>
        /// <param name="withLeadingPathSeparator">Whether to prepend a
        /// <see cref="Data.PathSeparator"/> character.</param>
        /// <returns></returns>
        private static string Basename(string path, bool withLeadingPathSeparator = true) => $"{ConsoleManager.AnsiEntryHighlight}{(withLeadingPathSeparator ? Data.PathSeparator.ToString() : string.Empty)}{path.Split(Data.PathSeparator).Last()}{ConsoleManager.AnsiReset}";

        /// <summary>
        /// Indents a line of tree output.
        /// </summary>
        /// <param name="indentLevel">Indent level.</param>
        /// <returns>Indented line prefix.</returns>
        private static string Indent(int indentLevel)
        {
            StringBuilder indent = new();

            for (int i = 0; i < indentLevel; i++)
            {
                if (!s_skipBars!.Contains(i))
                {
                    indent.Append('│');
                }
                else
                {
                    indent.Append(' ');
                }

                indent.Append("   ");
            }

            return indent.ToString();
        }
    }
}
