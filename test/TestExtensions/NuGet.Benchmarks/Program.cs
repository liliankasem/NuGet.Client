// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using NuGet.Packaging;
using NuGet.ProjectModel;

namespace NuGet.Benchmarks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? repoRoot = GetRepositoryRoot(AppContext.BaseDirectory);
            if (repoRoot is not null)
            {
                string artifactsPath = Path.Combine(repoRoot, "artifacts");
                IReadOnlyList<string> dgSpecJsonPaths = Directory.Exists(artifactsPath)
                    ? Directory
                        .GetFiles(artifactsPath, "*.json", SearchOption.AllDirectories)
                        .Where(path => Path.GetFileName(path).Contains("dgspec", StringComparison.OrdinalIgnoreCase) && !Path.GetFileName(path).Contains("wpf", StringComparison.OrdinalIgnoreCase))
                        .ToArray()
                    : Array.Empty<string>();

                DGSpecHashingBenchmarks.DgSpecJsonPaths = dgSpecJsonPaths.Select(e => DependencyGraphSpec.Load(e)).ToArray();
            }

            BenchmarkRunner.Run<DGSpecHashingBenchmarks>();
        }

        private static string? GetRepositoryRoot(string startPath)
        {
            DirectoryInfo? directory = new DirectoryInfo(startPath);
            while (directory is not null)
            {
                string artifactsPath = Path.Combine(directory.FullName, "artifacts");
                if (Directory.Exists(artifactsPath))
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            return null;
        }
    }
}

public class Item
{
    public Item(string value) => Value = value;
    public string Value { get; }
}


[MemoryDiagnoser]
public class DGSpecHashingBenchmarks
{
    public static IReadOnlyList<DependencyGraphSpec> DgSpecJsonPaths { get; set; } = [];

    [Benchmark]
    public void Sha512HashFunction()
    {
        foreach (var spec in DgSpecJsonPaths)
        {
            var hash = spec.GetHash(() => new Sha512HashFunction());
        }
    }

    [Benchmark]
    public void FnvHash64Function()
    {
        foreach (var spec in DgSpecJsonPaths)
        {
            var hash = spec.GetHash(() => new FnvHash64Function());
        }
    }

    [Benchmark]
    public void Sha512HashFunction_NoSorting()
    {
        foreach (var spec in DgSpecJsonPaths)
        {
            var hash = spec.GetHash(() => new Sha512HashFunction(), sorts: false);
        }
    }

    [Benchmark]
    public void FnvHash64Function_NoSorting()
    {
        foreach (var spec in DgSpecJsonPaths)
        {
            var hash = spec.GetHash(() => new FnvHash64Function(), sorts: false);
        }
    }

}
