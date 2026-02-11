using System;
using System.Diagnostics;

namespace Slb.Planck.Apis.AppStore.V1.Messages
{
    /// <summary>Plugin user assignable features</summary>
    [DebuggerDisplay("{Id,nq}")]
    public sealed class PluginFeature
    {
        /// <summary>Feature unique id</summary>
        public string Id { get; set; }

        /// <summary>Feature friendly name</summary>
        public string Name { get; set; }

        /// <summary>Feature description</summary>
        public string? Description { get; set; }

        /// <summary>Feature target application: setup / execution</summary>
        public string Target { get; set; }
    }

    [DebuggerDisplay("{Name,nq}")]
    public sealed class PluginDependency
    {
        /// <summary>Package or Plugin Id</summary>
        public string Name { get; set; }

        /// <summary>Dependency version</summary>
        public string Version { get; set; }

        /// <summary>Dependency description</summary>
        public string? Description { get; set; }
    }

    [DebuggerDisplay("{Id,nq}")]
    public sealed class Plugin
    {
        /// <summary>
        /// Source
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// Plugin id
        /// </summary>
        public string Id { get; set; }
        
        /// <summary>
        /// Plugin Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Plugin description
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Version
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Publisher
        /// </summary>
        public string Publisher { get; set; }

        /// <summary>
        /// Published date
        /// </summary>
        public DateTime Date { get; set; }

        public string? Icon { get; set; }

        public string[]? Tags { get; set; }

        /// <summary>
        /// Plugin or plugin pack
        /// </summary>
        public string? Type { get; set; }

        /// <summary>
        /// List of plugins in the pack
        /// </summary>
        public string[]? Plugins { get; set; }

        public PluginFeature[]? Features { get; set; }
        
        public PluginDependency[]? ServiceDependencies { get; set; }
        public PluginDependency[]? PluginDependencies { get; set; }
        public PluginDependency[]? DockerDependencies { get; set; }
    }
}
