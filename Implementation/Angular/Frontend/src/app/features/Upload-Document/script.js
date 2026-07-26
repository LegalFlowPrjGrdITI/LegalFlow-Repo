// ==================== Icons ====================
const ICONS = {
  pdf: `<svg width="20" height="20" viewBox="0 0 24 24" fill="none"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8l-6-6z" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round"/><path d="M14 2v6h6" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round"/></svg>`,
  doc: `<svg width="20" height="20" viewBox="0 0 24 24" fill="none"><path d="M14 2H6a2 2 0 00-2 2v16a2 2 0 002 2h12a2 2 0 002-2V8l-6-6z" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round"/><path d="M14 2v6h6" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round"/></svg>`,
  eye: `<svg width="15" height="15" viewBox="0 0 24 24" fill="none"><path d="M1 12s4-7 11-7 11 7 11 7-4 7-11 7-11-7-11-7z" stroke="currentColor" stroke-width="1.6"/><circle cx="12" cy="12" r="3" stroke="currentColor" stroke-width="1.6"/></svg>`,
  trash: `<svg width="15" height="15" viewBox="0 0 24 24" fill="none"><path d="M4 7h16M9 7V4h6v3M6 7l1 13a2 2 0 002 2h6a2 2 0 002-2l1-13" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/></svg>`,
  pause: `<svg width="15" height="15" viewBox="0 0 24 24" fill="none"><path d="M8 5v14M16 5v14" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/></svg>`,
  close: `<svg width="15" height="15" viewBox="0 0 24 24" fill="none"><path d="M6 6l12 12M18 6L6 18" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/></svg>`,
  download: `<svg width="15" height="15" viewBox="0 0 24 24" fill="none"><path d="M12 3v12M7 10l5 5 5-5" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round"/><path d="M5 21h14" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/></svg>`
};

// ==================== Demo data (matches the mock) ====================
let cardIdSeq = 1;
const filesState = [
  {
    id: cardIdSeq++,
    name: "عقد_الشراء_محمد_أحمد.pdf",
    size: "2.3 MB",
    type: "pdf",
    status: "ready", // ready | uploading
    progress: 85,
    title: "عقد الشراء - محمد أحمد",
    description: "",
    category: "عقد",
    relatedCase: "قضية محمد أحمد",
    tags: ["عقد", "شراء"],
    confidentiality: "عام"
  },
  {
    id: cardIdSeq++,
    name: "مذكرة_دفاع_شاملة.docx",
    size: "1.8 MB",
    type: "doc",
    status: "uploading",
    progress: 45,
    title: "مذكرة دفاع شاملة",
    description: "مذكرة دفاع شاملة تتضمن جميع الحجج القانونية",
    category: "مذكرة",
    relatedCase: "قضية فاطمة علي",
    tags: ["مذكرة", "دفاع"],
    confidentiality: "سري"
  }
];

const uploadedFiles = [
  { name: "صورة_الهوية_الوطنية.jpg", size: "3.2 MB", time: "منذ دقيقتين" }
];

const CATEGORY_OPTIONS = ["عقد", "مذكرة", "تقرير", "مراسلة", "أخرى"];
const CASE_OPTIONS = ["قضية محمد أحمد", "قضية فاطمة علي", "قضية سالم خالد", "بدون قضية"];
const CONF_OPTIONS = ["عام", "سري", "سري للغاية"];

// ==================== Rendering ====================
const filesGrid = document.getElementById('filesGrid');
const uploadedList = document.getElementById('uploadedList');

function optionsHTML(options, selected) {
  return options.map(o => `<option value="${o}" ${o === selected ? 'selected' : ''}>${o}</option>`).join('');
}

