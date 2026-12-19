// iText Core 9.8.2 Learning Studio Frontend
const state = {
    curriculum: { lessons: [], quizzes: [], solutions: [] },
    activeSidebarTab: 'lessons', // lessons | quizzes | solutions
    activeItemId: null,
    activeMode: 'code', // code | richtext | decrypt
    monacoEditor: null,
    quill: null,
    currentPdfUrl: null,
    currentPdfFilename: 'itext-output.pdf',
    originalCode: '',
    extraBlocks: [], // inserted DIV or Table blocks in Rich Text mode
    quizAnswers: {},
    theme: 'dark',
    isEditorFullscreen: false
};

// ==================== INITIALIZATION ====================
document.addEventListener('DOMContentLoaded', async () => {
    initQuill();
    initMonaco();
    bindUIEvents();
    await loadCurriculum();
});

function initQuill() {
    state.quill = new Quill('#quillEditor', {
        theme: 'snow',
        placeholder: 'พิมพ์ข้อความที่นี่ จัดตัวหนา เอียง สี หรือจัดตำแหน่ง แล้วกดรันสร้างไฟล์ PDF...',
        modules: {
            toolbar: [
                [{ header: [1, 2, 3, false] }],
                ['bold', 'italic', 'underline'],
                [{ color: [] }, { background: [] }],
                [{ align: [] }],
                [{ list: 'bullet' }],
                ['clean']
            ]
        }
    });
}

function initMonaco() {
    require.config({ paths: { vs: 'https://cdn.jsdelivr.net/npm/monaco-editor@0.52.2/min/vs' } });
    require(['vs/editor/editor.main'], () => {
        state.monacoEditor = monaco.editor.create(document.getElementById('monacoContainer'), {
            value: '// กำลังโหลดบทเรียน iText Core 9.8.2...',
            language: 'csharp',
            theme: 'vs-dark',
            automaticLayout: true,
            fontFamily: "'JetBrains Mono', monospace",
            fontSize: 13.5,
            lineHeight: 21,
            minimap: { enabled: false },
            scrollBeyondLastLine: false,
            tabSize: 4,
            wordWrap: 'on'
        });

        // Ctrl+Enter / Cmd+Enter to run code immediately
        state.monacoEditor.addCommand(monaco.KeyMod.CtrlCmd | monaco.KeyCode.Enter, () => {
            if (state.isEditorFullscreen) setEditorFullscreen(false);
            runActiveMode();
        });

        if (state.originalCode) {
            state.monacoEditor.setValue(state.originalCode);
        }
    });
}

async function loadCurriculum() {
    try {
        const res = await fetch('/api/curriculum');
        state.curriculum = await res.json();
        renderSidebar();
        if (state.curriculum.lessons.length > 0) {
            selectLesson(state.curriculum.lessons[0].id);
        }
    } catch (err) {
        document.getElementById('sidebarList').innerHTML =
            `<div class="loading-placeholder">โหลดข้อมูลไม่สำเร็จ: ${err.message}</div>`;
    }
}

