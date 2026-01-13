// Wait for DOM to be fully loaded
document.addEventListener('DOMContentLoaded', function() {
    console.log('Site.js loaded successfully!');
    
    // ============================================
    // DARK MODE FUNCTIONALITY
    // ============================================
    
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = document.getElementById('themeIcon');
    
    if (themeToggle && themeIcon) {
        console.log('Dark mode elements found!');
        
        // Load saved theme or default to light
        let currentTheme = 'light';
        try {
            currentTheme = localStorage.getItem('theme') || 'light';
        } catch (e) {
            console.log('LocalStorage not available, using session theme');
        }
        
        // Apply theme
        document.documentElement.setAttribute('data-theme', currentTheme);
        updateThemeIcon(currentTheme);
        
        // Theme toggle click
        themeToggle.addEventListener('click', function() {
            console.log('Theme toggle clicked!');
            const current = document.documentElement.getAttribute('data-theme');
            const newTheme = current === 'dark' ? 'light' : 'dark';
            
            document.documentElement.setAttribute('data-theme', newTheme);
            updateThemeIcon(newTheme);
            
            try {
                localStorage.setItem('theme', newTheme);
            } catch (e) {
                console.log('Cannot save theme to localStorage');
            }
        });
    } else {
        console.error('Dark mode elements not found!');
    }
    
    function updateThemeIcon(theme) {
        if (themeIcon) {
            if (theme === 'dark') {
                themeIcon.className = 'fas fa-sun';
            } else {
                themeIcon.className = 'fas fa-moon';
            }
        }
    }
    
    // ============================================
    // CHATBOT FUNCTIONALITY
    // ============================================
    
    const chatbotToggle = document.getElementById('chatbotToggle');
    const chatbotWindow = document.getElementById('chatbotWindow');
    const chatbotClose = document.getElementById('chatbotClose');
    const chatbotMessages = document.getElementById('chatbotMessages');
    const chatbotInput = document.getElementById('chatbotInput');
    const chatbotSend = document.getElementById('chatbotSend');
    
    if (chatbotToggle && chatbotWindow) {
        console.log('Chatbot elements found!');
        
        // Toggle chatbot
        chatbotToggle.addEventListener('click', function(e) {
            e.preventDefault();
            console.log('Chatbot toggle clicked!');
            chatbotWindow.classList.toggle('active');
        });
        
        // Close chatbot
        if (chatbotClose) {
            chatbotClose.addEventListener('click', function(e) {
                e.preventDefault();
                console.log('Chatbot close clicked!');
                chatbotWindow.classList.remove('active');
            });
        }
        
        // Quick action buttons
        const quickBtns = document.querySelectorAll('.quick-action-btn');
        quickBtns.forEach(btn => {
            btn.addEventListener('click', function() {
                const action = this.getAttribute('data-action');
                console.log('Quick action clicked:', action);
                handleQuickAction(action);
            });
        });
        
        // Send button
        if (chatbotSend && chatbotInput) {
            chatbotSend.addEventListener('click', function() {
                const message = chatbotInput.value.trim();
                if (message) {
                    processUserMessage(message);
                    chatbotInput.value = '';
                }
            });
            
            // Enter key
            chatbotInput.addEventListener('keypress', function(e) {
                if (e.key === 'Enter') {
                    const message = this.value.trim();
                    if (message) {
                        processUserMessage(message);
                        this.value = '';
                    }
                }
            });
        }
    } else {
        console.error('Chatbot elements not found!');
    }
    
    // Chatbot helper functions
    function addMessage(text, isBot = true, links = []) {
        if (!chatbotMessages) return;
        
        const msgDiv = document.createElement('div');
        msgDiv.className = isBot ? 'chatbot-message bot' : 'chatbot-message user';
        
        let html = `<div class="message-bubble">${text.replace(/\n/g, '<br>')}</div>`;
        
        if (links.length > 0) {
            html += '<div class="mt-2">';
            links.forEach(link => {
                html += `<a href="${link.url}" class="btn btn-sm btn-primary me-2 mb-2">${link.text}</a>`;
            });
            html += '</div>';
        }
        
        msgDiv.innerHTML = html;
        chatbotMessages.appendChild(msgDiv);
        chatbotMessages.scrollTop = chatbotMessages.scrollHeight;
    }
    
    function processUserMessage(message) {
        addMessage(message, false);
        
        setTimeout(() => {
            const lower = message.toLowerCase();
            let response = getResponse(lower);
            addMessage(response.text, true, response.links);
        }, 500);
    }
    
    function handleQuickAction(action) {
        const responses = {
            'how-to-log': {
                text: 'To log a workout:\n1. Click "Log Workout" in menu\n2. Select exercise type\n3. Enter duration & calories\n4. Click "Log Workout"',
                question: 'How to log workout?'
            },
            'set-goals': {
                text: 'To set goals:\n1. Click "Goals" in menu\n2. Click "Create New Goal"\n3. Enter goal details\n4. Click "Create Goal"',
                question: 'How to set goals?'
            },
            'add-friends': {
                text: 'To add friends:\n1. Click "Friends" in menu\n2. Click "Find Friends"\n3. Search by name\n4. Send friend request',
                question: 'How to add friends?'
            },
            'view-progress': {
                text: 'View progress:\n1. Dashboard - overview\n2. History - all workouts\n3. Goals - goal progress',
                question: 'View my progress'
            }
        };
        
        const response = responses[action];
        if (response) {
            addMessage(response.question, false);
            setTimeout(() => {
                addMessage(response.text, true);
            }, 500);
        }
    }
    
    function getResponse(message) {
        if (message.includes('log') || message.includes('workout')) {
            return {
                text: 'To log workout: Click "Log Workout" → Fill form → Save',
                links: [{ text: 'Log Workout', url: '/Fitness/LogWorkout' }]
            };
        } else if (message.includes('goal')) {
            return {
                text: 'To set goals: Click "Goals" → Create New Goal → Fill details',
                links: [{ text: 'Go to Goals', url: '/Goals/Index' }]
            };
        } else if (message.includes('friend')) {
            return {
                text: 'To add friends: Click "Friends" → Find Friends → Send request',
                links: [{ text: 'Find Friends', url: '/Social/FindFriends' }]
            };
        } else if (message.includes('dark') || message.includes('theme')) {
            return {
                text: 'Click the moon/sun icon in top-right to toggle dark mode!',
                links: []
            };
        } else {
            return {
                text: 'I can help with:\n• Logging workouts\n• Setting goals\n• Adding friends\n• Viewing progress\n\nWhat do you need help with?',
                links: []
            };
        }
    }
    
    // ============================================
    // GENERAL UTILITIES
    // ============================================
    
    // Auto-hide alerts
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        setTimeout(() => {
            if (alert && alert.classList) {
                const bsAlert = bootstrap.Alert.getInstance(alert) || new bootstrap.Alert(alert);
                bsAlert.close();
            }
        }, 5000);
    });
    
    // Format date inputs
    const dateInputs = document.querySelectorAll('input[type="date"]');
    const today = new Date().toISOString().split('T')[0];
    dateInputs.forEach(input => {
        if (!input.value) {
            input.value = today;
        }
    });
});

// Confirm delete
function confirmDelete(message) {
    return confirm(message || 'Are you sure you want to delete this item?');
}

console.log('Site.js file loaded');