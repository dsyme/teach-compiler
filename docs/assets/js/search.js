// Search functionality for Teach Documentation
class TeachSearch {
    constructor() {
        this.searchIndex = [];
        this.searchResults = [];
        this.isInitialized = false;
        this.debounceTimer = null;
        
        this.init();
    }
    
    init() {
        // Wait for DOM to be ready
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', () => this.setup());
        } else {
            this.setup();
        }
    }
    
    setup() {
        this.createSearchInterface();
        this.buildSearchIndex();
        this.bindEvents();
        this.isInitialized = true;
    }
    
    createSearchInterface() {
        // Create search container
        const searchContainer = document.createElement('div');
        searchContainer.className = 'search-container';
        searchContainer.innerHTML = `
            <input type="text" class="search-input" placeholder="Search documentation..." aria-label="Search documentation">
            <div class="search-results" id="searchResults"></div>
        `;
        
        // Insert search container after the navigation
        const navbar = document.querySelector('.navbar');
        if (navbar) {
            navbar.insertAdjacentElement('afterend', searchContainer);
        }
    }
    
    buildSearchIndex() {
        // Extract searchable content from the current page
        const content = document.querySelector('main');
        if (!content) return;
        
        const headings = content.querySelectorAll('h1, h2, h3, h4, h5, h6');
        const paragraphs = content.querySelectorAll('p');
        const codeBlocks = content.querySelectorAll('pre code');
        
        // Index headings
        headings.forEach(heading => {
            this.searchIndex.push({
                type: 'heading',
                title: heading.textContent.trim(),
                content: heading.textContent.trim(),
                level: heading.tagName.toLowerCase(),
                url: window.location.pathname + (heading.id ? '#' + heading.id : ''),
                element: heading
            });
        });
        
        // Index paragraphs
        paragraphs.forEach(paragraph => {
            const text = paragraph.textContent.trim();
            if (text.length > 50) { // Only index substantial paragraphs
                this.searchIndex.push({
                    type: 'paragraph',
                    title: this.extractTitle(paragraph),
                    content: text,
                    url: window.location.pathname,
                    element: paragraph
                });
            }
        });
        
        // Index code blocks
        codeBlocks.forEach(code => {
            const text = code.textContent.trim();
            if (text.length > 10) {
                this.searchIndex.push({
                    type: 'code',
                    title: 'Code Example',
                    content: text,
                    url: window.location.pathname,
                    element: code
                });
            }
        });
    }
    
    extractTitle(element) {
        // Find the nearest heading above this element
        let current = element;
        while (current && current.previousElementSibling) {
            current = current.previousElementSibling;
            if (current.matches('h1, h2, h3, h4, h5, h6')) {
                return current.textContent.trim();
            }
        }
        
        // If no heading found, look for the first heading in the document
        const firstHeading = document.querySelector('main h1, main h2, main h3');
        return firstHeading ? firstHeading.textContent.trim() : 'Documentation';
    }
    
    bindEvents() {
        const searchInput = document.querySelector('.search-input');
        const searchResults = document.getElementById('searchResults');
        
        if (!searchInput || !searchResults) return;
        
        searchInput.addEventListener('input', (e) => {
            clearTimeout(this.debounceTimer);
            this.debounceTimer = setTimeout(() => {
                this.performSearch(e.target.value);
            }, 300);
        });
        
        searchInput.addEventListener('focus', () => {
            if (searchInput.value.trim()) {
                searchResults.style.display = 'block';
            }
        });
        
        // Hide results when clicking outside
        document.addEventListener('click', (e) => {
            if (!searchInput.contains(e.target) && !searchResults.contains(e.target)) {
                searchResults.style.display = 'none';
            }
        });
        
        // Handle keyboard navigation
        searchInput.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                searchResults.style.display = 'none';
                searchInput.blur();
            }
        });
    }
    
    performSearch(query) {
        const searchResults = document.getElementById('searchResults');
        if (!searchResults) return;
        
        if (query.length < 2) {
            searchResults.style.display = 'none';
            return;
        }
        
        const results = this.searchIndex.filter(item => {
            const searchText = (item.title + ' ' + item.content).toLowerCase();
            const searchQuery = query.toLowerCase();
            return searchText.includes(searchQuery);
        });
        
        // Sort results by relevance
        results.sort((a, b) => {
            const aTitle = a.title.toLowerCase();
            const bTitle = b.title.toLowerCase();
            const queryLower = query.toLowerCase();
            
            // Prioritize title matches
            if (aTitle.includes(queryLower) && !bTitle.includes(queryLower)) return -1;
            if (!aTitle.includes(queryLower) && bTitle.includes(queryLower)) return 1;
            
            // Prioritize headings
            if (a.type === 'heading' && b.type !== 'heading') return -1;
            if (a.type !== 'heading' && b.type === 'heading') return 1;
            
            return 0;
        });
        
        this.displayResults(results.slice(0, 10), query); // Show top 10 results
    }
    
    displayResults(results, query) {
        const searchResults = document.getElementById('searchResults');
        if (!searchResults) return;
        
        if (results.length === 0) {
            searchResults.innerHTML = '<div class="search-result">No results found</div>';
            searchResults.style.display = 'block';
            return;
        }
        
        const resultsHTML = results.map(result => {
            const highlightedTitle = this.highlightText(result.title, query);
            const highlightedContent = this.highlightText(
                this.truncateText(result.content, 150), 
                query
            );
            
            return `
                <div class="search-result" data-url="${result.url}">
                    <h6>${highlightedTitle}</h6>
                    <p>${highlightedContent}</p>
                </div>
            `;
        }).join('');
        
        searchResults.innerHTML = resultsHTML;
        searchResults.style.display = 'block';
        
        // Add click handlers to results
        searchResults.querySelectorAll('.search-result').forEach(result => {
            result.addEventListener('click', () => {
                const url = result.dataset.url;
                if (url && url !== window.location.pathname) {
                    window.location.href = url;
                } else {
                    // Scroll to the element on the current page
                    const element = results.find(r => r.url === url)?.element;
                    if (element) {
                        element.scrollIntoView({ behavior: 'smooth' });
                    }
                }
                searchResults.style.display = 'none';
            });
        });
    }
    
    highlightText(text, query) {
        if (!query) return text;
        
        const regex = new RegExp(`(${query})`, 'gi');
        return text.replace(regex, '<mark>$1</mark>');
    }
    
    truncateText(text, maxLength) {
        if (text.length <= maxLength) return text;
        
        const truncated = text.substring(0, maxLength);
        const lastSpace = truncated.lastIndexOf(' ');
        
        return lastSpace > 0 ? truncated.substring(0, lastSpace) + '...' : truncated + '...';
    }
}

