class ChatApp {
    constructor() {
        this.currentSessionId = null;
        this.isProcessing = false; // 是否正在处理请求
        this.messageQueue = []; // 消息队列
        this.currentAbortController = null; // 当前请求的AbortController
        this.initializeElements();
        this.bindEvents();
        this.disableChatInterface(); // 初始时禁用界面
        
        // 立即检查localStorage中的认证信息
        this.checkLocalStorageAuth();
        
        // 然后进行完整的认证检查
        this.checkAuthAndInitialize();
    }

    checkLocalStorageAuth() {
        console.log('=== 开始检查localStorage认证信息 ===');
        const token = localStorage.getItem('authToken');
        const userStr = localStorage.getItem('currentUser');
        
        console.log('localStorage内容:', {
            token: token ? token.substring(0, 20) + '...' : 'null',
            userStr: userStr ? '存在' : 'null',
            allKeys: Object.keys(localStorage)
        });
        
        if (token && userStr) {
            try {
                const user = JSON.parse(userStr);
                console.log('✅ 从localStorage找到认证信息:', { 
                    token: token.substring(0, 20) + '...', 
                    user: user 
                });
                
                // 直接更新界面，不等待authManager
                this.username.textContent = user.username;
                this.enableChatInterface();
                console.log('✅ 界面更新完成，用户名:', user.username);
                
                // 如果authManager存在，也更新它
                if (window.authManager) {
                    window.authManager.token = token;
                    window.authManager.currentUser = user;
                    console.log('✅ authManager已更新');
                } else {
                    console.log('⏳ authManager未初始化，等待中...');
                    // 等待authManager初始化
                    setTimeout(() => {
                        if (window.authManager) {
                            window.authManager.token = token;
                            window.authManager.currentUser = user;
                            console.log('✅ authManager延迟更新完成');
                        }
                    }, 100);
                }
                
                // 加载聊天历史
                this.loadChatHistory();
                
            } catch (error) {
                console.error('解析localStorage用户信息失败:', error);
                localStorage.clear();
            }
        } else {
            console.log('❌ localStorage中没有认证信息');
        }
        
        console.log('=== localStorage认证检查完成 ===');
    }

    checkAuthAndInitialize() {
        console.log('开始认证检查...');
        
        // 等待authManager初始化
        const checkAuthManager = () => {
            if (window.authManager) {
                console.log('认证管理器已初始化:', window.authManager);
                
                // 检查认证状态
                const isAuthenticated = window.authManager.isAuthenticated();
                console.log('认证状态:', isAuthenticated);
                
                if (isAuthenticated) {
                    this.enableChatInterface();
                    this.loadChatHistory();
                } else {
                    this.disableChatInterface();
                }
                
                // 监听认证状态变化
                window.addEventListener('authStatusChanged', (event) => {
                    console.log('认证状态变化事件:', event.detail);
                    if (event.detail.authenticated) {
                        this.enableChatInterface();
                        this.loadChatHistory();
                    } else {
                        this.disableChatInterface();
                    }
                });
                
                // 监听用户信息更新
                window.addEventListener('userInfoUpdated', (event) => {
                    console.log('用户信息更新事件:', event.detail);
                    this.updateUserInfo(event.detail.user);
                });
                
                console.log('认证检查完成，界面已启用');
            } else {
                console.log('authManager未初始化，100ms后重试...');
                setTimeout(checkAuthManager, 100);
            }
        };
        
        checkAuthManager();
    }

    updateUserInfo(user) {
        console.log('更新用户信息:', user);
        if (user && user.username) {
            this.username.textContent = user.username;
        }
    }

    initializeElements() {
        this.chatMessages = document.getElementById('chatMessages');
        this.messageInput = document.getElementById('messageInput');
        this.sendBtn = document.getElementById('sendBtn');
        this.cancelBtn = document.getElementById('cancelBtn');
        this.newChatBtn = document.getElementById('newChatBtn');
        this.clearChatBtn = document.getElementById('clearChatBtn');
        this.loadingOverlay = document.getElementById('loadingOverlay');
        this.chatHistory = document.getElementById('chatHistory');
        this.username = document.getElementById('username');
        this.logoutBtn = document.getElementById('logoutBtn');
        this.charCount = document.getElementById('charCount');
        this.apiStatus = document.getElementById('apiStatus');
        this.queueStatus = document.getElementById('queueStatus');
        this.queueCount = document.getElementById('queueCount');
    }