// ==================== UI EVENTS ====================
function bindUIEvents() {
    // Sidebar tabs
    document.querySelectorAll('.sidebar-tab').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.sidebar-tab').forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            state.activeSidebarTab = btn.dataset.tab;
            renderSidebar();
            autoSelectFirstInTab();
        });
    });

    // Search
    document.getElementById('sidebarSearch').addEventListener('input', () => renderSidebar());

    // Mode tabs (Code / Rich Text / Decrypt)
    document.querySelectorAll('.mode-tab').forEach(btn => {
        btn.addEventListener('click', () => switchEditorMode(btn.dataset.mode));
    });

    // Run button
    document.getElementById('runBtn').addEventListener('click', () => {
        if (state.isEditorFullscreen) setEditorFullscreen(false);
        runActiveMode();
    });

    // Fullscreen toggle for Editor pane
    document.getElementById('toggleFullscreenEditorBtn').addEventListener('click', () => {
        setEditorFullscreen(!state.isEditorFullscreen);
    });

    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && state.isEditorFullscreen) {
            setEditorFullscreen(false);
        }
    });
    document.getElementById('resetCodeBtn').addEventListener('click', () => {
        if (state.monacoEditor && state.originalCode) {
            state.monacoEditor.setValue(state.originalCode);
        }
    });

    // Sync Rich Text -> C# Code
    document.getElementById('syncCodeBtn').addEventListener('click', async () => {
        const payload = buildRichTextPayload();
        const res = await fetch('/api/pdf/richtext/code', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });
        if (res.ok) {
            const data = await res.json();
            switchEditorMode('code');
            if (state.monacoEditor) {
                state.monacoEditor.setValue(data.cSharpCode);
            }
        }
    });

    // Theme toggle
    document.getElementById('themeToggleBtn').addEventListener('click', () => {
        state.theme = state.theme === 'dark' ? 'light' : 'dark';
        document.body.className = state.theme === 'dark' ? 'theme-dark' : 'theme-light';
        document.getElementById('themeToggleBtn').textContent = state.theme === 'dark' ? '☀️' : '🌙';
        if (window.monaco) {
            monaco.editor.setTheme(state.theme === 'dark' ? 'vs-dark' : 'vs');
        }
    });

    // Collapse context panel
    document.getElementById('toggleContextBtn').addEventListener('click', () => {
        const body = document.getElementById('contextBody');
        const btn = document.getElementById('toggleContextBtn');
        const collapsed = body.classList.toggle('hidden');
        btn.textContent = collapsed ? 'ขยายคำอธิบาย ▼' : 'ย่อคำอธิบาย ▲';
    });

    // Rich Text options toggles
    document.getElementById('optEncrypt').addEventListener('change', (e) => {
        document.getElementById('optEncryptPwdWrap').classList.toggle('hidden', !e.target.checked);
    });
    document.getElementById('optSign').addEventListener('change', (e) => {
        document.getElementById('optSignWrap').classList.toggle('hidden', !e.target.checked);
    });

    // Insert DIV / Table helpers in Rich Text
    document.getElementById('insertDivBtn').addEventListener('click', () => {
        const text = prompt('ข้อความที่ต้องการใส่ในกล่อง DIV:', 'กล่องข้อมูลสำคัญ (DIV Container)');
        if (text) {
            state.extraBlocks.push({
                type: 'div',
                align: 'left',
                backgroundColor: '#eff6ff',
                borderColor: '#3b82f6',
                runs: [{ text, bold: true }]
            });
            renderExtraBlocksBar();
        }
    });

    document.getElementById('insertTableBtn').addEventListener('click', () => {
        state.extraBlocks.push({
            type: 'table',
            tableRows: [
                ['ลำดับ', 'รายการ', 'จำนวนเงิน (บาท)'],
                ['1', 'เอกสารตัวอย่าง iText 9.8.2', '1,200.00'],
                ['2', 'บริการฝึกอบรม .NET PDF', '2,500.00']
            ]
        });
        renderExtraBlocksBar();
    });

    // Decrypt tool run
    document.getElementById('decryptRunBtn').addEventListener('click', runDecryptTool);

    // PDF actions
    document.getElementById('downloadPdfBtn').addEventListener('click', () => {
        if (!state.currentPdfUrl) return;
        const a = document.createElement('a');
        a.href = state.currentPdfUrl;
        a.download = state.currentPdfFilename;
        a.click();
    });
    document.getElementById('openPdfTabBtn').addEventListener('click', () => {
        if (state.currentPdfUrl) window.open(state.currentPdfUrl, '_blank');
    });
}

function switchEditorMode(mode) {
    state.activeMode = mode;
    document.querySelectorAll('.mode-tab').forEach(b => b.classList.toggle('active', b.dataset.mode === mode));
    document.getElementById('codeModeContainer').classList.toggle('hidden', mode !== 'code');
    document.getElementById('richTextModeContainer').classList.toggle('hidden', mode !== 'richtext');
    document.getElementById('decryptModeContainer').classList.toggle('hidden', mode !== 'decrypt');
    document.getElementById('syncCodeBtn').classList.toggle('hidden', mode !== 'richtext');
    document.getElementById('resetCodeBtn').classList.toggle('hidden', mode !== 'code');
    document.getElementById('runBtn').classList.toggle('hidden', mode === 'decrypt');
    if (mode === 'code' && state.monacoEditor) {
        setTimeout(() => state.monacoEditor.layout(), 0);
    }
}

