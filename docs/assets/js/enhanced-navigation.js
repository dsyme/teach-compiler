// Enhanced Navigation for Teach Documentation
class EnhancedNavigation {
    constructor() {
        this.currentPath = window.location.pathname;
        this.init();
    }
    
    init() {
        this.setupBreadcrumbs();
        this.setupTableOfContents();
        this.setupTutorialProgress();
        this.setupPageNavigation();
        this.enhanceSearchFunctionality();
        this.setupKeyboardShortcuts();
        this.setupMobileNavigation();
    }
    
    setupBreadcrumbs() {
        const breadcrumbNav = document.getElementById('breadcrumbNav');
        if (!breadcrumbNav) return;
        
        const pathSegments = this.currentPath.split('/').filter(segment => segment);
        const breadcrumbs = [{ name: 'Home', url: '/' }];
        
        let currentPath = '';
        pathSegments.forEach(segment => {
            currentPath += '/' + segment;
            const name = this.formatBreadcrumbName(segment);
            breadcrumbs.push({ name, url: currentPath });
        });
        
        // Remove the last item (current page) from clickable links
        breadcrumbs[breadcrumbs.length - 1].current = true;
        
        const breadcrumbHTML = breadcrumbs.map((crumb, index) => {
            if (crumb.current) {
                return `<li class="breadcrumb-item active" aria-current="page">${crumb.name}</li>`;
            } else {
                return `<li class="breadcrumb-item"><a href="${crumb.url}">${crumb.name}</a></li>`;
            }
        }).join('');
        
        breadcrumbNav.innerHTML = breadcrumbHTML;
    }
    
    formatBreadcrumbName(segment) {
        return segment
            .replace(/-/g, ' ')
            .replace(/\b\w/g, char => char.toUpperCase())
            .replace(/\/$/, '');
    }
    
    setupTableOfContents() {
        const headings = document.querySelectorAll('main h1, main h2, main h3, main h4, main h5, main h6');
        if (headings.length < 3) return; // Only show TOC for pages with 3+ headings
        
        const tocContainer = document.getElementById('tableOfContents');
        const tocList = document.getElementById('tocList');
        
        if (!tocContainer || !tocList) return;
        
        const tocItems = Array.from(headings).map((heading, index) => {
            const level = parseInt(heading.tagName.charAt(1));
            const id = heading.id || `heading-${index}`;
            
            if (!heading.id) {
                heading.id = id;
            }
            
            const indent = level > 2 ? 'ms-3' : '';
            return `
                <li class="${indent}">
                    <a href="#${id}" class="text-decoration-none">
                        ${heading.textContent}
                    </a>
                </li>
            `;
        });
        
        tocList.innerHTML = tocItems.join('');
        tocContainer.style.display = 'block';
        
        // Add smooth scrolling to TOC links
        tocList.querySelectorAll('a').forEach(link => {
            link.addEventListener('click', (e) => {
                e.preventDefault();
                const targetId = link.getAttribute('href').substring(1);
                const targetElement = document.getElementById(targetId);
                if (targetElement) {
                    targetElement.scrollIntoView({ behavior: 'smooth' });
                }
            });
        });
    }
    
    setupTutorialProgress() {
        if (!this.currentPath.includes('/tutorial')) return;
        
        const progressContainer = document.getElementById('tutorialProgress');
        const progressText = document.getElementById('progressText');
        const progressBar = document.getElementById('progressBar');
        
        if (!progressContainer || !progressText || !progressBar) return;
        
        const tutorialOrder = [
            'getting-started',
            'variables-and-data',
            'functions',
            'conditionals',
            'user-input',
            'loops',
            'problem-solving',
            'best-practices'
        ];
        
        const currentTutorial = this.extractTutorialId();
        const currentIndex = tutorialOrder.indexOf(currentTutorial);
        
        if (currentIndex !== -1) {
            const progress = ((currentIndex + 1) / tutorialOrder.length) * 100;
            progressText.textContent = `Tutorial ${currentIndex + 1} of ${tutorialOrder.length}`;
            progressBar.style.width = `${progress}%`;
            progressContainer.style.display = 'block';
        }
    }
    
    extractTutorialId() {
        const match = this.currentPath.match(/tutorial[s]?\/([^\/]+)/);
        return match ? match[1] : null;
    }
    
    setupPageNavigation() {
        const tutorialOrder = [
            { path: '/tutorials/getting-started/', title: 'Getting Started' },
            { path: '/tutorials/variables-and-data/', title: 'Variables and Data' },
            { path: '/tutorials/functions/', title: 'Functions' },
            { path: '/tutorials/conditionals/', title: 'Making Decisions' },
            { path: '/tutorials/user-input/', title: 'User Input' },
            { path: '/tutorials/loops/', title: 'Loops' },
            { path: '/tutorials/problem-solving/', title: 'Problem Solving' },
            { path: '/tutorials/best-practices/', title: 'Best Practices' }
        ];
        
        const currentIndex = tutorialOrder.findIndex(tutorial => 
            this.currentPath.includes(tutorial.path)
        );
        
        if (currentIndex !== -1) {
            const prevPage = document.getElementById('prevPage');
            const nextPage = document.getElementById('nextPage');
            const prevPageLink = document.getElementById('prevPageLink');
            const nextPageLink = document.getElementById('nextPageLink');
            
            if (currentIndex > 0 && prevPage && prevPageLink) {
                const prevTutorial = tutorialOrder[currentIndex - 1];
                prevPageLink.href = prevTutorial.path;
                prevPageLink.innerHTML = `<i class="fas fa-chevron-left"></i> ${prevTutorial.title}`;
                prevPage.classList.remove('d-none');
            }
            
            if (currentIndex < tutorialOrder.length - 1 && nextPage && nextPageLink) {
                const nextTutorial = tutorialOrder[currentIndex + 1];
                nextPageLink.href = nextTutorial.path;
                nextPageLink.innerHTML = `${nextTutorial.title} <i class="fas fa-chevron-right"></i>`;
                nextPage.classList.remove('d-none');
            }
        }
    }
    
