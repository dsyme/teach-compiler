"""
Benchmarking framework for the Teach programming language.

This module provides the core benchmarking infrastructure for measuring
performance of the Teach language interpreter.
"""

import time
import sys
import os
import statistics
import json
import csv
from typing import Dict, List, Any, Optional, Callable, Tuple
from dataclasses import dataclass, asdict
from pathlib import Path
import psutil

# Add the teach module to the path
sys.path.insert(0, os.path.join(os.path.dirname(__file__), '..'))

from teach.lexer import Lexer
from teach.parser import Parser
from teach.interpreter import Interpreter


@dataclass
class BenchmarkResult:
    """Container for benchmark results."""
    name: str
    source_code: str
    execution_time: float
    memory_usage: float
    tokens_count: int
    ast_nodes_count: int
    iterations: int
    min_time: float
    max_time: float
    mean_time: float
    median_time: float
    std_dev: float
    timestamp: float


class BenchmarkRunner:
    """Core benchmarking framework for Teach language."""
    
    def __init__(self, iterations: int = 10, warmup_iterations: int = 3):
        """Initialize the benchmark runner.
        
        Args:
            iterations: Number of iterations to run each benchmark
            warmup_iterations: Number of warmup iterations before measuring
        """
        self.iterations = iterations
        self.warmup_iterations = warmup_iterations
        self.results: List[BenchmarkResult] = []
    
    def run_benchmark(self, name: str, source_code: str) -> BenchmarkResult:
        """Run a single benchmark test.
        
        Args:
            name: Name of the benchmark
            source_code: Teach source code to benchmark
            
        Returns:
            BenchmarkResult containing performance metrics
        """
        print(f"Running benchmark: {name}")
        
        # Warmup runs
        for _ in range(self.warmup_iterations):
            self._execute_code(source_code)
        
        # Measure execution times
        times = []
        memory_usages = []
        
        for i in range(self.iterations):
            start_time = time.perf_counter()
            start_memory = psutil.Process().memory_info().rss / 1024 / 1024  # MB
            
            tokens_count, ast_nodes_count = self._execute_code(source_code)
            
            end_time = time.perf_counter()
            end_memory = psutil.Process().memory_info().rss / 1024 / 1024  # MB
            
            execution_time = end_time - start_time
            memory_usage = end_memory - start_memory
            
            times.append(execution_time)
            memory_usages.append(memory_usage)
        
        # Calculate statistics
        min_time = min(times)
        max_time = max(times)
        mean_time = statistics.mean(times)
        median_time = statistics.median(times)
        std_dev = statistics.stdev(times) if len(times) > 1 else 0.0
        avg_memory = statistics.mean(memory_usages)
        
        result = BenchmarkResult(
            name=name,
            source_code=source_code,
            execution_time=mean_time,
            memory_usage=avg_memory,
            tokens_count=tokens_count,
            ast_nodes_count=ast_nodes_count,
            iterations=self.iterations,
            min_time=min_time,
            max_time=max_time,
            mean_time=mean_time,
            median_time=median_time,
            std_dev=std_dev,
            timestamp=time.time()
        )
        
        self.results.append(result)
        print(f"  Completed in {mean_time:.4f}s (±{std_dev:.4f}s)")
        return result
    
    def _execute_code(self, source_code: str) -> Tuple[int, int]:
        """Execute Teach source code and return metrics.
        
        Args:
            source_code: Source code to execute
            
        Returns:
            Tuple of (tokens_count, ast_nodes_count)
        """
        # Tokenize
        lexer = Lexer(source_code)
        tokens = lexer.tokenize()
        
        # Parse
        parser = Parser(tokens)
        ast = parser.parse()
        
        # Count AST nodes
        ast_nodes_count = self._count_ast_nodes(ast)
        
        # Interpret
        interpreter = Interpreter()
        interpreter.interpret(ast)
        
        return len(tokens), ast_nodes_count
    
    def _count_ast_nodes(self, node: Any) -> int:
        """Count the number of AST nodes recursively.
        
        Args:
            node: AST node to count
            
        Returns:
            Total number of nodes in the AST
        """
        count = 1
        
        # Handle different node types
        if hasattr(node, 'statements'):
            for stmt in node.statements:
                count += self._count_ast_nodes(stmt)
        elif hasattr(node, 'body') and isinstance(node.body, list):
            for stmt in node.body:
                count += self._count_ast_nodes(stmt)
        elif hasattr(node, 'then_branch') and isinstance(node.then_branch, list):
            for stmt in node.then_branch:
                count += self._count_ast_nodes(stmt)
            if hasattr(node, 'else_branch') and node.else_branch:
                for stmt in node.else_branch:
                    count += self._count_ast_nodes(stmt)
        
        # Count expressions
        if hasattr(node, 'condition'):
            count += self._count_ast_nodes(node.condition)
        if hasattr(node, 'expression'):
            count += self._count_ast_nodes(node.expression)
        if hasattr(node, 'value'):
            count += self._count_ast_nodes(node.value)
        if hasattr(node, 'left'):
            count += self._count_ast_nodes(node.left)
        if hasattr(node, 'right'):
            count += self._count_ast_nodes(node.right)
        if hasattr(node, 'operand'):
            count += self._count_ast_nodes(node.operand)
        if hasattr(node, 'arguments'):
            for arg in node.arguments:
                count += self._count_ast_nodes(arg)
        if hasattr(node, 'initializer') and node.initializer:
            count += self._count_ast_nodes(node.initializer)
        
        return count
    
    def run_benchmark_suite(self, benchmarks: List[Tuple[str, str]]) -> List[BenchmarkResult]:
        """Run a suite of benchmarks.
        
        Args:
            benchmarks: List of (name, source_code) tuples
            
        Returns:
            List of benchmark results
        """
        print(f"Running {len(benchmarks)} benchmarks...")
        print(f"Iterations per benchmark: {self.iterations}")
        print(f"Warmup iterations: {self.warmup_iterations}")
        print("-" * 50)
        
        results = []
        for name, source_code in benchmarks:
            result = self.run_benchmark(name, source_code)
            results.append(result)
        
        print("-" * 50)
        print(f"Completed {len(benchmarks)} benchmarks")
        return results
    
    def export_results(self, output_dir: str = "benchmark_results") -> None:
        """Export benchmark results to files.
        
        Args:
            output_dir: Directory to save results
        """
        output_path = Path(output_dir)
        output_path.mkdir(exist_ok=True)
        
        # Export to JSON
        json_data = [asdict(result) for result in self.results]
        json_file = output_path / "benchmark_results.json"
        with open(json_file, 'w') as f:
            json.dump(json_data, f, indent=2)
        
        # Export to CSV
        csv_file = output_path / "benchmark_results.csv"
        with open(csv_file, 'w', newline='') as f:
            if self.results:
                fieldnames = list(asdict(self.results[0]).keys())
                writer = csv.DictWriter(f, fieldnames=fieldnames)
                writer.writeheader()
                for result in self.results:
                    writer.writerow(asdict(result))
        
        # Export summary
        summary_file = output_path / "benchmark_summary.txt"
        with open(summary_file, 'w') as f:
            f.write("Teach Language Benchmark Summary\n")
            f.write("=" * 40 + "\n\n")
            
            for result in self.results:
                f.write(f"Benchmark: {result.name}\n")
                f.write(f"  Mean execution time: {result.mean_time:.4f}s\n")
                f.write(f"  Standard deviation: {result.std_dev:.4f}s\n")
                f.write(f"  Memory usage: {result.memory_usage:.2f}MB\n")
                f.write(f"  Tokens: {result.tokens_count}\n")
                f.write(f"  AST nodes: {result.ast_nodes_count}\n")
                f.write(f"  Iterations: {result.iterations}\n")
                f.write("\n")
        
        print(f"Results exported to {output_path}")
    
    def print_summary(self) -> None:
        """Print a summary of benchmark results."""
        if not self.results:
            print("No benchmark results available.")
            return
        
        print("\nBenchmark Summary:")
        print("=" * 80)
        print(f"{'Benchmark':<30} {'Time (s)':<12} {'StdDev':<10} {'Memory (MB)':<12} {'Tokens':<8} {'AST Nodes':<10}")
        print("-" * 80)
        
        for result in self.results:
            print(f"{result.name:<30} {result.mean_time:<12.4f} {result.std_dev:<10.4f} "
                  f"{result.memory_usage:<12.2f} {result.tokens_count:<8} {result.ast_nodes_count:<10}")
        
        print("-" * 80)
        
        # Overall statistics
        all_times = [r.mean_time for r in self.results]
        print(f"Overall mean execution time: {statistics.mean(all_times):.4f}s")
        print(f"Overall median execution time: {statistics.median(all_times):.4f}s")
        print(f"Fastest benchmark: {min(all_times):.4f}s")
        print(f"Slowest benchmark: {max(all_times):.4f}s")