function setEditorFullscreen(enabled) {
    state.isEditorFullscreen = enabled;
    const pane = document.getElementById('editorPane');
    const btn = document.getElementById('toggleFullscreenEditorBtn');
    pane.classList.toggle('fullscreen', enabled);
    if (enabled) {
        btn.textContent = '↩ คืนสู่หน้าจอเดิม';
        btn.classList.remove('btn-secondary');
        btn.classList.add('btn-restore');
    } else {
        btn.textContent = '⛶ ขยายเต็มจอ';
        btn.classList.remove('btn-restore');
        btn.classList.add('btn-secondary');
    }
    if (state.monacoEditor) {
        setTimeout(() => state.monacoEditor.layout(), 20);
    }
}

// ==================== SIDEBAR RENDERING ====================
function renderSidebar() {
    const container = document.getElementById('sidebarList');
    const query = document.getElementById('sidebarSearch').value.trim().toLowerCase();
    container.innerHTML = '';

    if (state.activeSidebarTab === 'lessons') {
        const filtered = state.curriculum.lessons.filter(l =>
            !query || l.title.toLowerCase().includes(query) || l.module.toLowerCase().includes(query) || l.thaiSubtitle.toLowerCase().includes(query)
        );
        const groups = groupBy(filtered, l => l.module);
        for (const [mod, items] of Object.entries(groups)) {
            const titleEl = document.createElement('div');
            titleEl.className = 'module-group-title';
            titleEl.textContent = mod;
            container.appendChild(titleEl);

            items.forEach(item => {
                const btn = document.createElement('button');
                btn.className = `nav-item ${state.activeItemId === item.id ? 'active' : ''}`;
                btn.textContent = item.title;
                btn.addEventListener('click', () => selectLesson(item.id));
                container.appendChild(btn);
            });
        }
    } else if (state.activeSidebarTab === 'quizzes') {
        const filtered = state.curriculum.quizzes.filter(q =>
            !query || q.question.toLowerCase().includes(query) || q.challengeTitle.toLowerCase().includes(query) || q.module.toLowerCase().includes(query)
        );
        filtered.forEach((q, idx) => {
            const btn = document.createElement('button');
            btn.className = `nav-item ${state.activeItemId === q.id ? 'active' : ''}`;
            const answered = state.quizAnswers[q.id] !== undefined ? '✅ ' : '📝 ';
            btn.textContent = `${answered}แบบทดสอบ ${idx + 1}: ${q.module.replace(/^Module \d+:\s*/, '')}`;
            btn.addEventListener('click', () => selectQuiz(q.id));
            container.appendChild(btn);
        });
    } else {
        const filtered = state.curriculum.solutions.filter(s =>
            !query || s.title.toLowerCase().includes(query) || s.module.toLowerCase().includes(query)
        );
        filtered.forEach(s => {
            const btn = document.createElement('button');
            btn.className = `nav-item ${state.activeItemId === s.id ? 'active' : ''}`;
            btn.textContent = `💡 ${s.title}`;
            btn.addEventListener('click', () => selectSolution(s.id));
            container.appendChild(btn);
        });
    }
}

function autoSelectFirstInTab() {
    if (state.activeSidebarTab === 'lessons' && state.curriculum.lessons.length) {
        selectLesson(state.curriculum.lessons[0].id);
    } else if (state.activeSidebarTab === 'quizzes' && state.curriculum.quizzes.length) {
        selectQuiz(state.curriculum.quizzes[0].id);
    } else if (state.activeSidebarTab === 'solutions' && state.curriculum.solutions.length) {
        selectSolution(state.curriculum.solutions[0].id);
    }
}

// ==================== SELECTION HANDLERS ====================
function selectLesson(id) {
    const lesson = state.curriculum.lessons.find(l => l.id === id);
    if (!lesson) return;
    state.activeItemId = id;
    state.originalCode = lesson.sampleCode;
    state.currentPdfFilename = `itext-lesson-${lesson.id}.pdf`;

    document.getElementById('contextModule').textContent = lesson.module;
    document.getElementById('contextTitle').textContent = lesson.title;
    document.getElementById('contextSubtitle').textContent = lesson.thaiSubtitle;

    const apis = lesson.keyApis.split(',').map(a => `<span class="api-badge">${escapeHtml(a.trim())}</span>`).join('');
    document.getElementById('contextBody').innerHTML = `
        ${lesson.explanationHtml}
        <div class="api-badges">${apis}</div>
        <div class="tip-box">💡 <strong>เคล็ดลับ:</strong> ${escapeHtml(lesson.tip)}</div>
    `;

    if (state.monacoEditor) {
        state.monacoEditor.setValue(lesson.sampleCode);
    }
    loadLessonRichTextDefaults(lesson);
    renderSidebar();
}