function renderCard(file) {
  const isReady = file.status === 'ready';
  const badge = isReady
    ? `<span class="badge badge-ready">جاهز للرفع</span>`
    : `<span class="badge badge-progress">جاري الرفع</span>`;
  const progressLabel = isReady ? 'معالجة الملف' : 'رفع الملف';

  return `
  <div class="file-card ${isReady ? 'ready' : ''}" data-id="${file.id}">
    <div class="file-card-top">
      <div class="file-icon ${file.type}">${ICONS[file.type]}</div>
      <div class="file-meta">
        <p class="file-name" title="${file.name}">${file.name}</p>
        <div class="file-size-row">
          <span class="file-size">${file.size}</span>
          ${badge}
        </div>
      </div>
      <div class="file-card-actions">
        ${isReady
          ? `<button class="icon-btn" data-action="preview" title="معاينة">${ICONS.eye}</button>
             <button class="icon-btn danger" data-action="delete" title="حذف">${ICONS.trash}</button>`
          : `<button class="icon-btn" data-action="pause" title="إيقاف مؤقت">${ICONS.pause}</button>
             <button class="icon-btn danger" data-action="cancel" title="إلغاء">${ICONS.close}</button>`
        }
      </div>
    </div>

    <div class="progress-row">
      <div class="progress-label-row">
        <span>${progressLabel}</span>
        <span>${file.progress}%</span>
      </div>
      <div class="progress-track">
        <div class="progress-fill" style="width:${file.progress}%"></div>
      </div>
    </div>

    <div class="field">
      <label>عنوان المستند</label>
      <input type="text" data-field="title" value="${file.title}">
    </div>

    <div class="field">
      <label>الوصف</label>
      <textarea data-field="description" placeholder="أدخل وصف المستند">${file.description}</textarea>
    </div>

    <div class="field-row">
      <div class="field">
        <label>التصنيف</label>
        <select data-field="category">${optionsHTML(CATEGORY_OPTIONS, file.category)}</select>
      </div>
      <div class="field">
        <label>القضية المرتبطة</label>
        <select data-field="relatedCase">${optionsHTML(CASE_OPTIONS, file.relatedCase)}</select>
      </div>
    </div>

    <div class="field-row">
      <div class="field">
        <label>العلامات</label>
        <div class="tags-box" data-field="tagsBox">
          ${file.tags.map(t => `<span class="tag-chip">${t}<button data-tag="${t}">&times;</button></span>`).join('')}
        </div>
      </div>
      <div class="field">
        <label>مستوى السرية</label>
        <select data-field="confidentiality">${optionsHTML(CONF_OPTIONS, file.confidentiality)}</select>
      </div>
    </div>
  </div>`;
}

function renderAll() {
  filesGrid.innerHTML = filesState.map(renderCard).join('');
}

function renderUploaded() {
  uploadedList.innerHTML = uploadedFiles.map(f => `
    <div class="uploaded-item">
      <div class="uploaded-icon">${ICONS.pdf}</div>
      <div class="uploaded-meta">
        <p class="uploaded-name">${f.name}</p>
        <div class="uploaded-sub">
          <span>${f.size}</span>
          <span class="badge badge-ready">مرفوع بنجاح</span>
          <span>${f.time}</span>
        </div>
      </div>
      <div class="uploaded-actions">
        <button class="icon-btn" title="تنزيل">${ICONS.download}</button>
        <button class="icon-btn" title="معاينة">${ICONS.eye}</button>
      </div>
    </div>
  `).join('');
}

renderAll();
renderUploaded();

// ==================== Card interactions (delegated) ====================
filesGrid.addEventListener('click', (e) => {
  const card = e.target.closest('.file-card');
  if (!card) return;
  const id = Number(card.dataset.id);
  const file = filesState.find(f => f.id === id);

  const actionBtn = e.target.closest('[data-action]');
  if (actionBtn) {
    const action = actionBtn.dataset.action;
    if (action === 'delete' || action === 'cancel') {
      filesState.splice(filesState.findIndex(f => f.id === id), 1);
      renderAll();
    }
    if (action === 'pause') {
      file.status = 'paused';
      renderAll();
    }
    return;
  }

  const tagBtn = e.target.closest('[data-tag]');
  if (tagBtn) {
    const tag = tagBtn.dataset.tag;
    file.tags = file.tags.filter(t => t !== tag);
    renderAll();
  }
});

