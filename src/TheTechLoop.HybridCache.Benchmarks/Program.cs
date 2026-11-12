using BenchmarkDotNet.Running;
using TheTechLoop.HybridCache.Benchmarks;

BenchmarkRunner.Run<CacheBenchmarks>(args: args);