function selectQuiz(id) {
    const quiz = state.curriculum.quizzes.find(q => q.id === id);
    if (!quiz) return;
    state.activeItemId = id;
    state.originalCode = quiz.starterCode;
    state.currentPdfFilename = `itext-${quiz.id}.pdf`;

    document.getElementById('contextModule').textContent = `แบบทดสอบ • ${quiz.module}`;
    document.getElementById('contextTitle').textContent = quiz.question;
    document.getElementById('contextSubtitle').textContent = 'เลือกคำตอบที่ถูกต้อง หรือฝึกเขียนโค้ดปฏิบัติในช่องด้านล่าง';

    const selectedIdx = state.quizAnswers[quiz.id];
    const optionsHtml = quiz.options.map((opt, idx) => {
        let cls = 'quiz-option-btn';
        if (selectedIdx !== undefined) {
            if (idx === quiz.correctOptionIndex) cls += ' correct';
            else if (idx === selectedIdx) cls += ' wrong';
        }
        return `<button class="${cls}" data-opt-idx="${idx}">${String.fromCharCode(65 + idx)}. ${escapeHtml(opt)}</button>`;
    }).join('');

    const feedbackHtml = selectedIdx !== undefined
        ? `<div class="tip-box">${selectedIdx === quiz.correctOptionIndex ? '✅ ถูกต้อง!' : '❌ ยังไม่ถูกต้อง'} — ${escapeHtml(quiz.explanation)}</div>`
        : '';

    document.getElementById('contextBody').innerHTML = `
        <div class="quiz-options">${optionsHtml}</div>
        ${feedbackHtml}
        <div class="challenge-box">
            <div>
                <strong>🧪 ${escapeHtml(quiz.challengeTitle)}</strong>
                <div style="font-size:13px;color:var(--text-secondary);margin-top:2px;">${escapeHtml(quiz.challengePrompt)}</div>
            </div>
            <button id="loadStarterBtn" class="btn btn-secondary btn-sm">โหลดโค้ดโจทย์</button>
        </div>
    `;

    document.querySelectorAll('.quiz-option-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            state.quizAnswers[quiz.id] = parseInt(btn.dataset.optIdx, 10);
            selectQuiz(quiz.id);
        });
    });

    document.getElementById('loadStarterBtn')?.addEventListener('click', () => {
        switchEditorMode('code');
        if (state.monacoEditor) state.monacoEditor.setValue(quiz.starterCode);
    });

    switchEditorMode('code');
    if (state.monacoEditor) state.monacoEditor.setValue(quiz.starterCode);
    renderSidebar();
}

function selectSolution(id) {
    const sol = state.curriculum.solutions.find(s => s.id === id);
    if (!sol) return;
    state.activeItemId = id;
    state.originalCode = sol.solutionCode;
    state.currentPdfFilename = `itext-solution-${sol.id}.pdf`;

    document.getElementById('contextModule').textContent = `เฉลย • ${sol.module}`;
    document.getElementById('contextTitle').textContent = sol.title;
    document.getElementById('contextSubtitle').textContent = sol.keyTakeaways;

    document.getElementById('contextBody').innerHTML = `
        <p>${escapeHtml(sol.explanation)}</p>
        <div style="margin-top:8px;">
            <button id="runSolutionNowBtn" class="btn btn-primary btn-sm">▶ โหลดเข้า Editor และรันดูผลลัพธ์ทันที</button>
        </div>
    `;

    switchEditorMode('code');
    if (state.monacoEditor) state.monacoEditor.setValue(sol.solutionCode);

    document.getElementById('runSolutionNowBtn')?.addEventListener('click', () => {
        switchEditorMode('code');
        if (state.monacoEditor) state.monacoEditor.setValue(sol.solutionCode);
        runCodeMode();
    });

    renderSidebar();
}

