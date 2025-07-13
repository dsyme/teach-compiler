# Teach Programming Language Documentation

This directory contains the source code for the Teach programming language documentation website, built with Jekyll and hosted on GitHub Pages.

## 🌐 Live Website

The documentation is available at: https://githubnext.github.io/dsyme-swarm2/

## 📁 Structure

```
docs/
├── _config.yml          # Jekyll configuration
├── _layouts/            # HTML templates
│   └── default.html     # Main page template
├── _tutorials/          # Tutorial pages
│   └── getting-started.md
├── assets/              # CSS, JavaScript, images
│   └── css/
│       └── main.css     # Custom styles
├── index.md             # Homepage
├── getting-started.md   # Quick start guide
├── tutorials.md         # Tutorial index
├── installation.md      # Installation guide
├── reference.md         # Language reference
├── examples.md          # Examples gallery
├── Gemfile             # Ruby dependencies
└── README.md           # This file
```

## 🚀 Local Development

### Prerequisites

- Ruby 2.7 or higher
- Bundler gem

### Setup

1. Install dependencies:
   ```bash
   cd docs
   bundle install
   ```

2. Start the development server:
   ```bash
   bundle exec jekyll serve
   ```

3. Open your browser to `http://localhost:4000`

### Making Changes

1. Edit markdown files in the `docs/` directory
2. The site will automatically rebuild and refresh
3. Check your changes in the browser

## 📝 Content Guidelines

### Writing Style

- **Clear and concise**: Use simple language suitable for beginners
- **Educational focus**: Explain concepts step-by-step
- **Examples**: Include code examples for every concept
- **Consistent**: Follow the same structure across pages

### Page Structure

Each page should include:

```markdown
---
layout: default
title: "Page Title"
description: "Brief description for SEO"
---

# Page Title

## Overview
Brief introduction to the topic

## Learning Objectives
What readers will learn

## Main Content
Step-by-step explanations with examples

## Practice Exercises
Hands-on activities

## Next Steps
Links to related content
```

## 🎨 Features

- **Responsive Design**: Works on all devices
- **Syntax Highlighting**: Code blocks with proper highlighting
- **Educational Focus**: Designed for learning
- **SEO Optimized**: Meta tags and structured data
- **Fast Loading**: Optimized for performance

## 📚 Content Sections

- **Homepage**: Project overview and quick start
- **Getting Started**: Installation and first program
- **Tutorials**: Complete tutorial series
- **Examples**: Code examples gallery
- **Reference**: Language specification
- **Installation**: Setup instructions

## 🤝 Contributing

1. Create a new markdown file in the appropriate directory
2. Add front matter with title and description
3. Write content following the style guide
4. Test locally before committing

## 📄 License

This documentation is licensed under the MIT License, same as the main project.

---

Thank you for contributing to the Teach programming language documentation!