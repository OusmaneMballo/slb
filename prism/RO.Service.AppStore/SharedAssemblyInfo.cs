#region Code Labeling
//-----------------------------------------------------------------------------
//  Copyright (c) 2017 Schlumberger
//  Schlumberger Private
//-----------------------------------------------------------------------------
#endregion

using System.Reflection;

// For information about assembly information content please refer to 
// https://wiki.slb.com/display/Prism/Versioning


#if DEBUG
[assembly: AssemblyConfiguration("Debug")]
#else
[assembly: AssemblyConfiguration("Release")]
#endif

//
// Prism versioning schemes do follow semantic versioning described in the 
// "The Semantic Versioning specification". 
// Version numbers are defined by 4 digits Major.Minor.Patch.Build.
[assembly: AssemblyVersion("1.0")]
[assembly: AssemblyFileVersion("1.0.37.0")]
[assembly: AssemblyInformationalVersion("1.0.37.0")]