    bindEvents() {
        this.sendBtn.addEventListener('click', () => this.sendMessage());
        this.cancelBtn.addEventListener('click', () => this.cancelCurrentRequest());
        this.newChatBtn.addEventListener('click', () => this.startNewChat());
        this.clearChatBtn.addEventListener('click', () => this.clearCurrentChat());
        this.logoutBtn.addEventListener('click', () => this.logout());
        
        this.messageInput.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                this.sendMessage();
            }
        });
        
        this.messageInput.addEventListener('input', () => this.handleInputChange());
    }

    handleInputChange() {
        const message = this.messageInput.value.trim();
        const charCount = this.messageInput.value.length;
        
        this.charCount.textContent = `${charCount}/2000`;
        
        if (charCount > 2000) {
            this.charCount.style.color = '#ff6b6b';
        } else if (charCount > 1800) {
            this.charCount.style.color = '#ffa726';
        } else {
            this.charCount.style.color = '#8e8ea0';
        }
        
        this.sendBtn.disabled = !message || this.isProcessing;
    }

    enableChatInterface() {
        this.messageInput.disabled = false;
        this.sendBtn.disabled = !this.messageInput.value.trim() || this.isProcessing;
        this.newChatBtn.disabled = false;
        this.clearChatBtn.disabled = false;
        this.logoutBtn.disabled = false;
    }

    disableChatInterface() {
        this.messageInput.disabled = true;
        this.sendBtn.disabled = true;
        this.newChatBtn.disabled = true;
        this.clearChatBtn.disabled = true;
        this.logoutBtn.disabled = true;
    }

    setLoading(loading) {
        if (loading) {
            this.loadingOverlay.style.display = 'flex';
            this.sendBtn.disabled = true;
            this.cancelBtn.style.display = 'inline-flex';
        } else {
            this.loadingOverlay.style.display = 'none';
            this.sendBtn.disabled = !this.messageInput.value.trim() || this.isProcessing;
            this.cancelBtn.style.display = 'none';
        }
    }

    updateUIState() {
        this.sendBtn.disabled = !this.messageInput.value.trim() || this.isProcessing;
        this.newChatBtn.disabled = this.isProcessing;
        this.clearChatBtn.disabled = this.isProcessing;
    }

    addMessage(role, content) {
        const messageDiv = document.createElement('div');
        messageDiv.className = `message ${role}`;
        
        const avatar = document.createElement('div');
        avatar.className = 'message-avatar';
        avatar.textContent = role === 'user' ? '我' : 'AI';
        
        const messageContent = document.createElement('div');
        messageContent.className = 'message-content';
        
        const messageText = document.createElement('div');
        messageText.className = 'message-text';
        messageText.textContent = content;
        
        messageContent.appendChild(messageText);
        messageDiv.appendChild(avatar);
        messageDiv.appendChild(messageContent);
        
        this.chatMessages.appendChild(messageDiv);
        this.scrollToBottom();
    }

    scrollToBottom() {
        this.chatMessages.scrollTop = this.chatMessages.scrollHeight;
    }

    async sendMessage() {
        const message = this.messageInput.value.trim();
        if (!message) return;

        // 清空输入框
        this.messageInput.value = '';
        this.handleInputChange();

        // 添加用户消息到界面
        this.addMessage('user', message);

        // 将消息添加到队列
        this.addToQueue(message);
        
        // 如果当前没有在处理请求，开始处理队列
        if (!this.isProcessing) {
            this.processQueue();
        }
    }

    addToQueue(message) {
        this.messageQueue.push({
            message: message,
            timestamp: Date.now()
        });
        this.updateQueueStatus();
    }

    updateQueueStatus() {
        if (this.messageQueue.length > 0) {
            this.queueStatus.style.display = 'flex';
            this.queueCount.textContent = this.messageQueue.length;
        } else {
            this.queueStatus.style.display = 'none';
        }
    }

    async processQueue() {
        if (this.messageQueue.length === 0) {
            this.isProcessing = false;
            this.updateUIState();
            return;
        }

        this.isProcessing = true;
        this.updateUIState();

        // 从队列中取出第一个消息
        const { message } = this.messageQueue.shift();
        this.updateQueueStatus();

        // 显示加载状态
        this.setLoading(true);
        
        // 记录开始时间
        const startTime = Date.now();

        // 创建AbortController用于取消请求
        this.currentAbortController = new AbortController();

        try {
            // 调用后端API，设置超时
            const controller = new AbortController();
            const timeoutId = setTimeout(() => controller.abort(), 60000); // 60秒超时
            
            const response = await fetch('/api/chat/send', {
                method: 'POST',
                headers: window.authManager.getAuthHeaders(),
                body: JSON.stringify({
                    message: message,
                    sessionId: this.currentSessionId
                }),
                signal: controller.signal
            });
            
            clearTimeout(timeoutId);

            const data = await response.json();

            if (data.success) {
                // 计算响应时间
                const responseTime = Date.now() - startTime;
                console.log(`AI响应时间: ${responseTime}ms`);
                
                // 更新会话ID
                this.currentSessionId = data.sessionId;
                
                // 添加AI回复到界面
                this.addMessage('assistant', data.message);
                
                // 更新聊天历史
                this.updateChatHistory();
                
                this.apiStatus.textContent = `DeepSeek API 就绪 (${responseTime}ms)`;
                this.apiStatus.className = 'api-status';
            } else {
                throw new Error(data.error || '发送消息失败');
            }
        } catch (error) {
            if (error.name === 'AbortError') {
                console.log('请求已取消');
                this.addMessage('assistant', '请求已取消');
            } else if (error.name === 'TimeoutError' || error.message.includes('timeout')) {
                console.error('请求超时:', error);
                this.addMessage('assistant', '请求超时，AI响应时间过长，请稍后重试。');
                this.apiStatus.textContent = 'API 响应超时';
                this.apiStatus.className = 'api-status error';
            } else {
            console.error('发送消息失败:', error);
            this.addMessage('assistant', '抱歉，发生了错误，请稍后重试。');
            this.apiStatus.textContent = 'API 连接错误';
            this.apiStatus.className = 'api-status error';
            }
        } finally {
            this.setLoading(false);
            this.currentAbortController = null;
            
            // 继续处理队列中的下一个消息
            setTimeout(() => this.processQueue(), 100);
        }
    }

    cancelCurrentRequest() {
        if (this.currentAbortController) {
            this.currentAbortController.abort();
            this.currentAbortController = null;
        }
        
        // 清空队列
        this.messageQueue = [];
        this.updateQueueStatus();
        
        this.setLoading(false);
        this.addMessage('assistant', '请求已取消');
    }

    startNewChat() {
        this.currentSessionId = null;
        this.chatMessages.innerHTML = `
            <div class="welcome-message">
                <div class="welcome-content">
                    <i class="fas fa-robot"></i>
                    <h2>欢迎使用对话记账</h2>
                    <p>我是您的AI助手，可以帮您处理各种问题。请开始对话吧！</p>
                </div>
            </div>
        `;
        this.updateChatHistory();
    }

    async clearCurrentChat() {
        if (this.currentSessionId) {
            try {
                await fetch(`/api/chat/history/${this.currentSessionId}`, {
                    method: 'DELETE',
                    headers: window.authManager.getAuthHeaders()
                });
            } catch (error) {
                console.error('清空聊天历史失败:', error);
            }
        }
        this.startNewChat();
    }

    async loadChatHistory() {
        try {
            const response = await fetch('/api/chat/sessions-with-details', {
                headers: window.authManager.getAuthHeaders()
            });
            const sessions = await response.json();
            
            this.chatHistory.innerHTML = '';
            
            if (sessions.length === 0) {
                this.chatHistory.innerHTML = '<div class="chat-history-item">暂无聊天记录</div>';
                return;
            }

            sessions.forEach(session => {
                const historyItem = document.createElement('div');
                historyItem.className = 'chat-history-item';
                
                // 创建标题元素
                const titleElement = document.createElement('div');
                titleElement.className = 'chat-title';
                titleElement.textContent = session.title;
                
                // 创建时间元素
                const timeElement = document.createElement('div');
                timeElement.className = 'chat-time';
                const updateTime = new Date(session.updatedAt);
                timeElement.textContent = updateTime.toLocaleDateString() + ' ' + updateTime.toLocaleTimeString().substring(0, 5);
                
                historyItem.appendChild(titleElement);
                historyItem.appendChild(timeElement);
                historyItem.addEventListener('click', () => this.loadChatSession(session.sessionId));
                this.chatHistory.appendChild(historyItem);
            });
        } catch (error) {
            console.error('加载聊天历史失败:', error);
        }
    }

    async loadChatSession(sessionId) {
        try {
            const response = await fetch(`/api/chat/history/${sessionId}`, {
                headers: window.authManager.getAuthHeaders()
            });
            const messages = await response.json();
            
            this.currentSessionId = sessionId;
            this.chatMessages.innerHTML = '';
            
            messages.forEach(msg => {
                this.addMessage(msg.role, msg.content);
            });
            
            this.scrollToBottom();
        } catch (error) {
            console.error('加载聊天会话失败:', error);
        }
    }

    updateChatHistory() {
        this.loadChatHistory();
    }

    logout() {
        if (window.authManager) {
            window.authManager.logout();
        }
        window.location.href = '/login';
    }
}

// 页面加载完成后初始化
document.addEventListener('DOMContentLoaded', () => {
    window.chatApp = new ChatApp();
});