// ==================== RICH TEXT PAYLOAD & DEFAULTS ====================
function loadLessonRichTextDefaults(lesson) {
    state.extraBlocks = [];
    try {
        const blocks = JSON.parse(lesson.defaultRichTextJson || '[]');
        state.quill.setText('');
        let insertIndex = 0;
        blocks.forEach(b => {
            if (b.type === 'div' || b.type === 'table') {
                state.extraBlocks.push(b);
            } else {
                (b.runs || []).forEach(r => {
                    const attrs = {};
                    if (r.bold) attrs.bold = true;
                    if (r.italic) attrs.italic = true;
                    if (r.underline) attrs.underline = true;
                    if (r.color) attrs.color = r.color;
                    if (r.background) attrs.background = r.background;
                    state.quill.insertText(insertIndex, r.text || '', attrs);
                    insertIndex += (r.text || '').length;
                });
                const lineAttrs = {};
                if (b.type === 'heading' && b.headingLevel) lineAttrs.header = b.headingLevel;
                if (b.align && b.align !== 'left') lineAttrs.align = b.align;
                state.quill.insertText(insertIndex, '\n', lineAttrs);
                insertIndex += 1;
            }
        });
    } catch {
        state.quill.setText(lesson.title + '\n' + lesson.thaiSubtitle);
    }
    renderExtraBlocksBar();
}

function renderExtraBlocksBar() {
    const bar = document.getElementById('extraBlocksBar');
    if (state.extraBlocks.length === 0) {
        bar.classList.add('hidden');
        bar.innerHTML = '';
        return;
    }
    bar.classList.remove('hidden');
    bar.innerHTML = '<span>องค์ประกอบที่แทรกเพิ่ม:</span>' + state.extraBlocks.map((b, idx) =>
        `<span class="extra-chip">${b.type === 'div' ? '📦 DIV Box' : '📊 Table'} <button data-rm="${idx}">×</button></span>`
    ).join('');
    bar.querySelectorAll('button[data-rm]').forEach(btn => {
        btn.addEventListener('click', () => {
            state.extraBlocks.splice(parseInt(btn.dataset.rm, 10), 1);
            renderExtraBlocksBar();
        });
    });
}

function buildRichTextPayload(customP12Base64 = null) {
    const delta = state.quill.getContents();
    const blocks = [];
    let currentRuns = [];

    const flushLine = (lineAttrs = {}) => {
        const type = lineAttrs.header ? 'heading' : (lineAttrs.list ? 'list' : 'paragraph');
        blocks.push({
            type,
            headingLevel: lineAttrs.header || null,
            align: lineAttrs.align || 'left',
            runs: currentRuns.length ? currentRuns : [{ text: ' ' }]
        });
        currentRuns = [];
    };

    for (const op of delta.ops) {
        if (typeof op.insert !== 'string') continue;
        const attrs = op.attributes || {};
        const parts = op.insert.split('\n');
        parts.forEach((part, idx) => {
            if (part.length > 0) {
                currentRuns.push({
                    text: part,
                    bold: !!attrs.bold,
                    italic: !!attrs.italic,
                    underline: !!attrs.underline,
                    color: attrs.color || null,
                    background: attrs.background || null
                });
            }
            if (idx < parts.length - 1) {
                flushLine(attrs);
            }
        });
    }
    if (currentRuns.length > 0) flushLine({});

    // Append inserted DIV / Table blocks
    state.extraBlocks.forEach(b => blocks.push(b));

    return {
        blocks,
        options: {
            headerText: document.getElementById('optHeader').value.trim() || null,
            footerText: document.getElementById('optFooter').value.trim() || null,
            showPageNumbers: document.getElementById('optPageNumbers').checked,
            watermarkText: document.getElementById('optWatermark').value.trim() || null,
            enableEncrypt: document.getElementById('optEncrypt').checked,
            userPassword: document.getElementById('optUserPassword').value || '1234',
            ownerPassword: 'admin' + (document.getElementById('optUserPassword').value || '1234'),
            enableSign: document.getElementById('optSign').checked,
            signReason: document.getElementById('optSignReason').value.trim() || null,
            signLocation: document.getElementById('optSignLocation').value.trim() || null,
            customP12Base64,
            customP12Password: document.getElementById('rtP12Pass').value || null
        }
    };
}

// ==================== EXECUTION ENGINE ====================
async function runActiveMode() {
    if (state.activeMode === 'richtext') {
        await runRichTextMode();
    } else if (state.activeMode === 'code') {
        await runCodeMode();
    } else if (state.activeMode === 'decrypt') {
        await runDecryptTool();
    }
}