filesGrid.addEventListener('input', (e) => {
  const card = e.target.closest('.file-card');
  if (!card) return;
  const id = Number(card.dataset.id);
  const file = filesState.find(f => f.id === id);
  const field = e.target.dataset.field;
  if (field && file) file[field] = e.target.value;
});

// ==================== Dropzone & file input ====================
const dropzone = document.getElementById('dropzone');
const fileInput = document.getElementById('fileInput');
const browseBtn = document.getElementById('browseBtn');
const addMultipleBtn = document.getElementById('addMultipleBtn');
const addMoreBtn = document.getElementById('addMoreBtn');

function openPicker() { fileInput.click(); }
browseBtn.addEventListener('click', openPicker);
addMultipleBtn.addEventListener('click', openPicker);
addMoreBtn.addEventListener('click', openPicker);
dropzone.addEventListener('click', (e) => {
  if (e.target === dropzone || e.target.closest('.dropzone-title, .dropzone-icon, .dropzone-sub')) openPicker();
});

['dragenter', 'dragover'].forEach(evt =>
  dropzone.addEventListener(evt, (e) => { e.preventDefault(); dropzone.classList.add('dragover'); })
);
['dragleave', 'drop'].forEach(evt =>
  dropzone.addEventListener(evt, (e) => { e.preventDefault(); dropzone.classList.remove('dragover'); })
);
dropzone.addEventListener('drop', (e) => handleFiles(e.dataTransfer.files));
fileInput.addEventListener('change', (e) => handleFiles(e.target.files));

function extType(name) {
  const ext = name.split('.').pop().toLowerCase();
  return ext === 'pdf' ? 'pdf' : 'doc';
}
function humanSize(bytes) {
  if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(0) + ' KB';
  return (bytes / (1024 * 1024)).toFixed(1) + ' MB';
}

function handleFiles(fileList) {
  Array.from(fileList).forEach(f => {
    if (f.size > 50 * 1024 * 1024) {
      showError(f.name);
      return;
    }
    const newFile = {
      id: cardIdSeq++,
      name: f.name,
      size: humanSize(f.size),
      type: extType(f.name),
      status: 'uploading',
      progress: 0,
      title: f.name.replace(/\.[^/.]+$/, ''),
      description: '',
      category: CATEGORY_OPTIONS[0],
      relatedCase: CASE_OPTIONS[CASE_OPTIONS.length - 1],
      tags: [],
      confidentiality: 'عام'
    };
    filesState.push(newFile);
    renderAll();
    simulateProgress(newFile.id);
  });
  fileInput.value = '';
}

function simulateProgress(id) {
  const interval = setInterval(() => {
    const file = filesState.find(f => f.id === id);
    if (!file) { clearInterval(interval); return; }
    file.progress = Math.min(100, file.progress + Math.round(Math.random() * 15) + 5);
    if (file.progress >= 100) {
      file.status = 'ready';
      clearInterval(interval);
    }
    renderAll();
  }, 500);
}

// ==================== Error banner ====================
const errorBanner = document.getElementById('errorBanner');
const errorDetail = errorBanner.querySelector('.error-detail');
document.getElementById('errorClose').addEventListener('click', () => errorBanner.classList.remove('show'));
document.getElementById('retryBtn').addEventListener('click', () => {
  errorBanner.classList.remove('show');
  openPicker();
});

function showError(fileName) {
  errorDetail.textContent = `حجم الملف "${fileName}" يتجاوز الحد المسموح (50 MB) - فشل في رفع الملف`;
  errorBanner.classList.add('show');
}

// ==================== Footer actions ====================
document.getElementById('uploadAllBtn').addEventListener('click', () => {
  filesState.forEach(f => {
    if (f.status !== 'ready') simulateProgress(f.id);
  });
});
document.getElementById('cancelBtn').addEventListener('click', () => {
  if (confirm('هل تريد إلغاء عملية رفع المستندات؟')) {
    filesState.length = 0;
    renderAll();
  }
});
