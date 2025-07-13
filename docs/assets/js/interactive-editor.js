/**
 * Interactive Code Editor for Teach Programming Language
 * Phase 2: Interactive Features Implementation
 * 
 * This module provides interactive code editing and execution capabilities
 * for the Teach documentation website.
 */

class InteractiveEditor {
    constructor(container, options = {}) {
        this.container = container;
        this.options = {
            theme: 'light',
            showLineNumbers: true,
            autoHeight: true,
            showOutput: true,
            showRunButton: true,
            readOnly: false,
            placeholder: 'Enter your Teach code here...',
            ...options
        };
        
        this.editor = null;
        this.output = null;
        this.interpreter = null;
        this.isExecuting = false;
        
        this.init();
    }

    init() {
        this.createEditor();
        this.setupEventListeners();
        
        // Auto-resize on window resize
        window.addEventListener('resize', () => {
            this.resize();
        });
    }

    createEditor() {
        // Create the editor container
        const editorContainer = document.createElement('div');
        editorContainer.className = 'teach-editor-container';
        
        // Create toolbar
        const toolbar = document.createElement('div');
        toolbar.className = 'teach-editor-toolbar';
        
        if (this.options.showRunButton) {
            const runButton = document.createElement('button');
            runButton.className = 'teach-run-button';
            runButton.innerHTML = '<i class="fas fa-play"></i> Run Code';
            runButton.addEventListener('click', () => this.runCode());
            toolbar.appendChild(runButton);
        }
        
        // Create editor area
        const editorArea = document.createElement('div');
        editorArea.className = 'teach-editor-area';
        
        // Create textarea for code input
        const textarea = document.createElement('textarea');
        textarea.className = 'teach-code-input';
        textarea.placeholder = this.options.placeholder;
        textarea.readOnly = this.options.readOnly;
        
        // Create line numbers if enabled
        if (this.options.showLineNumbers) {
            const lineNumbers = document.createElement('div');
            lineNumbers.className = 'teach-line-numbers';
            editorArea.appendChild(lineNumbers);
            this.lineNumbers = lineNumbers;
        }
        
        editorArea.appendChild(textarea);
        this.textarea = textarea;
        
        // Create output area if enabled
        if (this.options.showOutput) {
            const outputContainer = document.createElement('div');
            outputContainer.className = 'teach-output-container';
            
            const outputHeader = document.createElement('div');
            outputHeader.className = 'teach-output-header';
            outputHeader.textContent = 'Output';
            
            const outputArea = document.createElement('div');
            outputArea.className = 'teach-output-area';
            outputArea.innerHTML = '<div class="teach-output-placeholder">Run your code to see output here...</div>';
            
            outputContainer.appendChild(outputHeader);
            outputContainer.appendChild(outputArea);
            this.output = outputArea;
            
            editorContainer.appendChild(toolbar);
            editorContainer.appendChild(editorArea);
            editorContainer.appendChild(outputContainer);
        } else {
            editorContainer.appendChild(toolbar);
            editorContainer.appendChild(editorArea);
        }
        
        this.container.appendChild(editorContainer);
        
        // Initialize line numbers
        if (this.options.showLineNumbers) {
            this.updateLineNumbers();
        }
    }

    setupEventListeners() {
        // Handle input changes
        this.textarea.addEventListener('input', () => {
            this.updateLineNumbers();
            this.autoResize();
        });
        
        // Handle scroll synchronization
        this.textarea.addEventListener('scroll', () => {
            if (this.lineNumbers) {
                this.lineNumbers.scrollTop = this.textarea.scrollTop;
            }
        });
        
        // Handle keyboard shortcuts
        this.textarea.addEventListener('keydown', (e) => {
            this.handleKeyDown(e);
        });
        
        // Handle tab insertion
        this.textarea.addEventListener('keydown', (e) => {
            if (e.key === 'Tab') {
                e.preventDefault();
                this.insertAtCursor('    '); // 4 spaces
            }
        });
        
        // Handle Ctrl+Enter to run code
        this.textarea.addEventListener('keydown', (e) => {
            if (e.ctrlKey && e.key === 'Enter') {
                e.preventDefault();
                this.runCode();
            }
        });
    }