    enhanceSearchFunctionality() {
        // Enhanced search for both desktop and mobile
        const searchInputs = document.querySelectorAll('.search-input-nav, .search-input-mobile');
        
        searchInputs.forEach(input => {
            input.addEventListener('input', this.debounce((e) => {
                this.performEnhancedSearch(e.target.value, e.target);
            }, 300));
            
            input.addEventListener('keydown', (e) => {
                if (e.key === 'Escape') {
                    this.hideSearchResults(input);
                }
            });
        });
        
        // Global search functionality
        this.buildGlobalSearchIndex();
    }
    
    buildGlobalSearchIndex() {
        // This would typically be built from all pages, but for now we'll use the current page
        this.globalSearchIndex = [];
        
        // Add navigation items
        const navLinks = document.querySelectorAll('.navbar-nav .nav-link');
        navLinks.forEach(link => {
            const href = link.getAttribute('href');
            if (href && !href.startsWith('#') && !href.startsWith('http')) {
                this.globalSearchIndex.push({
                    title: link.textContent.trim(),
                    url: href,
                    type: 'navigation'
                });
            }
        });
        
        // Add current page content
        const headings = document.querySelectorAll('main h1, main h2, main h3, main h4, main h5, main h6');
        headings.forEach(heading => {
            this.globalSearchIndex.push({
                title: heading.textContent.trim(),
                url: window.location.pathname + (heading.id ? '#' + heading.id : ''),
                type: 'heading'
            });
        });
    }
    
    performEnhancedSearch(query, inputElement) {
        if (query.length < 2) {
            this.hideSearchResults(inputElement);
            return;
        }
        
        const results = this.globalSearchIndex.filter(item => {
            const searchText = item.title.toLowerCase();
            return searchText.includes(query.toLowerCase());
        });
        
        this.displayEnhancedResults(results, query, inputElement);
    }
    
    displayEnhancedResults(results, query, inputElement) {
        const isMobile = inputElement.classList.contains('search-input-mobile');
        const resultsContainer = isMobile ? 
            document.getElementById('searchResultsMobile') : 
            document.getElementById('searchResultsNav');
        
        if (!resultsContainer) return;
        
        if (results.length === 0) {
            resultsContainer.innerHTML = '<div class="search-result-item">No results found</div>';
            resultsContainer.style.display = 'block';
            return;
        }
        
        const resultsHTML = results.slice(0, 8).map(result => {
            const icon = result.type === 'navigation' ? 'fas fa-link' : 'fas fa-heading';
            return `
                <div class="search-result-item" data-url="${result.url}">
                    <i class="${icon}"></i>
                    <span>${this.highlightText(result.title, query)}</span>
                </div>
            `;
        }).join('');
        
        resultsContainer.innerHTML = resultsHTML;
        resultsContainer.style.display = 'block';
        
        // Add click handlers
        resultsContainer.querySelectorAll('.search-result-item').forEach(item => {
            item.addEventListener('click', () => {
                const url = item.dataset.url;
                if (url) {
                    window.location.href = url;
                }
            });
        });
    }
    
    highlightText(text, query) {
        if (!query) return text;
        const regex = new RegExp(`(${query})`, 'gi');
        return text.replace(regex, '<mark>$1</mark>');
    }
    
    hideSearchResults(inputElement) {
        const isMobile = inputElement.classList.contains('search-input-mobile');
        const resultsContainer = isMobile ? 
            document.getElementById('searchResultsMobile') : 
            document.getElementById('searchResultsNav');
        
        if (resultsContainer) {
            resultsContainer.style.display = 'none';
        }
    }
    
    setupKeyboardShortcuts() {
        document.addEventListener('keydown', (e) => {
            // Ctrl+K or Cmd+K to focus search
            if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
                e.preventDefault();
                const searchInput = document.querySelector('.search-input-nav, .search-input-mobile');
                if (searchInput) {
                    searchInput.focus();
                }
            }
            
            // Escape to close search
            if (e.key === 'Escape') {
                const searchInputs = document.querySelectorAll('.search-input-nav, .search-input-mobile');
                searchInputs.forEach(input => {
                    this.hideSearchResults(input);
                    input.blur();
                });
            }
        });
    }
    
    setupMobileNavigation() {
        // Improve mobile navigation experience
        const navbarToggler = document.querySelector('.navbar-toggler');
        const navbarCollapse = document.querySelector('.navbar-collapse');
        
        if (navbarToggler && navbarCollapse) {
            // Close mobile menu when clicking on a link
            navbarCollapse.addEventListener('click', (e) => {
                if (e.target.classList.contains('nav-link')) {
                    navbarToggler.click();
                }
            });
        }
        
        // Enhance mobile search
        const mobileSearchToggle = document.querySelector('[data-bs-target="#mobileSearch"]');
        const mobileSearchCollapse = document.getElementById('mobileSearch');
        
        if (mobileSearchToggle && mobileSearchCollapse) {
            mobileSearchCollapse.addEventListener('shown.bs.collapse', () => {
                const searchInput = document.querySelector('.search-input-mobile');
                if (searchInput) {
                    searchInput.focus();
                }
            });
        }
    }
    
    debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }
}

// Initialize on DOM load
document.addEventListener('DOMContentLoaded', () => {
    new EnhancedNavigation();
});

// Export for use by other scripts
window.EnhancedNavigation = EnhancedNavigation;