async function runCodeMode() {
    if (!state.monacoEditor) return;
    setPreviewStatus('running', 'กำลัง Compile & รันโค้ด C# (iText 9.8.2)...');
    clearErrorConsole();

    const started = performance.now();
    try {
        const p12File = document.getElementById('codeP12File').files[0];
        const customP12Base64 = p12File ? await fileToBase64(p12File) : null;
        const customP12Password = document.getElementById('codeP12Pass').value || null;

        const res = await fetch('/api/pdf/run-code', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                code: state.monacoEditor.getValue(),
                customP12Base64,
                customP12Password
            })
        });

        await handlePdfResponse(res, started);
    } catch (err) {
        showErrorConsole(`เชื่อมต่อเซิร์ฟเวอร์ไม่สำเร็จ: ${err.message}`);
    }
}

async function runRichTextMode() {
    setPreviewStatus('running', 'กำลังสร้างไฟล์ PDF จาก Rich Text (iText 9.8.2)...');
    clearErrorConsole();

    const started = performance.now();
    try {
        const p12File = document.getElementById('rtP12File').files[0];
        const customP12Base64 = p12File ? await fileToBase64(p12File) : null;
        const payload = buildRichTextPayload(customP12Base64);

        const res = await fetch('/api/pdf/richtext', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        await handlePdfResponse(res, started);
    } catch (err) {
        showErrorConsole(`เกิดข้อผิดพลาด: ${err.message}`);
    }
}

async function runDecryptTool() {
    const file = document.getElementById('decryptPdfFile').files[0];
    const password = document.getElementById('decryptPassword').value;
    if (!file) {
        showErrorConsole('กรุณาเลือกไฟล์ PDF ที่ต้องการถอดรหัสก่อนครับ');
        return;
    }

    setPreviewStatus('running', 'กำลังถอดรหัส PDF...');
    clearErrorConsole();
    const started = performance.now();

    try {
        const pdfBase64 = await fileToBase64(file);
        const res = await fetch('/api/pdf/decrypt', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ pdfBase64, password })
        });
        state.currentPdfFilename = 'decrypted-' + file.name;
        await handlePdfResponse(res, started);
    } catch (err) {
        showErrorConsole(`เกิดข้อผิดพลาด: ${err.message}`);
    }
}

async function handlePdfResponse(res, startedMs) {
    const elapsed = Math.round(performance.now() - startedMs);
    if (!res.ok) {
        const errData = await res.json().catch(() => ({ message: `HTTP ${res.status}` }));
        const details = (errData.diagnostics || []).join('\n');
        showErrorConsole(`${errData.message}${details ? '\n\n' + details : ''}`);
        setPreviewStatus('error', `เกิดข้อผิดพลาด (${elapsed} ms)`);
        return;
    }

    const blob = await res.blob();
    if (state.currentPdfUrl) URL.revokeObjectURL(state.currentPdfUrl);
    state.currentPdfUrl = URL.createObjectURL(blob);

    const iframe = document.getElementById('pdfIframe');
    iframe.src = state.currentPdfUrl;
    iframe.classList.remove('hidden');
    document.getElementById('previewEmpty').classList.add('hidden');
    document.getElementById('downloadPdfBtn').disabled = false;
    document.getElementById('openPdfTabBtn').disabled = false;

    const kb = (blob.size / 1024).toFixed(1);
    setPreviewStatus('success', `สร้าง PDF สำเร็จ • ${kb} KB • ${elapsed} ms`);
}

function setPreviewStatus(status, text) {
    const dot = document.getElementById('pdfStatusDot');
    dot.className = `status-dot ${status}`;
    document.getElementById('pdfStatusText').textContent = text;
}

function showErrorConsole(msg) {
    const el = document.getElementById('errorConsole');
    el.textContent = msg;
    el.classList.remove('hidden');
}

function clearErrorConsole() {
    const el = document.getElementById('errorConsole');
    el.textContent = '';
    el.classList.add('hidden');
}

// ==================== UTILITIES ====================
function fileToBase64(file) {
    return new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.onload = () => {
            const result = reader.result;
            resolve(result.split(',')[1]);
        };
        reader.onerror = reject;
        reader.readAsDataURL(file);
    });
}

function groupBy(list, keyFn) {
    return list.reduce((acc, item) => {
        const k = keyFn(item);
        (acc[k] = acc[k] || []).push(item);
        return acc;
    }, {});
}

function escapeHtml(str) {
    return (str || '').replace(/[&<>"']/g, m => ({
        '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
    }[m]));
}
