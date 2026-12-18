// AI чат панел – отваряне, изпращане на въпроси, история на разговорите
(() => {
    const panel = document.getElementById('chatPanel');
    const fab = document.getElementById('chatFab');
    const messages = document.getElementById('chatMessages');
    const suggestions = document.getElementById('chatSuggestions');
    const history = document.getElementById('chatHistory');
    const historyList = document.getElementById('chatHistoryList');
    const form = /** @type {HTMLFormElement | null} */ (document.getElementById('chatForm'));
    const input = /** @type {HTMLTextAreaElement | null} */ (document.getElementById('chatInput'));
    const sendBtn = /** @type {HTMLButtonElement | null} */ (document.getElementById('chatSendBtn'));

    if (!panel || !fab || !messages || !suggestions || !history || !historyList || !form || !input || !sendBtn) return;

    const tokenInput = /** @type {HTMLInputElement | null} */ (panel.querySelector('input[name="__RequestVerificationToken"]'));
    const token = tokenInput?.value ?? '';
    const assetId = panel.dataset.assetId ? parseInt(panel.dataset.assetId, 10) : null;

    const CONVERSATION_KEY = 'investlab-chat-conversation';
    const OPEN_KEY = 'investlab-chat-open';

    /** @type {number | null} */
    let conversationId = readNumber(CONVERSATION_KEY);
    let loaded = false;
    let sending = false;

    // ---------- Отваряне / затваряне ----------

    async function openPanel() {
        panel.classList.add('open');
        panel.setAttribute('aria-hidden', 'false');
        document.body.classList.add('chat-open');
        write(OPEN_KEY, '1');

        if (!loaded) {
            loaded = true;

            if (conversationId) {
                await loadConversation(conversationId);
            } else {
                showWelcome();
            }
        }

        input.focus();
    }

    function closePanel() {
        panel.classList.remove('open');
        panel.setAttribute('aria-hidden', 'true');
        document.body.classList.remove('chat-open');
        write(OPEN_KEY, '0');
    }

    fab.addEventListener('click', () => openPanel());
    document.getElementById('chatCloseBtn')?.addEventListener('click', closePanel);
    document.getElementById('chatNewBtn')?.addEventListener('click', newConversation);
    document.getElementById('chatHistoryBtn')?.addEventListener('click', toggleHistory);

    // ---------- Съобщения ----------

    function showWelcome() {
        messages.innerHTML = '';
        addMessage('assistant', 'Здравей! Аз съм твоят AI помощник за инвестиции. Попитай ме за акции, ETF-и, поръчки, риск – или как да използваш платформата.');
        suggestions.classList.remove('d-none');
    }

    /**
     * @param {'user' | 'assistant' | 'error'} role
     * @param {string} text
     * @param {string[] | null} [sources]
     */
    function addMessage(role, text, sources) {
        const row = document.createElement('div');
        row.className = `chat-msg chat-msg-${role}`;

        const bubble = document.createElement('div');
        bubble.className = 'chat-bubble';
        bubble.innerHTML = formatText(text);

        if (sources && sources.length) {
            const src = document.createElement('div');
            src.className = 'chat-sources';
            src.textContent = 'Свързани материали: ' + sources.join(', ');
            bubble.appendChild(src);
        }

        row.appendChild(bubble);
        messages.appendChild(row);
        messages.scrollTop = messages.scrollHeight;
    }

    function addTyping() {
        const row = document.createElement('div');
        row.className = 'chat-msg chat-msg-assistant';
        row.innerHTML = '<div class="chat-bubble chat-typing"><span></span><span></span><span></span></div>';
        messages.appendChild(row);
        messages.scrollTop = messages.scrollHeight;
        return row;
    }

    // Екранира HTML и превръща **текст** в удебелен
    /** @param {string} text */
    function formatText(text) {
        const escaped = text
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');

        return escaped.replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>');
    }

    // ---------- Изпращане ----------

    /** @param {string} question */
    async function send(question) {
        question = question.trim();
        if (!question || sending) return;

        sending = true;
        sendBtn.disabled = true;
        suggestions.classList.add('d-none');
        history.classList.add('d-none');

        addMessage('user', question);
        input.value = '';
        autoResize();

        const typing = addTyping();

        try {
            const response = await fetch('/AIChat/Send', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': token
                },
                body: JSON.stringify({ conversationId, message: question, assetId })
            });

            if (response.status === 429) {
                addMessage('error', 'Изпратихте твърде много въпроси. Изчакайте минута и опитайте отново.');
                return;
            }

            if (response.status === 401) {
                addMessage('error', 'Сесията ви е изтекла. Моля, влезте отново.');
                return;
            }

            const result = await response.json();

            if (!result.success) {
                addMessage('error', result.error || 'Възникна грешка. Опитайте отново.');
                return;
            }

            conversationId = result.data.conversationId;
            write(CONVERSATION_KEY, String(conversationId));
            addMessage('assistant', result.data.reply, result.data.sources);
        } catch {
            addMessage('error', 'Няма връзка със сървъра. Проверете интернет връзката.');
        } finally {
            typing.remove();
            sending = false;
            sendBtn.disabled = false;
            input.focus();
        }
    }

    form.addEventListener('submit', e => {
        e.preventDefault();
        send(input.value);
    });

    // Enter изпраща, Shift+Enter – нов ред
    input.addEventListener('keydown', e => {
        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            form.requestSubmit();
        }
    });

    input.addEventListener('input', autoResize);

    function autoResize() {
        if (!input) return;
        input.style.height = 'auto';
        input.style.height = Math.min(input.scrollHeight, 120) + 'px';
    }

    // Бутони с готов въпрос – в панела или навсякъде по страницата (напр. "Попитай AI за NVDA")
    document.addEventListener('click', async e => {
        const target = /** @type {HTMLElement} */ (e.target).closest('[data-chat-question]');
        if (!(target instanceof HTMLElement)) return;

        e.preventDefault();
        await openPanel();
        send(target.dataset.chatQuestion ?? '');
    });

    // ---------- Разговори ----------

    /** @param {number} id */
    async function loadConversation(id) {
        try {
            const response = await fetch(`/AIChat/Conversation/${id}`);

            if (!response.ok) {
                conversationId = null;
                remove(CONVERSATION_KEY);
                showWelcome();
                return;
            }

            const conversation = await response.json();
            conversationId = conversation.id;
            write(CONVERSATION_KEY, String(conversationId));

            messages.innerHTML = '';
            suggestions.classList.add('d-none');

            for (const message of conversation.messages) {
                const sources = message.sources ? message.sources.split('; ') : null;
                addMessage(message.role === 'User' ? 'user' : 'assistant', message.content, sources);
            }
        } catch {
            showWelcome();
        }
    }

    function newConversation() {
        conversationId = null;
        remove(CONVERSATION_KEY);
        history.classList.add('d-none');
        showWelcome();
        input.focus();
    }

    async function toggleHistory() {
        if (!history.classList.contains('d-none')) {
            history.classList.add('d-none');
            return;
        }

        history.classList.remove('d-none');
        historyList.innerHTML = '<div class="list-group-item small text-muted">Зареждане…</div>';

        try {
            const response = await fetch('/AIChat/Conversations');
            const conversations = await response.json();
            historyList.innerHTML = '';

            if (!conversations.length) {
                historyList.innerHTML = '<div class="list-group-item small text-muted">Още нямате разговори.</div>';
                return;
            }

            for (const c of conversations) {
                historyList.appendChild(createHistoryItem(c));
            }
        } catch {
            historyList.innerHTML = '<div class="list-group-item small text-danger">Грешка при зареждане.</div>';
        }
    }

    /** @param {{ id: number, title: string, updatedAt: string }} conversation */
    function createHistoryItem(conversation) {
        const item = document.createElement('div');
        item.className = 'list-group-item list-group-item-action chat-history-item';

        const title = document.createElement('div');
        title.className = 'chat-history-text';
        title.textContent = conversation.title;

        const date = document.createElement('small');
        date.className = 'text-muted d-block';
        date.textContent = new Date(conversation.updatedAt).toLocaleString('bg-BG');
        title.appendChild(date);

        const del = document.createElement('button');
        del.type = 'button';
        del.className = 'btn btn-sm btn-link text-danger';
        del.title = 'Изтрий';
        del.innerHTML = '<i class="bi bi-trash"></i>';

        title.addEventListener('click', async () => {
            history.classList.add('d-none');
            await loadConversation(conversation.id);
        });

        del.addEventListener('click', async e => {
            e.stopPropagation();
            if (!confirm('Да изтрия ли този разговор?')) return;

            await fetch(`/AIChat/Delete/${conversation.id}`, {
                method: 'POST',
                headers: { 'RequestVerificationToken': token }
            });

            if (conversationId === conversation.id) newConversation();
            item.remove();
        });

        item.append(title, del);
        return item;
    }

    // ---------- sessionStorage (може да е недостъпен в private режим) ----------

    /** @param {string} key */
    function readNumber(key) {
        try {
            const value = sessionStorage.getItem(key);
            return value ? parseInt(value, 10) : null;
        } catch {
            return null;
        }
    }

    /** @param {string} key @param {string} value */
    function write(key, value) {
        try { sessionStorage.setItem(key, value); } catch { /* няма значение */ }
    }

    /** @param {string} key */
    function remove(key) {
        try { sessionStorage.removeItem(key); } catch { /* няма значение */ }
    }

    // Ако панелът е бил отворен на предишната страница – отваряме го пак
    try {
        if (sessionStorage.getItem(OPEN_KEY) === '1') openPanel();
    } catch { /* няма значение */ }
})();