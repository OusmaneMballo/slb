using System;
using System.IO;

using Slb.Planck.MkDocsBuilder;

string root;

if (args.Length > 0)
{
    root = args[0];
}
else
{
    Console.WriteLine("##[debug]LOCAL MODE EXECUTION !!!");
    root = FileUtility.GetLocalRoot();
}

var logger = new Logger();

if (!string.IsNullOrEmpty(root) && Directory.Exists(root))
{
    var builder = new AreaBuilder(root, logger);
    builder.Prepare();
}
else
{
    logger.AddError($"root folder '{root}' not found!");
}

// if errors are reported
if (logger.Errors.Count > 0)
{
    foreach (var error in logger.Errors)
    {
        Console.WriteLine(error);
    }
    Console.WriteLine("##vso[task.complete result=Failed;]");   // fail azure pipeline!
}