// Advanced search features
class AdvancedSearch extends TeachSearch {
    constructor() {
        super();
        this.filters = {
            type: 'all',
            section: 'all'
        };
    }
    
    createSearchInterface() {
        super.createSearchInterface();
        
        // Add advanced search options
        const searchContainer = document.querySelector('.search-container');
        if (searchContainer) {
            const advancedOptions = document.createElement('div');
            advancedOptions.className = 'search-filters';
            advancedOptions.innerHTML = `
                <select class="filter-type" aria-label="Filter by content type">
                    <option value="all">All Content</option>
                    <option value="heading">Headings</option>
                    <option value="paragraph">Text</option>
                    <option value="code">Code</option>
                </select>
                <select class="filter-section" aria-label="Filter by section">
                    <option value="all">All Sections</option>
                    <option value="getting-started">Getting Started</option>
                    <option value="tutorials">Tutorials</option>
                    <option value="examples">Examples</option>
                    <option value="reference">Reference</option>
                </select>
            `;
            
            searchContainer.appendChild(advancedOptions);
            
            // Bind filter events
            this.bindFilterEvents();
        }
    }
    
    bindFilterEvents() {
        const typeFilter = document.querySelector('.filter-type');
        const sectionFilter = document.querySelector('.filter-section');
        
        if (typeFilter) {
            typeFilter.addEventListener('change', (e) => {
                this.filters.type = e.target.value;
                this.performSearch(document.querySelector('.search-input').value);
            });
        }
        
        if (sectionFilter) {
            sectionFilter.addEventListener('change', (e) => {
                this.filters.section = e.target.value;
                this.performSearch(document.querySelector('.search-input').value);
            });
        }
    }
    
    performSearch(query) {
        const searchResults = document.getElementById('searchResults');
        if (!searchResults) return;
        
        if (query.length < 2) {
            searchResults.style.display = 'none';
            return;
        }
        
        let results = this.searchIndex.filter(item => {
            const searchText = (item.title + ' ' + item.content).toLowerCase();
            const searchQuery = query.toLowerCase();
            const matchesQuery = searchText.includes(searchQuery);
            
            // Apply filters
            const matchesType = this.filters.type === 'all' || item.type === this.filters.type;
            const matchesSection = this.filters.section === 'all' || 
                                   item.url.includes(this.filters.section);
            
            return matchesQuery && matchesType && matchesSection;
        });
        
        // Sort results by relevance
        results.sort((a, b) => {
            const aTitle = a.title.toLowerCase();
            const bTitle = b.title.toLowerCase();
            const queryLower = query.toLowerCase();
            
            // Prioritize exact matches
            if (aTitle === queryLower && bTitle !== queryLower) return -1;
            if (aTitle !== queryLower && bTitle === queryLower) return 1;
            
            // Prioritize title matches
            if (aTitle.includes(queryLower) && !bTitle.includes(queryLower)) return -1;
            if (!aTitle.includes(queryLower) && bTitle.includes(queryLower)) return 1;
            
            // Prioritize headings
            if (a.type === 'heading' && b.type !== 'heading') return -1;
            if (a.type !== 'heading' && b.type === 'heading') return 1;
            
            return 0;
        });
        
        this.displayResults(results.slice(0, 10), query);
    }
}