    updateLineNumbers() {
        if (!this.lineNumbers) return;
        
        const lines = this.textarea.value.split('\n').length;
        let html = '';
        
        for (let i = 1; i <= lines; i++) {
            html += `<div class="line-number">${i}</div>`;
        }
        
        this.lineNumbers.innerHTML = html;
    }

    autoResize() {
        if (!this.options.autoHeight) return;
        
        this.textarea.style.height = 'auto';
        this.textarea.style.height = Math.max(this.textarea.scrollHeight, 100) + 'px';
    }

    insertAtCursor(text) {
        const start = this.textarea.selectionStart;
        const end = this.textarea.selectionEnd;
        const value = this.textarea.value;
        
        this.textarea.value = value.substring(0, start) + text + value.substring(end);
        this.textarea.selectionStart = this.textarea.selectionEnd = start + text.length;
        
        this.updateLineNumbers();
        this.textarea.focus();
    }

    handleKeyDown(e) {
        // Auto-indentation
        if (e.key === 'Enter') {
            const cursorPos = this.textarea.selectionStart;
            const textBeforeCursor = this.textarea.value.substring(0, cursorPos);
            const currentLine = textBeforeCursor.split('\n').pop();
            const indentMatch = currentLine.match(/^(\s*)/);
            const currentIndent = indentMatch ? indentMatch[1] : '';
            
            // Add extra indentation after opening braces
            const needsExtraIndent = /[{]\s*$/.test(currentLine);
            const extraIndent = needsExtraIndent ? '    ' : '';
            
            setTimeout(() => {
                this.insertAtCursor('\n' + currentIndent + extraIndent);
            }, 0);
        }
    }

    async runCode() {
        if (this.isExecuting) return;
        
        const code = this.textarea.value.trim();
        if (!code) {
            this.showOutput('No code to execute.', 'warning');
            return;
        }
        
        this.isExecuting = true;
        this.showOutput('Running...', 'info');
        
        // Update run button
        const runButton = this.container.querySelector('.teach-run-button');
        if (runButton) {
            runButton.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Running...';
            runButton.disabled = true;
        }
        
        try {
            const result = await executeTeachCode(code);
            
            if (result.success) {
                this.showOutput(result.output || 'Code executed successfully.', 'success');
                this.interpreter = result.interpreter;
            } else {
                this.showOutput(`Error: ${result.error}`, 'error');
            }
        } catch (error) {
            this.showOutput(`Unexpected error: ${error.message}`, 'error');
        } finally {
            this.isExecuting = false;
            
            // Reset run button
            if (runButton) {
                runButton.innerHTML = '<i class="fas fa-play"></i> Run Code';
                runButton.disabled = false;
            }
        }
    }

    showOutput(content, type = 'info') {
        if (!this.output) return;
        
        const outputDiv = document.createElement('div');
        outputDiv.className = `teach-output-line teach-output-${type}`;
        
        // Format output with proper escaping
        const formatted = this.formatOutput(content);
        outputDiv.innerHTML = formatted;
        
        // Clear previous output
        this.output.innerHTML = '';
        this.output.appendChild(outputDiv);
        
        // Add timestamp
        const timestamp = document.createElement('div');
        timestamp.className = 'teach-output-timestamp';
        timestamp.textContent = new Date().toLocaleTimeString();
        this.output.appendChild(timestamp);
        
        // Scroll to bottom
        this.output.scrollTop = this.output.scrollHeight;
    }

    formatOutput(content) {
        if (!content) return '<span class="output-empty">No output</span>';
        
        // Escape HTML
        const escaped = content.replace(/&/g, '&amp;')
                              .replace(/</g, '&lt;')
                              .replace(/>/g, '&gt;')
                              .replace(/"/g, '&quot;')
                              .replace(/'/g, '&#39;');
        
        // Convert line breaks to HTML
        return escaped.replace(/\n/g, '<br>');
    }

    setValue(code) {
        this.textarea.value = code;
        this.updateLineNumbers();
        this.autoResize();
    }

    getValue() {
        return this.textarea.value;
    }

    clear() {
        this.textarea.value = '';
        this.updateLineNumbers();
        this.autoResize();
        if (this.output) {
            this.output.innerHTML = '<div class="teach-output-placeholder">Run your code to see output here...</div>';
        }
    }

    resize() {
        this.autoResize();
    }

    focus() {
        this.textarea.focus();
    }

    setTheme(theme) {
        this.options.theme = theme;
        this.container.setAttribute('data-theme', theme);
    }
}

// Interactive Example Component
class InteractiveExample {
    constructor(container, code, description = '', expectedOutput = '') {
        this.container = container;
        this.code = code;
        this.description = description;
        this.expectedOutput = expectedOutput;
        
        this.init();
    }

    init() {
        // Create example container
        const exampleContainer = document.createElement('div');
        exampleContainer.className = 'teach-interactive-example';
        
        // Add description if provided
        if (this.description) {
            const descriptionDiv = document.createElement('div');
            descriptionDiv.className = 'teach-example-description';
            descriptionDiv.innerHTML = this.description;
            exampleContainer.appendChild(descriptionDiv);
        }
        
        // Create editor
        const editorContainer = document.createElement('div');
        editorContainer.className = 'teach-example-editor';
        
        this.editor = new InteractiveEditor(editorContainer, {
            showLineNumbers: true,
            autoHeight: true,
            showOutput: true,
            showRunButton: true
        });
        
        // Set initial code
        this.editor.setValue(this.code);
        
        exampleContainer.appendChild(editorContainer);
        
        // Add expected output if provided
        if (this.expectedOutput) {
            const expectedDiv = document.createElement('div');
            expectedDiv.className = 'teach-expected-output';
            expectedDiv.innerHTML = `<strong>Expected Output:</strong><br><code>${this.expectedOutput}</code>`;
            exampleContainer.appendChild(expectedDiv);
        }
        
        this.container.appendChild(exampleContainer);
    }
}

// REPL (Read-Eval-Print Loop) Component
class TeachREPL {
    constructor(container) {
        this.container = container;
        this.interpreter = new Interpreter();
        this.history = [];
        this.historyIndex = -1;
        
        this.init();
    }

    init() {
        // Create REPL container
        const replContainer = document.createElement('div');
        replContainer.className = 'teach-repl-container';
        
        // Create header
        const header = document.createElement('div');
        header.className = 'teach-repl-header';
        header.innerHTML = `
            <div class="teach-repl-title">
                <i class="fas fa-terminal"></i> Teach Interactive Shell
            </div>
            <div class="teach-repl-controls">
                <button class="teach-repl-clear" title="Clear">
                    <i class="fas fa-eraser"></i>
                </button>
                <button class="teach-repl-help" title="Help">
                    <i class="fas fa-question"></i>
                </button>
            </div>
        `;
        
        // Create output area
        const outputArea = document.createElement('div');
        outputArea.className = 'teach-repl-output';
        
        // Create input area
        const inputArea = document.createElement('div');
        inputArea.className = 'teach-repl-input-area';
        
        const prompt = document.createElement('span');
        prompt.className = 'teach-repl-prompt';
        prompt.textContent = '> ';
        
        const input = document.createElement('input');
        input.className = 'teach-repl-input';
        input.type = 'text';
        input.placeholder = 'Enter Teach code here...';
        
        inputArea.appendChild(prompt);
        inputArea.appendChild(input);
        
        replContainer.appendChild(header);
        replContainer.appendChild(outputArea);
        replContainer.appendChild(inputArea);
        
        this.container.appendChild(replContainer);
        
        this.outputArea = outputArea;
        this.input = input;
        
        this.setupEventListeners();
        this.showWelcome();
    }

    setupEventListeners() {
        // Handle input submission
        this.input.addEventListener('keydown', (e) => {
            if (e.key === 'Enter') {
                this.handleInput();
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                this.navigateHistory(-1);
            } else if (e.key === 'ArrowDown') {
                e.preventDefault();
                this.navigateHistory(1);
            }
        });
        
        // Handle clear button
        const clearButton = this.container.querySelector('.teach-repl-clear');
        if (clearButton) {
            clearButton.addEventListener('click', () => this.clear());
        }
        
        // Handle help button
        const helpButton = this.container.querySelector('.teach-repl-help');
        if (helpButton) {
            helpButton.addEventListener('click', () => this.showHelp());
        }
    }

    showWelcome() {
        this.addOutput('Welcome to the Teach Interactive Shell!', 'info');
        this.addOutput('Type Teach code and press Enter to execute.', 'info');
        this.addOutput('Use arrow keys to navigate history, or click Help for more info.', 'info');
        this.addOutput('', 'info');
    }

    async handleInput() {
        const code = this.input.value.trim();
        if (!code) return;
        
        // Add to history
        this.history.push(code);
        this.historyIndex = this.history.length;
        
        // Show input in output
        this.addOutput(`> ${code}`, 'input');
        
        // Clear input
        this.input.value = '';
        
        // Execute code
        try {
            const result = await executeTeachCode(code);
            
            if (result.success) {
                if (result.output) {
                    this.addOutput(result.output, 'output');
                }
            } else {
                this.addOutput(`Error: ${result.error}`, 'error');
            }
        } catch (error) {
            this.addOutput(`Unexpected error: ${error.message}`, 'error');
        }
        
        // Scroll to bottom
        this.outputArea.scrollTop = this.outputArea.scrollHeight;
    }

    navigateHistory(direction) {
        const newIndex = this.historyIndex + direction;
        
        if (newIndex >= 0 && newIndex < this.history.length) {
            this.historyIndex = newIndex;
            this.input.value = this.history[this.historyIndex];
        } else if (newIndex === this.history.length) {
            this.historyIndex = newIndex;
            this.input.value = '';
        }
    }

    addOutput(content, type = 'output') {
        const outputLine = document.createElement('div');
        outputLine.className = `teach-repl-line teach-repl-${type}`;
        
        if (type === 'input') {
            outputLine.innerHTML = `<span class="teach-repl-prompt-echo">${content}</span>`;
        } else {
            outputLine.textContent = content;
        }
        
        this.outputArea.appendChild(outputLine);
    }

    clear() {
        this.outputArea.innerHTML = '';
        this.showWelcome();
    }

    showHelp() {
        this.addOutput('Teach Interactive Shell Help:', 'info');
        this.addOutput('', 'info');
        this.addOutput('Commands:', 'info');
        this.addOutput('  Enter - Execute current line', 'info');
        this.addOutput('  Up/Down arrows - Navigate command history', 'info');
        this.addOutput('  Ctrl+C - Clear current input', 'info');
        this.addOutput('', 'info');
        this.addOutput('Examples:', 'info');
        this.addOutput('  print("Hello, World!")', 'info');
        this.addOutput('  let x = 42', 'info');
        this.addOutput('  function greet(name) { return "Hello, " + name }', 'info');
        this.addOutput('', 'info');
    }
}

// Utility function to initialize interactive elements
function initializeInteractiveElements() {
    // Initialize all code editors
    document.querySelectorAll('.teach-interactive-editor').forEach(element => {
        const code = element.textContent.trim();
        element.innerHTML = '';
        new InteractiveEditor(element, {
            showLineNumbers: true,
            autoHeight: true,
            showOutput: true,
            showRunButton: true
        }).setValue(code);
    });
    
    // Initialize all interactive examples
    document.querySelectorAll('.teach-interactive-example').forEach(element => {
        const code = element.dataset.code || element.textContent.trim();
        const description = element.dataset.description || '';
        const expectedOutput = element.dataset.expectedOutput || '';
        
        element.innerHTML = '';
        new InteractiveExample(element, code, description, expectedOutput);
    });
    
    // Initialize REPL if present
    const replContainer = document.querySelector('.teach-repl');
    if (replContainer) {
        new TeachREPL(replContainer);
    }
}

// Auto-initialize when DOM is ready
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initializeInteractiveElements);
} else {
    initializeInteractiveElements();
}

// Export for use in other modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { InteractiveEditor, InteractiveExample, TeachREPL };
}