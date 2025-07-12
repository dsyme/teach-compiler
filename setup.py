#!/usr/bin/env python3
"""
Setup script for the Teach programming language interpreter
"""

from setuptools import setup, find_packages

setup(
    name="teach-lang",
    version="0.1.0",
    description="A simple educational programming language interpreter",
    long_description=open("README.md").read(),
    long_description_content_type="text/markdown",
    author="Teach Language Team",
    author_email="teach@example.com",
    url="https://github.com/githubnext/continuous-ai-swarm",
    py_modules=["teach"],
    classifiers=[
        "Development Status :: 3 - Alpha",
        "Intended Audience :: Education",
        "License :: OSI Approved :: MIT License",
        "Programming Language :: Python :: 3",
        "Programming Language :: Python :: 3.6",
        "Programming Language :: Python :: 3.7",
        "Programming Language :: Python :: 3.8",
        "Programming Language :: Python :: 3.9",
        "Programming Language :: Python :: 3.10",
        "Programming Language :: Python :: 3.11",
        "Topic :: Education",
        "Topic :: Software Development :: Interpreters",
    ],
    python_requires=">=3.6",
    entry_points={
        "console_scripts": [
            "teach=teach:main",
        ],
    },
    keywords="education programming language interpreter teach learning",
    project_urls={
        "Documentation": "https://github.com/githubnext/continuous-ai-swarm",
        "Source": "https://github.com/githubnext/continuous-ai-swarm",
        "Tracker": "https://github.com/githubnext/continuous-ai-swarm/issues",
    },
)