// Tutorial progress tracking
class TutorialProgress {
    constructor() {
        this.progressKey = 'teachTutorialProgress';
        this.progress = this.loadProgress();
        this.init();
    }
    
    init() {
        this.createProgressBar();
        this.bindEvents();
    }
    
    createProgressBar() {
        const main = document.querySelector('main');
        if (!main) return;
        
        // Check if this is a tutorial page
        const isTutorial = window.location.pathname.includes('/tutorial');
        if (!isTutorial) return;
        
        const progressBar = document.createElement('div');
        progressBar.className = 'progress-bar';
        progressBar.innerHTML = `
            <div class="progress-fill" style="width: ${this.calculateProgress()}%"></div>
        `;
        
        main.prepend(progressBar);
    }
    
    calculateProgress() {
        const totalTutorials = 8; // Based on the tutorial structure
        const completedTutorials = Object.keys(this.progress).length;
        return (completedTutorials / totalTutorials) * 100;
    }
    
    markTutorialComplete(tutorialId) {
        this.progress[tutorialId] = {
            completed: true,
            completedAt: new Date().toISOString()
        };
        this.saveProgress();
        this.updateProgressBar();
    }
    
    updateProgressBar() {
        const progressFill = document.querySelector('.progress-fill');
        if (progressFill) {
            progressFill.style.width = this.calculateProgress() + '%';
        }
    }
    
    loadProgress() {
        const saved = localStorage.getItem(this.progressKey);
        return saved ? JSON.parse(saved) : {};
    }
    
    saveProgress() {
        localStorage.setItem(this.progressKey, JSON.stringify(this.progress));
    }
    
    bindEvents() {
        // Add "Mark as Complete" buttons to tutorials
        const tutorialContent = document.querySelector('main');
        if (tutorialContent && window.location.pathname.includes('/tutorial')) {
            const completeButton = document.createElement('button');
            completeButton.className = 'btn btn-success mark-complete-btn';
            completeButton.textContent = '✓ Mark Tutorial Complete';
            completeButton.style.marginTop = '2rem';
            
            completeButton.addEventListener('click', () => {
                const tutorialId = this.extractTutorialId();
                this.markTutorialComplete(tutorialId);
                completeButton.textContent = '✓ Tutorial Completed!';
                completeButton.disabled = true;
            });
            
            tutorialContent.appendChild(completeButton);
        }
    }
    
    extractTutorialId() {
        // Extract tutorial ID from URL
        const path = window.location.pathname;
        const match = path.match(/tutorial[s]?\/([^\/]+)/);
        return match ? match[1] : path;
    }
}

// Initialize all functionality
document.addEventListener('DOMContentLoaded', () => {
    // Initialize search
    new AdvancedSearch();
    
    // Initialize tutorial progress
    new TutorialProgress();
    
    // Add keyboard shortcuts
    document.addEventListener('keydown', (e) => {
        // Ctrl+K or Cmd+K to focus search
        if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
            e.preventDefault();
            const searchInput = document.querySelector('.search-input');
            if (searchInput) {
                searchInput.focus();
            }
        }
    });
    
    // Add smooth scrolling for anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });
    
    // Add copy buttons to code blocks
    document.querySelectorAll('pre code').forEach((block) => {
        const button = document.createElement('button');
        button.className = 'copy-button';
        button.innerHTML = '📋 Copy';
        button.setAttribute('aria-label', 'Copy code to clipboard');
        
        button.addEventListener('click', async () => {
            try {
                await navigator.clipboard.writeText(block.textContent);
                button.innerHTML = '✅ Copied!';
                button.classList.add('copied');
                setTimeout(() => {
                    button.innerHTML = '📋 Copy';
                    button.classList.remove('copied');
                }, 2000);
            } catch (err) {
                console.error('Failed to copy code:', err);
                button.innerHTML = '❌ Failed';
                setTimeout(() => {
                    button.innerHTML = '📋 Copy';
                }, 2000);
            }
        });
        
        // Create code block container
        const container = document.createElement('div');
        container.className = 'code-block-container';
        
        const header = document.createElement('div');
        header.className = 'code-block-header';
        header.innerHTML = `
            <span class="language-label">Teach</span>
        `;
        header.appendChild(button);
        
        // Wrap the pre element
        block.parentElement.parentNode.insertBefore(container, block.parentElement);
        container.appendChild(header);
        container.appendChild(block.parentElement);
    });
    
    // Add active class to current navigation item
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.nav-link');
    navLinks.forEach(link => {
        const href = link.getAttribute('href');
        if (href && currentPath.includes(href.replace(/^\//, ''))) {
            link.parentElement.classList.add('active');
        }
    });
});

// Export for potential use by other scripts
window.TeachSearch = TeachSearch;
window.AdvancedSearch = AdvancedSearch;
window.TutorialProgress = TutorialProgress;