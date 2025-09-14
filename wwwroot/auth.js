class AuthManager {
    constructor() {
        console.log('AuthManager 构造函数开始');
        this.currentUser = null;
        this.token = localStorage.getItem('authToken');
        console.log('从localStorage获取token:', this.token ? '存在' : '不存在');
        this.initializeElements();
        this.bindEvents();
        // 延迟检查认证状态，避免页面加载时的跳转问题
        setTimeout(() => this.checkAuthStatus(), 100);
        console.log('AuthManager 构造函数完成');
    }

    initializeElements() {
        this.loginTab = document.getElementById('loginTab');
        this.registerTab = document.getElementById('registerTab');
        this.loginForm = document.getElementById('loginForm');
        this.registerForm = document.getElementById('registerForm');
        this.authMessage = document.getElementById('authMessage');
        
        // 检查是否在登录页面
        this.isLoginPage = !!(this.loginTab && this.registerTab && this.loginForm && this.registerForm);
        console.log('AuthManager初始化，是否在登录页面:', this.isLoginPage);
    }

    bindEvents() {
        // 只在登录页面绑定事件
        if (this.isLoginPage) {
            console.log('绑定登录页面事件');
            // 标签切换
            if (this.loginTab) this.loginTab.addEventListener('click', () => this.switchTab('login'));
            if (this.registerTab) this.registerTab.addEventListener('click', () => this.switchTab('register'));

            // 表单提交
            if (this.loginForm) this.loginForm.addEventListener('submit', (e) => this.handleLogin(e));
            if (this.registerForm) this.registerForm.addEventListener('submit', (e) => this.handleRegister(e));
        } else {
            console.log('不在登录页面，跳过事件绑定');
        }
    }

    switchTab(tab) {
        if (!this.isLoginPage) return;
        
        // 移除所有活动状态
        document.querySelectorAll('.tab-btn').forEach(btn => btn.classList.remove('active'));
        document.querySelectorAll('.auth-form').forEach(form => form.classList.remove('active'));

        if (tab === 'login') {
            if (this.loginTab) this.loginTab.classList.add('active');
            if (this.loginForm) this.loginForm.classList.add('active');
        } else {
            if (this.registerTab) this.registerTab.classList.add('active');
            if (this.registerForm) this.registerForm.classList.add('active');
        }

        this.clearMessage();
    }

    async handleLogin(e) {
        e.preventDefault();
        this.clearMessage();

        const username = document.getElementById('loginUsername').value;
        const password = document.getElementById('loginPassword').value;

        try {
            const response = await fetch('/api/auth/login', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ username, password })
            });

            const data = await response.json();

            if (data.success) {
                this.token = data.token;
                this.currentUser = data.user;
                localStorage.setItem('authToken', this.token);
                localStorage.setItem('currentUser', JSON.stringify(this.currentUser));
                this.showMessage('登录成功！正在跳转...', 'success');
                setTimeout(() => {
                    window.location.href = '/';
                }, 1000);
            } else {
                this.showMessage(data.message || '登录失败', 'error');
            }
        } catch (error) {
            console.error('登录错误:', error);
            this.showMessage('网络错误，请稍后重试', 'error');
        }
    }

    async handleRegister(e) {
        e.preventDefault();
        this.clearMessage();

        const username = document.getElementById('registerUsername').value;
        const email = document.getElementById('registerEmail').value;
        const password = document.getElementById('registerPassword').value;
        const confirmPassword = document.getElementById('confirmPassword').value;

        if (password !== confirmPassword) {
            this.showMessage('两次输入的密码不一致', 'error');
            return;
        }

        try {
            const response = await fetch('/api/auth/register', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({ username, email, password })
            });

            const data = await response.json();

            if (data.success) {
                this.token = data.token;
                this.currentUser = data.user;
                localStorage.setItem('authToken', this.token);
                localStorage.setItem('currentUser', JSON.stringify(this.currentUser));
                this.showMessage('注册成功！正在跳转...', 'success');
                setTimeout(() => {
                    window.location.href = '/';
                }, 1000);
            } else {
                this.showMessage(data.message || '注册失败', 'error');
            }
        } catch (error) {
            console.error('注册错误:', error);
            this.showMessage('网络错误，请稍后重试', 'error');
        }
    }

    showMessage(message, type) {
        if (this.authMessage) {
            this.authMessage.textContent = message;
            this.authMessage.className = `auth-message ${type}`;
            this.authMessage.style.display = 'block';
        }
    }

    clearMessage() {
        if (this.authMessage) {
            this.authMessage.style.display = 'none';
            this.authMessage.textContent = '';
        }
    }

    checkAuthStatus() {
        console.log('检查认证状态:', {
            hasToken: !!this.token,
            token: this.token?.substring(0, 20) + '...',
            currentUser: this.currentUser
        });
        
        if (this.token) {
            // 验证token是否有效
            this.validateToken();
        } else {
            // 如果没有token，尝试从localStorage恢复用户信息
            const savedUser = localStorage.getItem('currentUser');
            console.log('从localStorage恢复用户信息:', savedUser);
            if (savedUser) {
                try {
                    this.currentUser = JSON.parse(savedUser);
                    console.log('用户信息恢复成功:', this.currentUser);
                    // 通知聊天应用更新用户信息
                    this.notifyUserInfoUpdated();
                } catch (e) {
                    console.error('用户信息解析失败:', e);
                    localStorage.removeItem('currentUser');
                }
            } else {
                console.log('没有保存的用户信息');
            }
        }
    }

    notifyUserInfoUpdated() {
        console.log('通知用户信息更新:', this.currentUser);
        // 触发自定义事件，通知聊天应用用户信息已更新
        window.dispatchEvent(new CustomEvent('userInfoUpdated', {
            detail: { user: this.currentUser }
        }));
        console.log('用户信息更新事件已发送');
    }

    async validateToken() {
        try {
            const response = await fetch('/api/auth/me', {
                headers: {
                    'Authorization': `Bearer ${this.token}`
                }
            });

            if (response.ok) {
                const user = await response.json();
                this.currentUser = user;
                localStorage.setItem('currentUser', JSON.stringify(user));
                // 通知聊天应用用户信息已更新
                this.notifyUserInfoUpdated();
                // 只有在登录页面且token有效时才跳转到主页
                if (window.location.pathname === '/login.html') {
                    setTimeout(() => {
                        window.location.href = '/';
                    }, 500);
                }
            } else {
                // 只有在主页时才执行logout，避免在登录页面时跳转
                if (window.location.pathname !== '/login.html') {
                    this.logout();
                }
            }
        } catch (error) {
            console.error('Token验证失败:', error);
            // 只有在主页时才执行logout，避免在登录页面时跳转
            if (window.location.pathname !== '/login.html') {
                this.logout();
            }
        }
    }

    logout() {
        this.token = null;
        this.currentUser = null;
        localStorage.removeItem('authToken');
        localStorage.removeItem('currentUser');
        window.location.href = '/login.html';
    }

    getAuthHeaders() {
        return {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${this.token}`
        };
    }
}

// 全局认证管理器
window.authManager = new AuthManager();
