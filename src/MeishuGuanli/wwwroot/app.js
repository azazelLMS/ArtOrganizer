(() => {
  'use strict';

  // ---------------- Inline SVG Icon Library (Zero Emojis, 100% Offline) ----------------
  const ICONS = {
    chevronRight: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M6 3.5L10.5 8 6 12.5"/></svg>',
    chevronDown: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3.5 6L8 10.5 12.5 6"/></svg>',
    layers: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M8 2L14 5.5 8 9 2 5.5 8 2z"/><path d="M2 8.75L8 12.25 14 8.75"/><path d="M2 11.75L8 15.25 14 11.75"/></svg>',
    folder: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2 4.5a1 1 0 0 1 1-1h3.2l1.3 1.5H13a1 1 0 0 1 1 1v6.5a1 1 0 0 1-1 1H3a1 1 0 0 1-1-1v-8z"/></svg>',
    doc: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M4 2.25h5.5L13 5.75v8a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1v-10.5a1 1 0 0 1 1-1z"/><path d="M9.5 2.25v3.5H13M5.5 8.5h5M5.5 11.25h3.5"/></svg>',
    image: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="2" y="2.5" width="12" height="11" rx="1.5"/><circle cx="5.75" cy="6" r="1.1"/><path d="M14 10.5l-3.25-3.25L4.5 13.5"/></svg>',
    film: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="2" y="3" width="12" height="10" rx="1.5"/><path d="M5 3v10M11 3v10M2 6.5h3M11 6.5h3M2 9.5h3M11 9.5h3"/></svg>',
    file: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M4 2.25h5.5L13 5.75v8a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1v-10.5a1 1 0 0 1 1-1z"/><path d="M9.5 2.25v3.5H13"/></svg>',
    locate: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="8" cy="8" r="4.5"/><path d="M8 1.5v2M8 12.5v2M1.5 8h2M12.5 8h2"/><circle cx="8" cy="8" r="1.2" fill="currentColor" stroke="none"/></svg>',
    external: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M9.5 2.5h4v4M13.5 2.5L7.5 8.5M12 9.5v3a1 1 0 0 1-1 1H3.5a1 1 0 0 1-1-1V5a1 1 0 0 1 1-1h3"/></svg>',
    expand: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2.5 6V2.5H6M10 2.5h3.5V6M13.5 10v3.5H10M6 13.5H2.5V10"/></svg>',
    broken: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.65" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M6.5 9.5l3-3M9.5 3.5l1.25-1.25a2.12 2.12 0 0 1 3 3L12.5 6.5M6.5 12.5l-1.25 1.25a2.12 2.12 0 0 1-3-3L3.5 9.5M3 3l10 10"/></svg>',
    copy: '<svg class="ico" width="14" height="14" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><rect x="5.5" y="5.5" width="8" height="8" rx="1.25"/><path d="M10.5 5.5V3.75A1.25 1.25 0 0 0 9.25 2.5h-5.5A1.25 1.25 0 0 0 2.5 3.75v5.5a1.25 1.25 0 0 0 1.25 1.25H5.5"/></svg>',
    check: '<svg class="ico" width="14" height="14" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3.25 8.5l3 3 6.5-7"/></svg>',
    pause: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" aria-hidden="true"><path d="M5.5 3.25v9.5M10.5 3.25v9.5"/></svg>',
    play: '<svg class="ico" width="12" height="12" viewBox="0 0 16 16" fill="currentColor" aria-hidden="true"><path d="M4.5 3.2a.75.75 0 0 1 1.13-.65l7.4 4.8a.75.75 0 0 1 0 1.3l-7.4 4.8A.75.75 0 0 1 4.5 12.8V3.2z"/></svg>',
    winMaximize: '<svg class="win-ico" width="10" height="10" viewBox="0 0 10 10" fill="none" stroke="currentColor" stroke-width="1" aria-hidden="true"><rect x="0.5" y="0.5" width="9" height="9" /></svg>',
    winRestore: '<svg class="win-ico" width="10" height="10" viewBox="0 0 10 10" fill="none" stroke="currentColor" stroke-width="1" aria-hidden="true"><rect x="0.5" y="2.5" width="7" height="7" /><path d="M2.5 2.5V0.5H9.5V7.5H7.5" /></svg>'
  };

  // ---------------- RPC Bridge (WebView2 postMessage OR Fallback HTTP) ----------------
  const isWebView2 = !!(window.chrome && window.chrome.webview);
  const pendingRpc = new Map();
  let rpcSeq = 1;

  if (isWebView2) {
    window.chrome.webview.addEventListener('message', (ev) => {
      const msg = typeof ev.data === 'string' ? JSON.parse(ev.data) : ev.data;
      if (msg && msg.event === 'libraryUpdated') {
        handleLibraryPushUpdate(msg.snapshot);
        return;
      }
      if (msg && msg.event === 'windowStateChanged') {
        syncWindowMaximizedState(Boolean(msg.isMaximized));
        return;
      }
      if (msg && msg.id && pendingRpc.has(msg.id)) {
        const { resolve, reject } = pendingRpc.get(msg.id);
        pendingRpc.delete(msg.id);
        if (msg.ok) resolve(msg.result);
        else reject(new Error(msg.error || 'RPC error'));
      }
    });
  }

  function rpc(method, params = {}) {
    const id = 'rpc_' + (rpcSeq++);
    if (isWebView2) {
      return new Promise((resolve, reject) => {
        pendingRpc.set(id, { resolve, reject });
        window.chrome.webview.postMessage({ id, method, params });
      });
    }
    return fetch('/api/rpc', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ id, method, params })
    })
      .then((r) => r.json())
      .then((msg) => {
        if (!msg.ok) throw new Error(msg.error || 'RPC error');
        return msg.result;
      });
  }

  // ---------------- Local UX Preferences ----------------
  const DENSITY_PRESETS = {
    compact:  { minWidth: 148, thumbHeight: 112, cardHeight: 168, gap: 10 },
    standard: { minWidth: 188, thumbHeight: 146, cardHeight: 204, gap: 12 },
    large:    { minWidth: 248, thumbHeight: 196, cardHeight: 256, gap: 14 }
  };

  function readLocalPref(key, fallback) {
    try {
      const val = window.localStorage.getItem(key);
      return val || fallback;
    } catch {
      return fallback;
    }
  }

  function readBoolLocalPref(key, fallback) {
    try {
      const val = window.localStorage.getItem(key);
      if (val === null) return fallback;
      return val === 'true';
    } catch {
      return fallback;
    }
  }

  function writeLocalPref(key, val) {
    try {
      window.localStorage.setItem(key, val);
    } catch {
      // Ignore storage restrictions
    }
  }

  // ---------------- Application State ----------------
  const state = {
    settings: null,
    snapshot: null,
    assetsById: new Map(),
    projectsByName: new Map(),

    selectedProject: '__root__', // '__root__' or projectName
    selectedSubfolder: '',       // '' or subfolder relPath
    viewMode: 'doc',             // 'doc' | 'gallery'
    searchQuery: '',
    filterType: 'all',           // 'all'|'PNG'|'GIF'|'WEBP'|'animated'|'JPG'|'documented'
    sortBy: 'name',
    groupByFolder: false,
    cardDensity: DENSITY_PRESETS[readLocalPref('meishu_density', 'standard')] ? readLocalPref('meishu_density', 'standard') : 'standard',
    galleryBg: ['default', 'checker', 'deep-blue', 'light'].includes(readLocalPref('meishu_gbg', 'default')) ? readLocalPref('meishu_gbg', 'default') : 'default',
    expandedProjects: new Set(),

    filteredAssets: [],
    virtualRows: [],
    selectedAssetId: null,

    // Collapsible preview panel state
    previewCollapsed: true,
    previewPanelWidth: 420,
    isMaximized: false,

    // Preview viewer state
    zoomMode: 'fit',             // 'fit' | number
    panX: 0,
    panY: 0,
    bgMode: 'deep-blue',
    showPixelGrid: false,
    physicalDprAlign: true,
    animNonce: 0,
    animPaused: false,
    animManualPaused: false,
    ctrlHoldingPause: false,
    animFrozenCanvas: null,
    animFrozenUrl: null,
    smartKeyEnabled: readBoolLocalPref('smartKeyEnabled', true),
    smartKeyTolerance: ['soft', 'medium', 'strong'].includes(readLocalPref('smartKeyTolerance', 'medium'))
      ? readLocalPref('smartKeyTolerance', 'medium')
      : 'medium',
    smartKeyStatus: null,        // { kind: 'solid'|'transparent'|'scene'|'animated'|'off', hex?, rgb? }
    selectedAssetTicks: 0,
    lightboxOpen: false,
    lbZoomMode: 'fit',
    lbPanX: 0,
    lbPanY: 0,

    // Context menu & doc cache
    ctxTarget: null,
    docCacheVersion: -1,
    docCacheKey: ''
  };

  // ---------------- DOM Refs ----------------
  const $ = (id) => document.getElementById(id);
  const el = {
    topbar: $('topbar'),
    windowControls: $('windowControls'),
    winMinBtn: $('winMinBtn'),
    winMaxBtn: $('winMaxBtn'),
    winCloseBtn: $('winCloseBtn'),
    windowResizeHandles: $('windowResizeHandles'),
    librarySelect: $('librarySelect'),
    addLibraryBtn: $('addLibraryBtn'),
    removeLibraryBtn: $('removeLibraryBtn'),
    searchInput: $('searchInput'),
    searchKbdHint: $('searchKbdHint'),
    clearSearchBtn: $('clearSearchBtn'),
    filterPills: $('filterPills'),
    showHiddenLabel: $('showHiddenLabel'),
    showHiddenToggle: $('showHiddenToggle'),
    refreshBtn: $('refreshBtn'),
    statusBadge: $('statusBadge'),
    togglePreviewBtn: $('togglePreviewBtn'),
    sidebarStats: $('sidebarStats'),
    projectTree: $('projectTree'),

    currentViewTitle: $('currentViewTitle'),
    currentViewMeta: $('currentViewMeta'),
    currentViewSubtitle: $('currentViewSubtitle'),
    subfolderBreadcrumb: $('subfolderBreadcrumb'),
    subfolderBreadcrumbText: $('subfolderBreadcrumbText'),
    clearSubfolderBtn: $('clearSubfolderBtn'),
    viewModeSwitch: $('viewModeSwitch'),
    galleryControls: $('galleryControls'),
    sortSelect: $('sortSelect'),
    groupByFolderToggle: $('groupByFolderToggle'),
    densitySwitch: $('densitySwitch'),
    galleryBgSwatches: $('galleryBgSwatches'),

    docView: $('docView'),
    docSummaryBar: $('docSummaryBar'),
    docContent: $('docContent'),

    galleryView: $('galleryView'),
    gallerySummaryBanner: $('gallerySummaryBanner'),
    galleryScrollContainer: $('galleryScrollContainer'),
    galleryVirtualSpacer: $('galleryVirtualSpacer'),
    galleryVirtualLayer: $('galleryVirtualLayer'),
    galleryEmptyState: $('galleryEmptyState'),

    rightSplitter: $('rightSplitter'),
    previewPane: $('previewPane'),
    previewEmpty: $('previewEmpty'),
    closeEmptyPreviewBtn: $('closeEmptyPreviewBtn'),
    previewContent: $('previewContent'),
    prevAssetBtn: $('prevAssetBtn'),
    nextAssetBtn: $('nextAssetBtn'),
    previewIndexCounter: $('previewIndexCounter'),
    previewHeaderTitle: $('previewHeaderTitle'),
    closePreviewBtn: $('closePreviewBtn'),
    zoomButtons: $('zoomButtons'),
    dprAlignBtn: $('dprAlignBtn'),
    pixelGridBtn: $('pixelGridBtn'),
    pauseAnimBtn: $('pauseAnimBtn'),
    resetAnimBtn: $('resetAnimBtn'),
    lightboxBtn: $('lightboxBtn'),
    bgButtons: $('bgButtons'),
    smartKeyBtn: $('smartKeyBtn'),
    smartKeyTolButtons: $('smartKeyTolButtons'),
    smartKeyStatusBadge: $('smartKeyStatusBadge'),
    animPausedBadge: $('animPausedBadge'),
    zoomReadout: $('zoomReadout'),
    previewStage: $('previewStage'),
    previewTransform: $('previewTransform'),
    previewImage: $('previewImage'),
    pixelGridOverlay: $('pixelGridOverlay'),

    actLocateBtn: $('actLocateBtn'),
    actOpenFolderBtn: $('actOpenFolderBtn'),
    actOpenDefaultBtn: $('actOpenDefaultBtn'),
    actCopyPathBtn: $('actCopyPathBtn'),
    copyBtnIcon: $('copyBtnIcon'),
    copyBtnText: $('copyBtnText'),
    actCopyMenuBtn: $('actCopyMenuBtn'),
    copyMenu: $('copyMenu'),

    metaFileName: $('metaFileName'),
    metaDocDesc: $('metaDocDesc'),
    metaDocDescText: $('metaDocDescText'),
    metaDecodeError: $('metaDecodeError'),
    metaDimensions: $('metaDimensions'),
    metaFormat: $('metaFormat'),
    metaSize: $('metaSize'),
    metaMtime: $('metaMtime'),
    metaProject: $('metaProject'),
    metaAbsPath: $('metaAbsPath'),

    lightbox: $('lightbox'),
    lbTitle: $('lbTitle'),
    lbMeta: $('lbMeta'),
    lbIndexCounter: $('lbIndexCounter'),
    lbPrevBtn: $('lbPrevBtn'),
    lbNextBtn: $('lbNextBtn'),
    lbZoomButtons: $('lbZoomButtons'),
    lbDprAlignBtn: $('lbDprAlignBtn'),
    lbPixelGridBtn: $('lbPixelGridBtn'),
    lbBgButtons: $('lbBgButtons'),
    lbSmartKeyBtn: $('lbSmartKeyBtn'),
    lbSmartKeyTolButtons: $('lbSmartKeyTolButtons'),
    lbPauseAnimBtn: $('lbPauseAnimBtn'),
    lbResetAnimBtn: $('lbResetAnimBtn'),
    lbZoomReadout: $('lbZoomReadout'),
    lbLocateBtn: $('lbLocateBtn'),
    lbCloseBtn: $('lbCloseBtn'),
    lbStage: $('lbStage'),
    lbTransform: $('lbTransform'),
    lbImage: $('lbImage'),
    lbPixelGrid: $('lbPixelGrid'),
    lbFooter: $('lbFooter'),
    lbSmartKeyStatusBadge: $('lbSmartKeyStatusBadge'),
    lbAnimPausedBadge: $('lbAnimPausedBadge'),
    lbFooterDescWrap: $('lbFooterDescWrap'),
    lbFooterDesc: $('lbFooterDesc'),

    hoverPreview: $('hoverPreview'),
    hoverPreviewImg: $('hoverPreviewImg'),
    hoverPreviewCaption: $('hoverPreviewCaption'),
    contextMenu: $('contextMenu'),
    toast: $('toast')
  };

  // ---------------- Utilities ----------------
  let toastTimer = null;
  function showToast(msg) {
    el.toast.textContent = msg;
    el.toast.classList.remove('hidden');
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => el.toast.classList.add('hidden'), 2400);
  }

  function formatBytes(bytes) {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
  }

  function escapeHtml(str) {
    return String(str || '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  }

  function truncateMiddle(str, maxLen) {
    const s = String(str || '');
    if (s.length <= maxLen || maxLen < 8) return s;
    const lastSlash = s.lastIndexOf('/');
    if (lastSlash > 0) {
      const tail = s.slice(lastSlash);
      if (tail.length + 4 < maxLen) {
        const headLen = maxLen - tail.length - 1;
        return s.slice(0, headLen) + '…' + tail;
      }
    }
    const keepEnd = Math.min(Math.floor(maxLen * 0.55), s.length - 2);
    const keepStart = Math.max(2, maxLen - keepEnd - 1);
    return s.slice(0, keepStart) + '…' + s.slice(s.length - keepEnd);
  }

  function assetRawUrl(asset, nonce = 0) {
    return `/asset/raw?id=${encodeURIComponent(asset.id)}&v=${asset.lastWriteTicks}${nonce ? '&r=' + nonce : ''}`;
  }

  function assetThumbUrl(asset) {
    return `/asset/thumb?id=${encodeURIComponent(asset.id)}&v=${asset.lastWriteTicks}`;
  }

  const SUBPATH_EXTRA_HEIGHT = 18;

  function shouldShowCardSubpath() {
    if (state.selectedProject === '__root__') return true;
    return state.filteredAssets.some((a) => a.subfolder && a.subfolder !== state.selectedSubfolder);
  }

  function getCardSubpathLabel(asset) {
    if (state.selectedProject === '__root__') {
      return asset.subfolder ? `${asset.projectName} / ${asset.subfolder}` : asset.projectName;
    }
    return asset.subfolder || '(项目根目录)';
  }

  function getDensityMetrics(withSubpath = false) {
    const p = DENSITY_PRESETS[state.cardDensity] || DENSITY_PRESETS.standard;
    const cardHeight = p.cardHeight + (withSubpath ? SUBPATH_EXTRA_HEIGHT : 0);
    return {
      minWidth: p.minWidth,
      thumbHeight: p.thumbHeight,
      cardHeight,
      gap: p.gap,
      rowHeight: cardHeight + p.gap
    };
  }

  function applyLocalGalleryPrefs() {
    const showSubpath = shouldShowCardSubpath();
    const m = getDensityMetrics(showSubpath);
    el.galleryView.style.setProperty('--card-height', `${m.cardHeight}px`);
    el.galleryView.style.setProperty('--card-thumb-height', `${m.thumbHeight}px`);
    el.galleryView.style.setProperty('--card-gap', `${m.gap}px`);
    el.galleryView.dataset.gbg = state.galleryBg;

    for (const btn of el.densitySwitch.querySelectorAll('.seg-btn')) {
      btn.classList.toggle('active', btn.dataset.density === state.cardDensity);
    }
    for (const btn of el.galleryBgSwatches.querySelectorAll('.swatch-btn')) {
      btn.classList.toggle('active', btn.dataset.gbg === state.galleryBg);
    }
  }

  // ---------------- Collapsible Preview Panel ----------------
  function clampPreviewWidth(width) {
    if (window.innerWidth <= 1120) {
      const cap = Math.max(276, Math.min(330, Math.round(window.innerWidth * 0.33)));
      return Math.round(Math.max(276, Math.min(cap, width)));
    }
    const sidebarW = window.innerWidth <= 1180 ? 216 : 252;
    const maxAllowed = Math.max(280, Math.min(860, window.innerWidth - sidebarW - 440));
    return Math.round(Math.max(280, Math.min(maxAllowed, width)));
  }

  function setPreviewCollapsed(collapsed, { skipLayout = false } = {}) {
    state.previewCollapsed = !!collapsed;
    el.previewPane.classList.toggle('preview-collapsed', state.previewCollapsed);
    el.rightSplitter.classList.toggle('preview-collapsed', state.previewCollapsed);
    el.togglePreviewBtn.classList.toggle('active', !state.previewCollapsed);

    if (!state.previewCollapsed) {
      el.previewPane.style.width = `${clampPreviewWidth(state.previewPanelWidth)}px`;
    }

    if (!skipLayout) {
      if (state.viewMode === 'gallery') renderGallery(true);
      if (!state.previewCollapsed && state.selectedAssetId) {
        requestAnimationFrame(() => applyPreviewTransform(false));
      }
    }
  }

  // ---------------- State Hydration ----------------
  function applySnapshot(snapshot, preserveSelection = true) {
    state.snapshot = snapshot;
    state.assetsById.clear();
    state.projectsByName.clear();

    for (const a of snapshot.assets || []) {
      state.assetsById.set(a.id, a);
    }
    for (const p of snapshot.projects || []) {
      state.projectsByName.set(p.name, p);
    }

    el.statusBadge.textContent = `${snapshot.totalImages} 图 · ${snapshot.totalAnimated} 动图 · ${snapshot.scanElapsedMs}ms`;
    el.sidebarStats.textContent = `${(snapshot.projects || []).length} 项目`;

    if (!preserveSelection || (state.selectedProject !== '__root__' && !state.projectsByName.has(state.selectedProject))) {
      state.selectedProject = '__root__';
      state.selectedSubfolder = '';
    }

    renderProjectTree();
    rebuildFilteredAssets();
    updateCenterHeader();

    if (state.viewMode === 'doc') {
      loadAndRenderDocument(true);
    } else {
      renderGallery(true);
    }

    if (state.selectedAssetId && state.assetsById.has(state.selectedAssetId)) {
      const updatedAsset = state.assetsById.get(state.selectedAssetId);
      renderPreviewMetadata(updatedAsset);
      updateNavigationCounters();
      if (updatedAsset.lastWriteTicks !== state.selectedAssetTicks) {
        state.selectedAssetTicks = updatedAsset.lastWriteTicks;
        resetAnimPauseState();
        syncAnimPauseUi();
        applyAssetDisplay(updatedAsset, { forceReload: true });
      }
    } else if (state.selectedAssetId) {
      clearPreview();
    }
  }

  function applySettings(settings) {
    state.settings = settings;
    el.showHiddenToggle.checked = !!settings.showHiddenDirectories;
    el.showHiddenLabel.classList.toggle('active', !!settings.showHiddenDirectories);

    el.librarySelect.innerHTML = '';
    for (const lib of settings.libraries || []) {
      const opt = document.createElement('option');
      opt.value = lib;
      opt.textContent = lib;
      if (lib.toLowerCase() === (settings.activeLibraryPath || '').toLowerCase()) {
        opt.selected = true;
      }
      el.librarySelect.appendChild(opt);
    }
    el.removeLibraryBtn.classList.toggle('hidden', (settings.libraries || []).length <= 1);

    if (settings.previewPanelWidth) {
      state.previewPanelWidth = Math.max(280, Math.min(860, Number(settings.previewPanelWidth) || 420));
      if (!state.previewCollapsed) {
        el.previewPane.style.width = `${clampPreviewWidth(state.previewPanelWidth)}px`;
      }
    }
    state.bgMode = settings.previewBackground || 'deep-blue';
    state.showPixelGrid = !!settings.showPixelGrid;
    state.physicalDprAlign = settings.physicalDprAlign !== false;
    syncPreviewPrefButtons();
  }

  function handleLibraryPushUpdate(snapshot) {
    const scrollTopDoc = el.docView.scrollTop;
    const scrollTopGallery = el.galleryScrollContainer.scrollTop;
    applySnapshot(snapshot, true);
    el.docView.scrollTop = scrollTopDoc;
    el.galleryScrollContainer.scrollTop = scrollTopGallery;
    showToast(`已自动增量刷新（${snapshot.totalImages} 张图）`);
  }

  // ---------------- Sidebar Project Tree ----------------
  function renderProjectTree() {
    const snap = state.snapshot;
    if (!snap) return;
    const frag = document.createDocumentFragment();

    // Root overview node
    const rootNode = document.createElement('div');
    rootNode.className = 'tree-node';
    const rootRow = document.createElement('div');
    rootRow.className = 'tree-row' + (state.selectedProject === '__root__' ? ' active' : '');
    rootRow.innerHTML = `
      <span class="tree-caret-slot root-icon">${ICONS.layers}</span>
      <div class="tree-main">
        <div class="tree-top">
          <span class="tree-name">根目录总览</span>
          ${snap.hasRootDoc ? '<span class="tree-micro doc">总索引</span>' : ''}
          <span class="tree-count">${snap.totalImages}</span>
        </div>
        <div class="tree-desc" title="${escapeHtml(snap.rootPath)}">${escapeHtml(snap.rootPath)}</div>
      </div>
    `;
    rootRow.addEventListener('click', () => selectProject('__root__', ''));
    rootRow.addEventListener('contextmenu', (e) => openContextMenu(e, { project: '__root__', subfolder: '', absPath: snap.rootPath }));
    rootNode.appendChild(rootRow);
    frag.appendChild(rootNode);

    // Project nodes
    for (const proj of snap.projects || []) {
      const node = document.createElement('div');
      node.className = 'tree-node';

      const isSelected = state.selectedProject === proj.name && !state.selectedSubfolder;
      const hasSubs = (proj.subfolders || []).length > 0;
      const isExpanded = state.expandedProjects.has(proj.name);

      const row = document.createElement('div');
      row.className = 'tree-row' + (isSelected ? ' active' : '');

      const caret = document.createElement('span');
      caret.className = 'tree-caret-slot' + (hasSubs ? ' clickable' : '');
      if (hasSubs) {
        caret.innerHTML = isExpanded ? ICONS.chevronDown : ICONS.chevronRight;
        caret.title = isExpanded ? '收起子目录' : '展开子目录';
        caret.addEventListener('click', (e) => {
          e.stopPropagation();
          if (state.expandedProjects.has(proj.name)) state.expandedProjects.delete(proj.name);
          else state.expandedProjects.add(proj.name);
          renderProjectTree();
        });
      }

      const main = document.createElement('div');
      main.className = 'tree-main';
      const badgeHtml = proj.isHiddenOrIgnored
        ? '<span class="tree-micro hidden-tag">隐藏</span>'
        : proj.hasDoc
          ? '<span class="tree-micro doc">说明</span>'
          : '<span class="tree-micro auto">索引</span>';

      main.innerHTML = `
        <div class="tree-top">
          <span class="tree-name" title="${escapeHtml(proj.name)}">${escapeHtml(proj.name)}</span>
          ${badgeHtml}
          <span class="tree-count">${proj.imageCount}</span>
        </div>
        ${proj.rootDescription ? `<div class="tree-desc" title="${escapeHtml(proj.rootDescription)}">${escapeHtml(proj.rootDescription)}</div>` : ''}
      `;

      row.appendChild(caret);
      row.appendChild(main);
      row.addEventListener('click', () => selectProject(proj.name, ''));
      row.addEventListener('contextmenu', (e) => openContextMenu(e, { project: proj.name, subfolder: '', absPath: proj.absolutePath }));
      node.appendChild(row);

      if (hasSubs && isExpanded) {
        const childrenWrap = document.createElement('div');
        childrenWrap.className = 'tree-children';
        renderSubfolderNodes(childrenWrap, proj, proj.subfolders);
        node.appendChild(childrenWrap);
      }

      frag.appendChild(node);
    }

    el.projectTree.innerHTML = '';
    el.projectTree.appendChild(frag);
  }

  function renderSubfolderNodes(container, proj, folders) {
    for (const f of folders) {
      const subRow = document.createElement('div');
      const active = state.selectedProject === proj.name && state.selectedSubfolder === f.relativePath;
      subRow.className = 'subfolder-row' + (active ? ' active' : '');
      subRow.innerHTML = `
        ${ICONS.folder}
        <span class="subfolder-name" title="${escapeHtml(f.relativePath)}">${escapeHtml(f.name)}</span>
        <span class="tree-count">${f.imageCount}</span>
      `;
      subRow.addEventListener('click', (e) => {
        e.stopPropagation();
        selectProject(proj.name, f.relativePath, 'gallery');
      });
      subRow.addEventListener('contextmenu', (e) => openContextMenu(e, { project: proj.name, subfolder: f.relativePath, absPath: f.absolutePath }));
      container.appendChild(subRow);

      if (f.children && f.children.length > 0) {
        const nested = document.createElement('div');
        nested.className = 'tree-children';
        renderSubfolderNodes(nested, proj, f.children);
        container.appendChild(nested);
      }
    }
  }

  function selectProject(projectKey, subfolder = '', forcedMode = null) {
    state.selectedProject = projectKey;
    state.selectedSubfolder = subfolder;
    if (projectKey !== '__root__' && subfolder) {
      state.expandedProjects.add(projectKey);
    }

    if (forcedMode) {
      state.viewMode = forcedMode;
    } else if (subfolder || state.searchQuery.trim() || state.filterType !== 'all') {
      state.viewMode = 'gallery';
    } else if (projectKey === '__root__') {
      state.viewMode = state.snapshot?.hasRootDoc ? 'doc' : 'gallery';
    } else {
      const proj = state.projectsByName.get(projectKey);
      state.viewMode = proj && proj.hasDoc ? 'doc' : 'gallery';
    }

    syncViewModeUi();
    renderProjectTree();
    rebuildFilteredAssets();
    updateCenterHeader();
    updateNavigationCounters();

    if (state.viewMode === 'doc') {
      loadAndRenderDocument(false);
    } else {
      el.galleryScrollContainer.scrollTop = 0;
      renderGallery(true);
    }
  }

  function syncViewModeUi() {
    for (const btn of el.viewModeSwitch.querySelectorAll('.seg-btn')) {
      const active = btn.dataset.mode === state.viewMode;
      btn.classList.toggle('active', active);
      btn.setAttribute('aria-selected', active ? 'true' : 'false');
    }
    el.docView.classList.toggle('hidden', state.viewMode !== 'doc');
    el.galleryView.classList.toggle('hidden', state.viewMode !== 'gallery');
    el.galleryControls.classList.toggle('hidden', state.viewMode !== 'gallery');
  }

  function updateCenterHeader() {
    const snap = state.snapshot;
    if (!snap) return;

    if (state.selectedProject === '__root__') {
      el.currentViewTitle.textContent = '根目录总览';
      el.currentViewSubtitle.textContent = snap.rootPath;
      const fmtText = formatCountsSummary(snap.formatCounts);
      el.currentViewMeta.textContent = `${state.filteredAssets.length} / ${snap.totalImages} 张${fmtText ? ' · ' + fmtText : ''}`;
    } else {
      const proj = state.projectsByName.get(state.selectedProject);
      el.currentViewTitle.textContent = proj ? proj.name : state.selectedProject;
      el.currentViewSubtitle.textContent = proj?.rootDescription || proj?.absolutePath || '';
      const fmtText = proj ? formatCountsSummary(proj.formatCounts) : '';
      el.currentViewMeta.textContent = proj
        ? `${state.filteredAssets.length} / ${proj.imageCount} 张${fmtText ? ' · ' + fmtText : ''}`
        : `${state.filteredAssets.length} 张`;
    }

    if (state.selectedSubfolder) {
      el.subfolderBreadcrumb.classList.remove('hidden');
      el.subfolderBreadcrumbText.textContent = state.selectedSubfolder + '/';
    } else {
      el.subfolderBreadcrumb.classList.add('hidden');
    }
  }

  function formatCountsSummary(counts) {
    if (!counts) return '';
    return Object.entries(counts)
      .sort((a, b) => b[1] - a[1])
      .map(([k, v]) => `${k} ${v}`)
      .join(' · ');
  }

  // ---------------- Filtering & Sorting ----------------
  function rebuildFilteredAssets() {
    const snap = state.snapshot;
    if (!snap) {
      state.filteredAssets = [];
      return;
    }

    const q = state.searchQuery.trim().toLowerCase();
    const filter = state.filterType;
    const projKey = state.selectedProject;
    const sub = state.selectedSubfolder;

    const list = snap.assets.filter((a) => {
      if (projKey !== '__root__' && a.projectName !== projKey) return false;
      if (sub) {
        if (a.subfolder !== sub && !a.subfolder.startsWith(sub + '/')) return false;
      }
      if (filter === 'animated') {
        if (!a.isAnimated) return false;
      } else if (filter === 'documented') {
        if (!a.isDocumented) return false;
      } else if (filter !== 'all') {
        if (a.format !== filter) return false;
      }
      if (q) {
        const hay = `${a.fileName}\n${a.relativePath}\n${a.projectName}\n${a.docDescription}`.toLowerCase();
        if (!hay.includes(q)) return false;
      }
      return true;
    });

    list.sort((a, b) => {
      if (state.groupByFolder) {
        const folderCmp = (a.projectName + '/' + a.subfolder).localeCompare(b.projectName + '/' + b.subfolder, 'zh-CN');
        if (folderCmp !== 0) return folderCmp;
      }
      switch (state.sortBy) {
        case 'mtime': return b.lastWriteTicks - a.lastWriteTicks;
        case 'pixels': return (b.width * b.height) - (a.width * a.height);
        case 'size': return b.fileSize - a.fileSize;
        default: return a.relativePath.localeCompare(b.relativePath, 'zh-CN', { numeric: true });
      }
    });

    state.filteredAssets = list;
  }

  // ---------------- Document View & SVG Enhancement ----------------
  function stripLeadingSymbol(node, regex) {
    const first = node.firstChild;
    if (first && first.nodeType === Node.TEXT_NODE) {
      const replaced = first.nodeValue.replace(regex, '');
      if (replaced !== first.nodeValue) {
        first.nodeValue = replaced;
        return true;
      }
    }
    return false;
  }

  function stripTrailingSymbol(node, regex) {
    const last = node.lastChild;
    if (last && last.nodeType === Node.TEXT_NODE) {
      const replaced = last.nodeValue.replace(regex, '');
      if (replaced !== last.nodeValue) {
        last.nodeValue = replaced;
        return true;
      }
    }
    return false;
  }

  function enhanceRenderedMarkdownDom(root) {
    // 1) Replace raw emojis inside interactive chips with crisp inline SVGs
    for (const btn of root.querySelectorAll('.md-chip .chip-main')) {
      const chip = btn.closest('.md-chip');
      let iconSvg = ICONS.file;
      if (stripLeadingSymbol(btn, /^\s*📁\s*/) || chip?.classList.contains('dir-chip')) {
        iconSvg = ICONS.folder;
      } else if (stripLeadingSymbol(btn, /^\s*🖼\s*/) || chip?.classList.contains('img-chip')) {
        iconSvg = ICONS.image;
      } else {
        stripLeadingSymbol(btn, /^\s*📄\s*/);
      }
      const hadAnim = stripTrailingSymbol(btn, /\s*🎞\s*$/);
      btn.insertAdjacentHTML('afterbegin', iconSvg);
      if (hadAnim) {
        btn.insertAdjacentHTML('beforeend', `<span class="chip-anim-ico" title="动图">${ICONS.film}</span>`);
      }
    }

    // 2) Replace locate / external symbols inside chip-locate buttons
    for (const btn of root.querySelectorAll('.md-chip .chip-locate')) {
      const txt = (btn.textContent || '').trim();
      if (txt === '⌖' || btn.dataset.action === 'locate-file') {
        btn.innerHTML = ICONS.locate;
      } else if (txt === '↗' || btn.dataset.action === 'open-folder' || btn.dataset.action === 'open-default') {
        btn.innerHTML = ICONS.external;
      }
    }

    // 3) Enhance embedded image card overlay buttons
    for (const btn of root.querySelectorAll('.md-img-btn')) {
      if (btn.dataset.action === 'preview-asset') {
        btn.insertAdjacentHTML('afterbegin', ICONS.expand);
      } else if (btn.dataset.action === 'locate-file') {
        btn.insertAdjacentHTML('afterbegin', ICONS.locate);
      }
    }

    // 4) Enhance external links (replace trailing ↗)
    for (const a of root.querySelectorAll('a.md-ext-link')) {
      if (stripTrailingSymbol(a, /\s*↗\s*$/)) {
        a.insertAdjacentHTML('beforeend', ICONS.external);
      }
    }

    // 5) Enhance broken badges & chips
    for (const badge of root.querySelectorAll('.md-broken-badge')) {
      badge.insertAdjacentHTML('afterbegin', ICONS.broken);
    }
    for (const brokenChip of root.querySelectorAll('.md-chip.broken-chip')) {
      brokenChip.insertAdjacentHTML('afterbegin', ICONS.broken);
    }
  }

  async function loadAndRenderDocument(forceReload = false) {
    const snap = state.snapshot;
    if (!snap) return;

    const targetKey = state.selectedProject;
    if (!forceReload && state.docCacheKey === targetKey && state.docCacheVersion === snap.scanVersion) {
      return;
    }

    el.docContent.innerHTML = '<div class="empty-state">正在加载文档...</div>';
    el.docSummaryBar.classList.add('hidden');

    try {
      const res = await rpc('getDocument', { targetKey });
      state.docCacheKey = targetKey;
      state.docCacheVersion = snap.scanVersion;

      if (!res.hasDoc) {
        const proj = state.projectsByName.get(targetKey);
        el.docContent.innerHTML = `
          <div class="nodoc-box">
            <h2>该目录暂无 图片说明.md</h2>
            <p>
              已自动完成只读扫描并补全元信息（共 ${proj ? proj.imageCount : 0} 张图片）。为保持对资产目录的严格只读，软件不会自动生成文档。
            </p>
            <div class="nodoc-actions">
              <button type="button" class="btn btn-primary" id="switchToGalleryBtn">打开网格画廊浏览</button>
              ${proj ? `<button type="button" class="btn btn-secondary" data-action="open-folder" data-abs-path="${escapeHtml(proj.absolutePath)}">${ICONS.folder}<span>在资源管理器中打开目录</span></button>` : ''}
            </div>
          </div>
        `;
        const switchBtn = document.getElementById('switchToGalleryBtn');
        if (switchBtn) {
          switchBtn.addEventListener('click', () => {
            state.viewMode = 'gallery';
            syncViewModeUi();
            renderGallery(true);
          });
        }
        return;
      }

      el.docSummaryBar.classList.remove('hidden');
      el.docSummaryBar.innerHTML = `
        <div class="doc-summary-left">
          <span class="meta-pill">${ICONS.doc}<span>${escapeHtml(res.docFileName)}</span></span>
          <span class="meta-pill">编码 ${escapeHtml(res.encodingName)}</span>
          <span class="meta-pill tabular">内嵌图 ${res.embeddedImageCount}</span>
          <span class="meta-pill tabular">可定位链接 ${res.resolvedLinkCount}</span>
          ${res.brokenLinkCount > 0 ? `<span class="meta-pill amber tabular">${ICONS.broken}<span>历史断链 ${res.brokenLinkCount}</span></span>` : ''}
        </div>
        <div class="doc-summary-right">
          <button type="button" class="mini-btn" data-action="locate-file" data-abs-path="${escapeHtml(res.docPath)}">${ICONS.locate}<span>定位文档文件</span></button>
          <button type="button" class="mini-btn" data-action="open-default" data-abs-path="${escapeHtml(res.docPath)}">${ICONS.external}<span>外部打开</span></button>
        </div>
      `;

      el.docContent.innerHTML = res.html;
      enhanceRenderedMarkdownDom(el.docContent);
    } catch (err) {
      el.docContent.innerHTML = `<div class="empty-state">加载文档失败：${escapeHtml(err.message)}</div>`;
    }
  }

  // Event delegation for Document View + Summary Bar
  function handleDocActionClick(e) {
    const target = e.target.closest('[data-action]');
    if (!target) return;
    e.preventDefault();
    const action = target.dataset.action;

    if (action === 'preview-asset') {
      const id = target.dataset.assetId;
      if (id) selectAsset(id);
    } else if (action === 'locate-file') {
      const path = target.dataset.absPath;
      if (path) locatePath(path);
    } else if (action === 'open-folder') {
      const path = target.dataset.absPath;
      if (path) rpc('openFolder', { path }).then((r) => showToast(r.message)).catch((err) => showToast(err.message));
    } else if (action === 'open-default') {
      const path = target.dataset.absPath;
      if (path) rpc('openDefault', { path }).then((r) => showToast(r.message)).catch((err) => showToast(err.message));
    } else if (action === 'open-external') {
      const url = target.dataset.url;
      if (url) rpc('openExternal', { url }).then((r) => showToast(r.message)).catch((err) => showToast(err.message));
    } else if (action === 'open-folder-view') {
      const proj = target.dataset.project;
      const sub = target.dataset.subfolder || '';
      if (proj) selectProject(proj, sub, 'gallery');
    }
  }

  el.docView.addEventListener('click', handleDocActionClick);
  el.docView.addEventListener('dblclick', (e) => {
    const target = e.target.closest('[data-action="preview-asset"]');
    if (target && target.dataset.assetId) {
      selectAsset(target.dataset.assetId);
      openLightbox();
    }
  });

  // Hover thumbnail preview for document image chips
  el.docView.addEventListener('mouseover', (e) => {
    const btn = e.target.closest('[data-hover-asset]');
    if (!btn) return;
    const asset = state.assetsById.get(btn.dataset.hoverAsset);
    if (!asset) return;
    el.hoverPreviewImg.src = assetThumbUrl(asset);
    el.hoverPreviewCaption.textContent = `${asset.fileName} (${asset.width}×${asset.height})`;
    el.hoverPreview.classList.remove('hidden');
    positionHoverTooltip(e.clientX, e.clientY);
  });

  el.docView.addEventListener('mousemove', (e) => {
    if (!el.hoverPreview.classList.contains('hidden')) {
      positionHoverTooltip(e.clientX, e.clientY);
    }
  });

  el.docView.addEventListener('mouseout', (e) => {
    if (e.target.closest('[data-hover-asset]')) {
      el.hoverPreview.classList.add('hidden');
    }
  });

  function positionHoverTooltip(cx, cy) {
    const pad = 16;
    const w = el.hoverPreview.offsetWidth || 224;
    const h = el.hoverPreview.offsetHeight || 184;
    let left = cx + pad;
    let top = cy + pad;
    if (left + w > window.innerWidth - 10) left = cx - w - pad;
    if (top + h > window.innerHeight - 10) top = cy - h - pad;
    el.hoverPreview.style.left = Math.max(8, left) + 'px';
    el.hoverPreview.style.top = Math.max(8, top) + 'px';
  }

  // ---------------- Virtual Scrolling Gallery ----------------
  const GROUP_HEADER_HEIGHT = 42;
  let lastRenderedRange = '';

  function renderGallerySummaryBanner() {
    const proj = state.selectedProject !== '__root__' ? state.projectsByName.get(state.selectedProject) : null;
    if (!proj || (!proj.subfolders?.length && proj.hasDoc)) {
      el.gallerySummaryBanner.classList.add('hidden');
      return;
    }

    const parts = [];
    if (!proj.hasDoc) {
      parts.push('<span class="meta-pill">自动索引目录</span>');
    }
    if (proj.subfolders && proj.subfolders.length > 0) {
      parts.push(`<button type="button" class="quick-folder-chip ${!state.selectedSubfolder ? 'active' : ''}" data-sub="">全部 (${proj.imageCount})</button>`);
      for (const sf of proj.subfolders) {
        const active = state.selectedSubfolder === sf.relativePath;
        parts.push(`<button type="button" class="quick-folder-chip ${active ? 'active' : ''}" data-sub="${escapeHtml(sf.relativePath)}">${escapeHtml(sf.name)}/ (${sf.imageCount})</button>`);
      }
    }

    if (parts.length === 0) {
      el.gallerySummaryBanner.classList.add('hidden');
      return;
    }

    el.gallerySummaryBanner.innerHTML = parts.join('');
    el.gallerySummaryBanner.classList.remove('hidden');
  }

  el.gallerySummaryBanner.addEventListener('click', (e) => {
    const btn = e.target.closest('.quick-folder-chip');
    if (!btn) return;
    selectProject(state.selectedProject, btn.dataset.sub || '', 'gallery');
  });

  function computeVirtualLayout() {
    const showSubpath = shouldShowCardSubpath();
    const m = getDensityMetrics(showSubpath);
    el.galleryView.style.setProperty('--card-height', `${m.cardHeight}px`);
    el.galleryView.style.setProperty('--card-thumb-height', `${m.thumbHeight}px`);
    el.galleryView.style.setProperty('--card-gap', `${m.gap}px`);

    const containerWidth = Math.max(240, el.galleryScrollContainer.clientWidth - 28);
    const cols = Math.max(1, Math.floor((containerWidth + m.gap) / (m.minWidth + m.gap)));
    const colWidth = Math.floor((containerWidth - m.gap * (cols - 1)) / cols);
    const rows = [];
    let y = 0;

    if (state.groupByFolder) {
      const groups = new Map();
      for (const a of state.filteredAssets) {
        const key = state.selectedProject === '__root__'
          ? (a.subfolder ? `${a.projectName}/${a.subfolder}` : a.projectName)
          : (a.subfolder || '(项目根目录)');
        if (!groups.has(key)) groups.set(key, []);
        groups.get(key).push(a);
      }

      for (const [groupName, items] of groups.entries()) {
        rows.push({ type: 'header', title: groupName, count: items.length, top: y, height: GROUP_HEADER_HEIGHT });
        y += GROUP_HEADER_HEIGHT;
        for (let i = 0; i < items.length; i += cols) {
          rows.push({ type: 'cards', items: items.slice(i, i + cols), cols, colWidth, showSubpath, top: y, height: m.rowHeight });
          y += m.rowHeight;
        }
      }
    } else {
      for (let i = 0; i < state.filteredAssets.length; i += cols) {
        rows.push({ type: 'cards', items: state.filteredAssets.slice(i, i + cols), cols, colWidth, showSubpath, top: y, height: m.rowHeight });
        y += m.rowHeight;
      }
    }

    state.virtualRows = rows;
    el.galleryVirtualSpacer.style.height = `${y}px`;
  }

  function renderGallery(recompute = false) {
    if (state.viewMode !== 'gallery') return;
    renderGallerySummaryBanner();

    if (state.filteredAssets.length === 0) {
      el.galleryVirtualSpacer.style.height = '0px';
      el.galleryVirtualLayer.innerHTML = '';
      el.galleryEmptyState.classList.remove('hidden');
      lastRenderedRange = '';
      return;
    }

    el.galleryEmptyState.classList.add('hidden');
    if (recompute) {
      computeVirtualLayout();
      lastRenderedRange = '';
    }

    const scrollTop = el.galleryScrollContainer.scrollTop;
    const viewHeight = el.galleryScrollContainer.clientHeight || 600;
    const overscan = 450;
    const minY = Math.max(0, scrollTop - overscan);
    const maxY = scrollTop + viewHeight + overscan;

    const rows = state.virtualRows;
    let startIdx = 0;
    while (startIdx < rows.length && rows[startIdx].top + rows[startIdx].height < minY) {
      startIdx++;
    }
    let endIdx = startIdx;
    while (endIdx < rows.length && rows[endIdx].top <= maxY) {
      endIdx++;
    }

    const rangeKey = `${startIdx}:${endIdx}:${state.selectedAssetId || ''}:${state.snapshot?.scanVersion || 0}:${state.cardDensity}`;
    if (rangeKey === lastRenderedRange) return;
    lastRenderedRange = rangeKey;

    if (startIdx >= rows.length) {
      el.galleryVirtualLayer.innerHTML = '';
      return;
    }

    const showSubpath = shouldShowCardSubpath();
    const metrics = getDensityMetrics(showSubpath);
    el.galleryVirtualLayer.style.transform = `translateY(${rows[startIdx].top}px)`;
    const frag = document.createDocumentFragment();

    for (let i = startIdx; i < endIdx; i++) {
      const row = rows[i];
      if (row.type === 'header') {
        const hdr = document.createElement('div');
        hdr.className = 'gallery-group-header';
        hdr.innerHTML = `
          <span class="gallery-group-title">${ICONS.folder}<span>${escapeHtml(row.title)}</span></span>
          <span class="gallery-group-count">${row.count} 张</span>
        `;
        frag.appendChild(hdr);
        continue;
      }

      const rowEl = document.createElement('div');
      rowEl.className = 'gallery-row';
      rowEl.style.gridTemplateColumns = `repeat(${row.cols}, minmax(0, 1fr))`;

      const thumbInnerW = Math.max(80, (row.colWidth || metrics.minWidth) - 18);
      const thumbInnerH = Math.max(64, metrics.thumbHeight - 18);
      const subpathMaxChars = Math.max(20, Math.floor(((row.colWidth || metrics.minWidth) - 18) / 7));

      for (const asset of row.items) {
        const card = document.createElement('div');
        card.className = 'asset-card' + (asset.id === state.selectedAssetId ? ' selected' : '');
        card.dataset.assetId = asset.id;

        const isCrispPixel = (asset.width > 0 && asset.height > 0 && (asset.width <= 256 || asset.height <= 256)) || asset.isAnimated;
        const imgClass = isCrispPixel ? 'pixel-crisp' : 'smooth-img';

        // Crisp proportional integer scaling for tiny pixel sprites (<= 128px) without aspect distortion
        let imgStyle = '';
        if (asset.width > 0 && asset.height > 0 && asset.width <= 128 && asset.height <= 128) {
          const intScale = Math.max(1, Math.min(4, Math.floor(Math.min(thumbInnerW / asset.width, thumbInnerH / asset.height))));
          imgStyle = ` style="width:${asset.width * intScale}px;height:${asset.height * intScale}px;"`;
        }

        const animBadge = asset.isAnimated
          ? `<span class="card-badge anim">${asset.format === 'WEBP' ? 'WEBP 动' : 'GIF'} ${asset.frameCount}f</span>`
          : '';
        const docDot = asset.isDocumented
          ? '<span class="card-doc-dot" title="已在图片说明中登记"></span>'
          : '';

        const dimText = asset.width > 0 ? `${asset.width}×${asset.height}` : '-';
        const fmtText = asset.format ? ` · ${escapeHtml(asset.format)}` : '';
        const subpathFull = row.showSubpath ? getCardSubpathLabel(asset) : '';
        const subpathHtml = row.showSubpath
          ? `<div class="card-subpath" title="${escapeHtml(subpathFull)}">${escapeHtml(truncateMiddle(subpathFull, subpathMaxChars))}</div>`
          : '';

        card.innerHTML = `
          <div class="card-thumb-box">
            <img src="${assetThumbUrl(asset)}" alt="${escapeHtml(asset.fileName)}" class="${imgClass}"${imgStyle} loading="lazy" decoding="async" />
            <div class="card-badges">${animBadge}${docDot}</div>
            <button type="button" class="card-locate-btn" data-locate-id="${escapeHtml(asset.id)}" title="在资源管理器中定位高亮" aria-label="定位文件">${ICONS.locate}</button>
          </div>
          <div class="card-info">
            <div class="card-name" title="${escapeHtml(asset.relativePath)}">${escapeHtml(asset.fileName)}</div>
            ${subpathHtml}
            <div class="card-meta">
              <span class="card-meta-left">${dimText}${fmtText}</span>
              <span>${formatBytes(asset.fileSize)}</span>
            </div>
          </div>
        `;
        rowEl.appendChild(card);
      }

      frag.appendChild(rowEl);
    }

    el.galleryVirtualLayer.innerHTML = '';
    el.galleryVirtualLayer.appendChild(frag);
  }

  function scrollSelectedCardIntoView(assetId) {
    if (state.viewMode !== 'gallery' || !assetId) return;
    const row = state.virtualRows.find((r) => r.type === 'cards' && r.items.some((a) => a.id === assetId));
    if (!row) return;
    const top = row.top;
    const bottom = row.top + row.height;
    const viewTop = el.galleryScrollContainer.scrollTop;
    const viewBottom = viewTop + el.galleryScrollContainer.clientHeight;
    if (top < viewTop) {
      el.galleryScrollContainer.scrollTop = Math.max(0, top - 12);
    } else if (bottom > viewBottom) {
      el.galleryScrollContainer.scrollTop = bottom - el.galleryScrollContainer.clientHeight + 12;
    }
  }

  el.galleryScrollContainer.addEventListener('scroll', () => renderGallery(false), { passive: true });

  el.galleryVirtualLayer.addEventListener('click', (e) => {
    const locBtn = e.target.closest('[data-locate-id]');
    if (locBtn) {
      e.stopPropagation();
      const asset = state.assetsById.get(locBtn.dataset.locateId);
      if (asset) locatePath(asset.absolutePath);
      return;
    }
    const card = e.target.closest('.asset-card');
    if (card && card.dataset.assetId) {
      selectAsset(card.dataset.assetId);
    }
  });

  el.galleryVirtualLayer.addEventListener('dblclick', (e) => {
    const card = e.target.closest('.asset-card');
    if (card && card.dataset.assetId) {
      selectAsset(card.dataset.assetId);
      openLightbox();
    }
  });

  // ---------------- Smart Background Keying & Anim Frame Freeze Engine ----------------
  const SMART_KEY_TOL_MAP = { soft: 18, medium: 34, strong: 56 };
  const SMART_KEY_CACHE_LIMIT = 24;
  const smartKeyCache = new Map(); // `${id}:${ticks}:${tol}` -> { kind, hex, rgb, objectUrl }
  let previewRenderToken = 0;

  function rgbToHex(r, g, b) {
    const h = (n) => Math.max(0, Math.min(255, n | 0)).toString(16).padStart(2, '0').toUpperCase();
    return `#${h(r)}${h(g)}${h(b)}`;
  }

  function smartKeyCacheKey(asset, tolerance) {
    return `${asset.id}:${asset.lastWriteTicks}:${tolerance}`;
  }

  function getCachedSmartKey(key) {
    if (!smartKeyCache.has(key)) return null;
    const entry = smartKeyCache.get(key);
    // Refresh LRU recency
    smartKeyCache.delete(key);
    smartKeyCache.set(key, entry);
    return entry;
  }

  function putCachedSmartKey(key, entry) {
    if (smartKeyCache.has(key)) {
      const prev = smartKeyCache.get(key);
      if (prev && prev.objectUrl && prev.objectUrl !== entry.objectUrl) {
        URL.revokeObjectURL(prev.objectUrl);
      }
      smartKeyCache.delete(key);
    }
    smartKeyCache.set(key, entry);
    while (smartKeyCache.size > SMART_KEY_CACHE_LIMIT) {
      const oldestKey = smartKeyCache.keys().next().value;
      const oldest = smartKeyCache.get(oldestKey);
      smartKeyCache.delete(oldestKey);
      if (oldest && oldest.objectUrl) {
        URL.revokeObjectURL(oldest.objectUrl);
      }
    }
  }

  function clearSmartKeyCache() {
    for (const entry of smartKeyCache.values()) {
      if (entry && entry.objectUrl) {
        URL.revokeObjectURL(entry.objectUrl);
      }
    }
    smartKeyCache.clear();
  }

  function processSmartKeyImageData(imgData, tolerance) {
    const w = imgData.width;
    const h = imgData.height;
    const data = imgData.data;
    if (!w || !h) return { kind: 'off', hex: null, rgb: null, modified: false };

    // Check 1a: Inspect the 4 corners for native alpha
    const cornerOffsets = [
      0,
      ((w - 1) << 2),
      (((h - 1) * w) << 2),
      (((h - 1) * w + (w - 1)) << 2)
    ];
    for (let i = 0; i < cornerOffsets.length; i++) {
      if (data[cornerOffsets[i] + 3] < 250) {
        return { kind: 'transparent', hex: null, rgb: null, modified: false };
      }
    }

    // Check 1b & Check 2: Sample outer 1px border pixels
    const perimeter = 2 * w + 2 * Math.max(0, h - 2);
    const step = Math.max(1, Math.floor(perimeter / 4000));
    const buckets = new Map();
    let totalSamples = 0;
    let alphaLowSamples = 0;

    function samplePixel(off) {
      totalSamples++;
      const a = data[off + 3];
      if (a < 250) {
        alphaLowSamples++;
        return;
      }
      const r = data[off];
      const g = data[off + 1];
      const b = data[off + 2];
      const bk = ((r >> 3) << 10) | ((g >> 3) << 5) | (b >> 3);
      let entry = buckets.get(bk);
      if (!entry) {
        entry = { count: 0, sumR: 0, sumG: 0, sumB: 0 };
        buckets.set(bk, entry);
      }
      entry.count++;
      entry.sumR += r;
      entry.sumG += g;
      entry.sumB += b;
    }

    for (let x = 0; x < w; x += step) {
      samplePixel(x << 2);
      if (h > 1) samplePixel((((h - 1) * w) + x) << 2);
    }
    for (let y = 1; y < h - 1; y += step) {
      samplePixel((y * w) << 2);
      if (w > 1) samplePixel((y * w + (w - 1)) << 2);
    }

    if (totalSamples === 0 || (alphaLowSamples / totalSamples) > 0.005) {
      return { kind: 'transparent', hex: null, rgb: null, modified: false };
    }

    // Dominant mode bucket
    let bestBucket = null;
    for (const entry of buckets.values()) {
      if (!bestBucket || entry.count > bestBucket.count) {
        bestBucket = entry;
      }
    }
    if (!bestBucket || bestBucket.count === 0) {
      return { kind: 'scene', hex: null, rgb: null, modified: false };
    }

    const keyR = Math.round(bestBucket.sumR / bestBucket.count);
    const keyG = Math.round(bestBucket.sumG / bestBucket.count);
    const keyB = Math.round(bestBucket.sumB / bestBucket.count);

    // Measure border & per-edge match ratio within RGB Euclidean distance <= 42
    const DETECT_DIST_SQ = 42 * 42;
    let topM = 0, topT = 0;
    let botM = 0, botT = 0;
    let lftM = 0, lftT = 0;
    let rgtM = 0, rgtT = 0;

    function isDetectMatch(off) {
      const dr = data[off] - keyR;
      const dg = data[off + 1] - keyG;
      const db = data[off + 2] - keyB;
      return (dr * dr + dg * dg + db * db) <= DETECT_DIST_SQ;
    }

    for (let x = 0; x < w; x += step) {
      topT++;
      if (isDetectMatch(x << 2)) topM++;
      if (h > 1) {
        botT++;
        if (isDetectMatch((((h - 1) * w) + x) << 2)) botM++;
      }
    }
    for (let y = 0; y < h; y += step) {
      lftT++;
      if (isDetectMatch((y * w) << 2)) lftM++;
      if (w > 1) {
        rgtT++;
        if (isDetectMatch((y * w + (w - 1)) << 2)) rgtM++;
      }
    }

    const totalEdgeT = topT + botT + lftT + rgtT;
    const totalEdgeM = topM + botM + lftM + rgtM;
    const overallRatio = totalEdgeT > 0 ? (totalEdgeM / totalEdgeT) : 0;

    let matchingEdges = 0;
    if (topT > 0 && (topM / topT) >= 0.40) matchingEdges++;
    if (botT > 0 && (botM / botT) >= 0.40) matchingEdges++;
    if (lftT > 0 && (lftM / lftT) >= 0.40) matchingEdges++;
    if (rgtT > 0 && (rgtM / rgtT) >= 0.40) matchingEdges++;

    if (overallRatio < 0.58 || matchingEdges < 2) {
      return { kind: 'scene', hex: null, rgb: null, modified: false };
    }

    // Step 3: 4-way border-inward BFS flood-fill (Int32Array queue + Uint8Array masks)
    const tol = SMART_KEY_TOL_MAP[tolerance] || 34;
    const tolSq = tol * tol;
    const totalPixels = w * h;
    const visited = new Uint8Array(totalPixels);
    const bgMask = new Uint8Array(totalPixels);
    const queue = new Int32Array(totalPixels);
    let head = 0;
    let tail = 0;

    function tryEnqueue(idx) {
      if (visited[idx]) return;
      const off = idx << 2;
      const a = data[off + 3];
      if (a === 0) {
        visited[idx] = 1;
        bgMask[idx] = 1;
        queue[tail++] = idx;
        return;
      }
      const dr = data[off] - keyR;
      const dg = data[off + 1] - keyG;
      const db = data[off + 2] - keyB;
      if (dr * dr + dg * dg + db * db <= tolSq) {
        visited[idx] = 1;
        bgMask[idx] = 1;
        data[off + 3] = 0;
        queue[tail++] = idx;
      }
    }

    for (let x = 0; x < w; x++) {
      tryEnqueue(x);
      if (h > 1) tryEnqueue((h - 1) * w + x);
    }
    for (let y = 1; y < h - 1; y++) {
      tryEnqueue(y * w);
      if (w > 1) tryEnqueue(y * w + (w - 1));
    }

    while (head < tail) {
      const idx = queue[head++];
      const x = idx % w;
      const y = (idx - x) / w;
      if (x > 0) tryEnqueue(idx - 1);
      if (x + 1 < w) tryEnqueue(idx + 1);
      if (y > 0) tryEnqueue(idx - w);
      if (y + 1 < h) tryEnqueue(idx + w);
    }

    // Step 4: Lightweight Magenta Edge Despill / Halo Cleanup (fringe touching bgMask only)
    const isMagentaKey = keyR >= 180 && keyB >= 180 && keyG <= 95;
    if (isMagentaKey) {
      const clearTolSq = (tol * 1.45) * (tol * 1.45);
      const despilled = new Uint8Array(totalPixels);

      function processFringePixel(idx, newlyCleared) {
        if (bgMask[idx] || despilled[idx]) return;
        despilled[idx] = 1;
        const off = idx << 2;
        const a = data[off + 3];
        if (a === 0) return;

        const r = data[off];
        const g = data[off + 1];
        const b = data[off + 2];
        const minRB = r < b ? r : b;

        if (r > g + 45 && b > g + 45 && Math.abs(r - b) <= 75 && (minRB - g) >= 55) {
          const dr = r - keyR;
          const dg = g - keyG;
          const db = b - keyB;
          const distSq = dr * dr + dg * dg + db * db;
          if (distSq <= clearTolSq && g <= 95) {
            data[off + 3] = 0;
            bgMask[idx] = 1;
            if (newlyCleared) newlyCleared.push(idx);
          } else {
            const magentaExcess = minRB - g;
            const cap = Math.round(g + Math.max(0, magentaExcess * 0.15));
            const spill = minRB - cap;
            if (spill > 0) {
              data[off] = Math.max(0, r - spill);
              data[off + 2] = Math.max(0, b - spill);
            }
            if (Math.abs(r - b) <= 35 && g <= 105 && magentaExcess >= 65) {
              const haloFactor = Math.min(1, (magentaExcess - 55) / 145);
              data[off + 3] = Math.max(36, Math.round(a * (1 - haloFactor * 0.6)));
            }
          }
        }
      }

      // Pass 1: foreground pixels directly touching bgMask === 1 (8-connected)
      const pass1Cleared = [];
      for (let i = 0; i < tail; i++) {
        const bgIdx = queue[i];
        const bx = bgIdx % w;
        const by = (bgIdx - bx) / w;
        const y0 = by > 0 ? by - 1 : 0;
        const y1 = by + 1 < h ? by + 1 : h - 1;
        const x0 = bx > 0 ? bx - 1 : 0;
        const x1 = bx + 1 < w ? bx + 1 : w - 1;
        for (let ny = y0; ny <= y1; ny++) {
          const rowOff = ny * w;
          for (let nx = x0; nx <= x1; nx++) {
            const nIdx = rowOff + nx;
            if (!bgMask[nIdx]) {
              processFringePixel(nIdx, pass1Cleared);
            }
          }
        }
      }

      // Pass 2: only immediate 1px neighbors of strongly-magenta pixels cleared in Pass 1
      for (let i = 0; i < pass1Cleared.length; i++) {
        const bgIdx = pass1Cleared[i];
        const bx = bgIdx % w;
        const by = (bgIdx - bx) / w;
        const y0 = by > 0 ? by - 1 : 0;
        const y1 = by + 1 < h ? by + 1 : h - 1;
        const x0 = bx > 0 ? bx - 1 : 0;
        const x1 = bx + 1 < w ? bx + 1 : w - 1;
        for (let ny = y0; ny <= y1; ny++) {
          const rowOff = ny * w;
          for (let nx = x0; nx <= x1; nx++) {
            const nIdx = rowOff + nx;
            if (!bgMask[nIdx]) {
              processFringePixel(nIdx, null);
            }
          }
        }
      }
    }

    return {
      kind: 'solid',
      hex: rgbToHex(keyR, keyG, keyB),
      rgb: [keyR, keyG, keyB],
      modified: true
    };
  }

  function analyzeAndKeySource(sourceEl, tolerance) {
    const w = sourceEl.naturalWidth || sourceEl.width || 0;
    const h = sourceEl.naturalHeight || sourceEl.height || 0;
    if (!w || !h) {
      return Promise.resolve({ kind: 'off', hex: null, rgb: null, objectUrl: null });
    }

    const canvas = document.createElement('canvas');
    canvas.width = w;
    canvas.height = h;
    const ctx = canvas.getContext('2d', { willReadFrequently: true });
    ctx.clearRect(0, 0, w, h);
    ctx.drawImage(sourceEl, 0, 0, w, h);

    let imgData;
    try {
      imgData = ctx.getImageData(0, 0, w, h);
    } catch {
      return Promise.resolve({ kind: 'off', hex: null, rgb: null, objectUrl: null });
    }

    const result = processSmartKeyImageData(imgData, tolerance);
    if (!result.modified) {
      return Promise.resolve({
        kind: result.kind,
        hex: result.hex,
        rgb: result.rgb,
        objectUrl: null
      });
    }

    ctx.putImageData(imgData, 0, 0);
    return new Promise((resolve) => {
      canvas.toBlob((blob) => {
        resolve({
          kind: result.kind,
          hex: result.hex,
          rgb: result.rgb,
          objectUrl: blob ? URL.createObjectURL(blob) : null
        });
      }, 'image/png');
    });
  }

  function canvasToBlobUrl(canvas) {
    return new Promise((resolve) => {
      canvas.toBlob((blob) => {
        resolve(blob ? URL.createObjectURL(blob) : null);
      }, 'image/png');
    });
  }

  function applyStatusBadgeElement(badgeEl, status) {
    if (!badgeEl) return;
    badgeEl.classList.remove('state-solid', 'state-transparent', 'state-scene', 'state-animated', 'state-off');
    if (!state.selectedAssetId || !status) {
      badgeEl.classList.add('hidden');
      badgeEl.textContent = '';
      badgeEl.title = '';
      return;
    }

    badgeEl.classList.remove('hidden');
    if (status.kind === 'solid') {
      const hex = status.hex || '#000000';
      badgeEl.classList.add('state-solid');
      badgeEl.innerHTML = `<span class="key-swatch" style="background:${escapeHtml(hex)}"></span><span>已去底 ${escapeHtml(hex)}</span>`;
      badgeEl.title = `已实时去除纯色外底 ${hex}（仅内存预览，原磁盘文件未修改）`;
    } else if (status.kind === 'transparent') {
      badgeEl.classList.add('state-transparent');
      badgeEl.textContent = '原生透明';
      badgeEl.title = '检测到原生透明通道，已保留原始像素';
    } else if (status.kind === 'scene') {
      badgeEl.classList.add('state-scene');
      badgeEl.textContent = '实景全图';
      badgeEl.title = '检测到非纯色边缘场景图，未执行去底以保护画面';
    } else if (status.kind === 'animated') {
      badgeEl.classList.add('state-animated');
      badgeEl.textContent = '动图原帧';
      badgeEl.title = '动图保留原帧播放（暂仅对静态图实时去底）';
    } else {
      badgeEl.classList.add('state-off');
      badgeEl.textContent = '原图';
      badgeEl.title = '智能去底已关闭，当前显示 100% 原始像素';
    }
  }

  function renderSmartKeyStatusBadges() {
    applyStatusBadgeElement(el.smartKeyStatusBadge, state.smartKeyStatus);
    applyStatusBadgeElement(el.lbSmartKeyStatusBadge, state.smartKeyStatus);
  }

  function syncSmartKeyControls() {
    const enabled = state.smartKeyEnabled;
    const tol = state.smartKeyTolerance;

    for (const btn of [el.smartKeyBtn, el.lbSmartKeyBtn]) {
      btn.classList.toggle('active', enabled);
      btn.setAttribute('aria-pressed', enabled ? 'true' : 'false');
    }

    for (const group of [el.smartKeyTolButtons, el.lbSmartKeyTolButtons]) {
      group.classList.toggle('disabled', !enabled);
      for (const b of group.querySelectorAll('.tol-btn')) {
        b.classList.toggle('active', b.dataset.tol === tol);
        b.disabled = !enabled;
      }
    }
  }

  function isAnimPaused() {
    return state.animManualPaused || state.ctrlHoldingPause;
  }

  function revokeFrozenUrl(url) {
    if (url && typeof url === 'string' && url.startsWith('blob:')) {
      URL.revokeObjectURL(url);
    }
  }

  function resetAnimPauseState() {
    state.animManualPaused = false;
    state.ctrlHoldingPause = false;
    state.animPaused = false;
    state.animFrozenCanvas = null;
    if (state.animFrozenUrl) {
      revokeFrozenUrl(state.animFrozenUrl);
      state.animFrozenUrl = null;
    }
  }

  function syncAnimPauseUi() {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    const isAnim = !!(asset && asset.isAnimated);
    const paused = isAnim && isAnimPaused();
    state.animPaused = paused;

    for (const btn of [el.pauseAnimBtn, el.lbPauseAnimBtn]) {
      btn.disabled = !isAnim;
      btn.classList.toggle('active', paused);
      btn.setAttribute('aria-pressed', paused ? 'true' : 'false');
      btn.innerHTML = paused ? `${ICONS.play}<span>继续</span>` : `${ICONS.pause}<span>暂停</span>`;
    }
    const badgeHtml = state.ctrlHoldingPause && !state.animManualPaused
      ? '<span class="paused-dot"></span>按住暂停'
      : '<span class="paused-dot"></span>已暂停';
    el.animPausedBadge.innerHTML = badgeHtml;
    el.lbAnimPausedBadge.innerHTML = badgeHtml;
    el.animPausedBadge.classList.toggle('hidden', !paused);
    el.lbAnimPausedBadge.classList.toggle('hidden', !paused);
  }

  function setViewerImageSrc(src, { force = false } = {}) {
    if (force || el.previewImage.getAttribute('src') !== src) {
      el.previewImage.src = src;
    }
    if (state.lightboxOpen && (force || el.lbImage.getAttribute('src') !== src)) {
      el.lbImage.src = src;
    }
  }

  function captureCurrentAnimFrame() {
    const liveImg = (state.lightboxOpen && el.lbImage.complete && el.lbImage.naturalWidth > 0)
      ? el.lbImage
      : el.previewImage;
    const w = liveImg.naturalWidth || 0;
    const h = liveImg.naturalHeight || 0;
    if (!w || !h) return false;

    const canvas = document.createElement('canvas');
    canvas.width = w;
    canvas.height = h;
    const ctx = canvas.getContext('2d', { willReadFrequently: true });
    ctx.clearRect(0, 0, w, h);
    ctx.drawImage(liveImg, 0, 0, w, h);

    state.animFrozenCanvas = canvas;
    return true;
  }

  function renderFrozenAnimFrame(asset) {
    if (!asset || !isAnimPaused() || !state.animFrozenCanvas) return;
    const token = ++previewRenderToken;
    const srcCanvas = state.animFrozenCanvas;
    const w = srcCanvas.width || 0;
    const h = srcCanvas.height || 0;
    if (!w || !h) return;

    const workCanvas = document.createElement('canvas');
    workCanvas.width = w;
    workCanvas.height = h;
    const workCtx = workCanvas.getContext('2d', { willReadFrequently: true });
    workCtx.clearRect(0, 0, w, h);
    workCtx.drawImage(srcCanvas, 0, 0, w, h);

    let status = { kind: 'off', hex: null, rgb: null };
    if (state.smartKeyEnabled) {
      try {
        const imgData = workCtx.getImageData(0, 0, w, h);
        const result = processSmartKeyImageData(imgData, state.smartKeyTolerance);
        if (result.modified) {
          workCtx.putImageData(imgData, 0, 0);
        }
        status = { kind: result.kind, hex: result.hex, rgb: result.rgb };
      } catch {
        status = { kind: 'off', hex: null, rgb: null };
      }
    }

    state.smartKeyStatus = status;
    renderSmartKeyStatusBadges();

    // Synchronous instant freeze path for typical sprites/animations (zero async frame slip)
    if (w * h <= 524288) {
      try {
        const dataUrl = workCanvas.toDataURL('image/png');
        if (state.animFrozenUrl && state.animFrozenUrl !== dataUrl) {
          revokeFrozenUrl(state.animFrozenUrl);
        }
        state.animFrozenUrl = dataUrl;
        setViewerImageSrc(dataUrl);
        syncAnimPauseUi();
        return;
      } catch {
        // Fall through to async blob path if toDataURL fails
      }
    }

    canvasToBlobUrl(workCanvas).then((url) => {
      if (token !== previewRenderToken || !isAnimPaused() || state.selectedAssetId !== asset.id) {
        revokeFrozenUrl(url);
        return;
      }
      if (url) {
        if (state.animFrozenUrl && state.animFrozenUrl !== url) {
          revokeFrozenUrl(state.animFrozenUrl);
        }
        state.animFrozenUrl = url;
        setViewerImageSrc(url);
      }
      syncAnimPauseUi();
    });
  }

  function beginCtrlHoldPause() {
    if (state.animManualPaused || state.ctrlHoldingPause) return;
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (!asset || !asset.isAnimated) return;
    if (state.previewCollapsed && !state.lightboxOpen) return;

    if (!captureCurrentAnimFrame()) return;
    state.ctrlHoldingPause = true;
    state.animPaused = true;
    syncAnimPauseUi();
    renderFrozenAnimFrame(asset);
  }

  function cancelCtrlHoldPause() {
    if (!state.ctrlHoldingPause) return;
    state.ctrlHoldingPause = false;
    if (state.animManualPaused) {
      syncAnimPauseUi();
      return;
    }
    resetAnimPauseState();
    syncAnimPauseUi();
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset && asset.isAnimated) {
      applyAssetDisplay(asset, { forceReload: true });
    }
  }

  function toggleAnimPause() {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (!asset || !asset.isAnimated) return;

    if (!state.animManualPaused) {
      if (!state.animFrozenCanvas && !captureCurrentAnimFrame()) return;
      state.animManualPaused = true;
      state.ctrlHoldingPause = false;
      state.animPaused = true;
      syncAnimPauseUi();
      renderFrozenAnimFrame(asset);
    } else {
      resetAnimPauseState();
      syncAnimPauseUi();
      applyAssetDisplay(asset, { forceReload: true });
    }
  }

  function applyAssetDisplay(asset, { forceReload = false } = {}) {
    if (!asset) return;
    const token = ++previewRenderToken;
    const rawUrl = assetRawUrl(asset, asset.isAnimated ? state.animNonce : 0);

    // Animated assets: native playback unless frozen via Ctrl hold or manual Pause
    if (asset.isAnimated) {
      if (isAnimPaused() && state.animFrozenCanvas) {
        renderFrozenAnimFrame(asset);
        return;
      }
      setViewerImageSrc(rawUrl, { force: forceReload });
      state.smartKeyStatus = { kind: 'animated', hex: null, rgb: null };
      renderSmartKeyStatusBadges();
      syncAnimPauseUi();
      return;
    }

    // Static assets with Smart Key OFF: 100% unmodified raw pixels
    if (!state.smartKeyEnabled) {
      setViewerImageSrc(rawUrl, { force: forceReload });
      state.smartKeyStatus = { kind: 'off', hex: null, rgb: null };
      renderSmartKeyStatusBadges();
      syncAnimPauseUi();
      return;
    }

    // Static assets with Smart Key ON: check LRU cache first (< 1ms)
    const cKey = smartKeyCacheKey(asset, state.smartKeyTolerance);
    const cached = getCachedSmartKey(cKey);
    if (cached) {
      const displaySrc = cached.objectUrl || rawUrl;
      setViewerImageSrc(displaySrc);
      state.smartKeyStatus = { kind: cached.kind, hex: cached.hex, rgb: cached.rgb };
      renderSmartKeyStatusBadges();
      syncAnimPauseUi();
      return;
    }

    // Cache miss: show raw immediately to avoid empty stage, then swap seamlessly once keyed
    setViewerImageSrc(rawUrl, { force: forceReload });
    const loader = new Image();
    loader.decoding = 'async';
    loader.onload = async () => {
      if (token !== previewRenderToken || state.selectedAssetId !== asset.id) return;
      const result = await analyzeAndKeySource(loader, state.smartKeyTolerance);
      if (token !== previewRenderToken || state.selectedAssetId !== asset.id) {
        if (result.objectUrl) URL.revokeObjectURL(result.objectUrl);
        return;
      }
      putCachedSmartKey(cKey, result);
      state.smartKeyStatus = { kind: result.kind, hex: result.hex, rgb: result.rgb };
      renderSmartKeyStatusBadges();
      if (result.objectUrl) {
        setViewerImageSrc(result.objectUrl);
      }
    };
    loader.onerror = () => {
      if (token !== previewRenderToken || state.selectedAssetId !== asset.id) return;
      state.smartKeyStatus = { kind: 'off', hex: null, rgb: null };
      renderSmartKeyStatusBadges();
    };
    loader.src = rawUrl;
  }

  function setSmartKeyEnabled(enabled) {
    state.smartKeyEnabled = !!enabled;
    writeLocalPref('smartKeyEnabled', String(state.smartKeyEnabled));
    syncSmartKeyControls();
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset) {
      applyAssetDisplay(asset);
    }
  }

  function setSmartKeyTolerance(tol) {
    if (!SMART_KEY_TOL_MAP[tol] || state.smartKeyTolerance === tol) return;
    state.smartKeyTolerance = tol;
    writeLocalPref('smartKeyTolerance', tol);
    syncSmartKeyControls();
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset && state.smartKeyEnabled) {
      applyAssetDisplay(asset);
    }
  }

  // ---------------- Right Pixel-Perfect Preview Panel ----------------
  function updateNavigationCounters() {
    const list = state.filteredAssets;
    const idx = state.selectedAssetId ? list.findIndex((a) => a.id === state.selectedAssetId) : -1;
    const text = idx >= 0 ? `${idx + 1} / ${list.length}` : (list.length > 0 ? `— / ${list.length}` : '');
    el.previewIndexCounter.textContent = text;
    el.lbIndexCounter.textContent = text;

    const canStep = list.length > 1;
    el.prevAssetBtn.disabled = !canStep;
    el.nextAssetBtn.disabled = !canStep;
    el.lbPrevBtn.disabled = !canStep;
    el.lbNextBtn.disabled = !canStep;
  }

  function selectAsset(assetId) {
    const asset = state.assetsById.get(assetId);
    if (!asset) return;

    const wasCollapsed = state.previewCollapsed;
    state.selectedAssetId = assetId;
    state.selectedAssetTicks = asset.lastWriteTicks;
    state.zoomMode = 'fit';
    state.panX = 0;
    state.panY = 0;
    state.animNonce = 0;
    resetAnimPauseState();

    if (wasCollapsed) {
      setPreviewCollapsed(false, { skipLayout: true });
    }

    el.previewEmpty.classList.add('hidden');
    el.previewContent.classList.remove('hidden');

    el.previewHeaderTitle.textContent = asset.fileName;
    el.previewHeaderTitle.title = asset.relativePath;

    el.resetAnimBtn.classList.toggle('hidden', !asset.isAnimated);
    el.lbResetAnimBtn.classList.toggle('hidden', !asset.isAnimated);
    syncAnimPauseUi();
    applyAssetDisplay(asset, { forceReload: true });

    renderPreviewMetadata(asset);
    updateNavigationCounters();
    syncZoomButtons(el.zoomButtons, state.zoomMode);
    requestAnimationFrame(() => applyPreviewTransform(false));

    if (state.viewMode === 'gallery') {
      lastRenderedRange = '';
      renderGallery(wasCollapsed);
    }
  }

  function clearPreview() {
    previewRenderToken++;
    state.selectedAssetId = null;
    state.selectedAssetTicks = 0;
    state.smartKeyStatus = null;
    resetAnimPauseState();
    syncAnimPauseUi();
    renderSmartKeyStatusBadges();
    el.previewContent.classList.add('hidden');
    el.previewEmpty.classList.remove('hidden');
    updateNavigationCounters();
  }

  function renderPreviewMetadata(asset) {
    el.metaFileName.textContent = asset.fileName;

    if (asset.docDescription) {
      el.metaDocDescText.textContent = asset.docDescription;
      el.metaDocDesc.classList.remove('hidden');
    } else {
      el.metaDocDesc.classList.add('hidden');
    }

    if (asset.decodeError) {
      el.metaDecodeError.textContent = `解析警告：${asset.decodeError}`;
      el.metaDecodeError.classList.remove('hidden');
    } else {
      el.metaDecodeError.classList.add('hidden');
    }

    el.metaDimensions.textContent = asset.width > 0 ? `${asset.width} × ${asset.height} px` : '未知';

    let fmtText = asset.format;
    if (asset.colorType) fmtText += ` (${asset.colorType})`;
    if (asset.isAnimated) {
      const delays = asset.frameDelaysMs && asset.frameDelaysMs.length > 0
        ? ` · 帧时 ${asset.frameDelaysMs.slice(0, 8).join('/')}${asset.frameDelaysMs.length > 8 ? '/...' : ''} ms`
        : '';
      fmtText += ` · 动图 ${asset.frameCount} 帧 (${asset.totalDurationMs} ms${delays})`;
    }
    el.metaFormat.textContent = fmtText;
    el.metaSize.textContent = formatBytes(asset.fileSize);
    el.metaMtime.textContent = asset.lastWriteIso || '-';
    el.metaProject.textContent = asset.projectName + (asset.subfolder ? ` / ${asset.subfolder}` : '');
    el.metaAbsPath.textContent = asset.absolutePath;
  }

  el.previewImage.addEventListener('load', () => applyPreviewTransform(false));
  el.lbImage.addEventListener('load', () => applyPreviewTransform(true));

  function computeEffectiveScale(stageEl, imgEl, zoomMode, asset = null) {
    const natW = imgEl.naturalWidth || asset?.width || 1;
    const natH = imgEl.naturalHeight || asset?.height || 1;
    const dpr = window.devicePixelRatio || 1;

    if (zoomMode === 'fit') {
      const pad = 28;
      const availW = Math.max(60, stageEl.clientWidth - pad);
      const availH = Math.max(60, stageEl.clientHeight - pad);
      const fitScale = Math.min(availW / natW, availH / natH);
      if (natW <= 256 && natH <= 256 && fitScale >= 1) {
        const physInt = Math.max(1, Math.floor(fitScale * dpr));
        return state.physicalDprAlign ? physInt / dpr : Math.max(1, Math.floor(fitScale));
      }
      return Math.min(fitScale, 16);
    }

    const numeric = Number(zoomMode) || 1;
    return state.physicalDprAlign ? (numeric / dpr) : numeric;
  }

  function canShowPixelGrid(effectivePixelFactor, minCellCss, dpr) {
    const physCell = minCellCss * dpr;
    return effectivePixelFactor >= 3.9 && physCell >= 3.5 && minCellCss >= 1.75;
  }

  function isGridVisibleForViewer(isLightbox) {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (!asset) return false;
    if (!isLightbox && state.previewCollapsed) return false;

    const stageEl = isLightbox ? el.lbStage : el.previewStage;
    const imgEl = isLightbox ? el.lbImage : el.previewImage;
    const zoomMode = isLightbox ? state.lbZoomMode : state.zoomMode;
    const natW = imgEl.naturalWidth || asset.width || 1;
    const natH = imgEl.naturalHeight || asset.height || 1;
    const cssScale = computeEffectiveScale(stageEl, imgEl, zoomMode, asset);
    const displayW = Math.max(1, Math.round(natW * cssScale));
    const displayH = Math.max(1, Math.round(natH * cssScale));
    const minCellCss = Math.min(displayW / natW, displayH / natH);
    const dpr = window.devicePixelRatio || 1;
    const effectivePixelFactor = state.physicalDprAlign ? cssScale * dpr : cssScale;
    return canShowPixelGrid(effectivePixelFactor, minCellCss, dpr);
  }

  function applyPreviewTransform(isLightbox) {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (!asset) return;
    if (!isLightbox && state.previewCollapsed) return;

    const stageEl = isLightbox ? el.lbStage : el.previewStage;
    const transEl = isLightbox ? el.lbTransform : el.previewTransform;
    const imgEl = isLightbox ? el.lbImage : el.previewImage;
    const gridEl = isLightbox ? el.lbPixelGrid : el.pixelGridOverlay;
    const zoomMode = isLightbox ? state.lbZoomMode : state.zoomMode;
    const panX = isLightbox ? state.lbPanX : state.panX;
    const panY = isLightbox ? state.lbPanY : state.panY;

    const natW = imgEl.naturalWidth || asset.width || 1;
    const natH = imgEl.naturalHeight || asset.height || 1;
    const cssScale = computeEffectiveScale(stageEl, imgEl, zoomMode, asset);
    const displayW = Math.max(1, Math.round(natW * cssScale));
    const displayH = Math.max(1, Math.round(natH * cssScale));

    imgEl.style.width = `${displayW}px`;
    imgEl.style.height = `${displayH}px`;
    transEl.style.width = `${displayW}px`;
    transEl.style.height = `${displayH}px`;
    transEl.style.transform = `translate(${Math.round(panX)}px, ${Math.round(panY)}px)`;

    const dpr = window.devicePixelRatio || 1;
    const effectivePixelFactor = state.physicalDprAlign ? cssScale * dpr : cssScale;
    const cellW = displayW / natW;
    const cellH = displayH / natH;
    const minCellCss = Math.min(cellW, cellH);
    const showGrid = state.showPixelGrid && canShowPixelGrid(effectivePixelFactor, minCellCss, dpr);
    gridEl.classList.toggle('hidden', !showGrid);
    if (showGrid) {
      const linePx = minCellCss >= 4 ? 1 : Math.max(0.5, Number((1 / dpr).toFixed(3)));
      gridEl.style.setProperty('--grid-line-w', `${linePx}px`);
      gridEl.style.backgroundSize = `${cellW}px ${cellH}px`;
      gridEl.classList.toggle('grid-dual', minCellCss >= 6);
    }

    const label = zoomMode === 'fit'
      ? `适应 · ${Math.round(effectivePixelFactor * 100)}%`
      : `${zoomMode}×${state.physicalDprAlign ? ' · 物理' : ''}`;

    if (isLightbox) {
      el.lbZoomReadout.textContent = label;
    } else {
      el.zoomReadout.textContent = label;
    }
  }

  function syncZoomButtons(container, mode) {
    for (const btn of container.querySelectorAll('.mini-btn')) {
      btn.classList.toggle('active', String(btn.dataset.zoom) === String(mode));
    }
  }

  function syncPreviewPrefButtons() {
    for (const btn of el.bgButtons.querySelectorAll('.bg-btn')) {
      btn.classList.toggle('active', btn.dataset.bg === state.bgMode);
    }
    for (const btn of el.lbBgButtons.querySelectorAll('.swatch-btn')) {
      btn.classList.toggle('active', btn.dataset.bg === state.bgMode);
    }
    const bgClasses = ['bg-deep-blue', 'bg-checker', 'bg-light', 'bg-black'];
    el.previewStage.classList.remove(...bgClasses);
    el.lbStage.classList.remove(...bgClasses);
    el.previewStage.classList.add('bg-' + state.bgMode);
    el.lbStage.classList.add('bg-' + state.bgMode);

    el.pixelGridBtn.classList.toggle('active', state.showPixelGrid);
    el.lbPixelGridBtn.classList.toggle('active', state.showPixelGrid);
    el.dprAlignBtn.classList.toggle('active', state.physicalDprAlign);
    el.lbDprAlignBtn.classList.toggle('active', state.physicalDprAlign);
  }

  function saveUiPrefs() {
    rpc('updateUiPrefs', {
      previewPanelWidth: Math.round(state.previewPanelWidth),
      previewBackground: state.bgMode,
      showPixelGrid: state.showPixelGrid,
      physicalDprAlign: state.physicalDprAlign
    }).catch(() => {});
  }

  function setCanvasBackground(bg) {
    if (!bg) return;
    state.bgMode = bg;
    syncPreviewPrefButtons();
    saveUiPrefs();
  }

  function toggleDprAlign() {
    state.physicalDprAlign = !state.physicalDprAlign;
    syncPreviewPrefButtons();
    applyPreviewTransform(false);
    if (state.lightboxOpen) applyPreviewTransform(true);
    saveUiPrefs();
  }

  function togglePixelGrid() {
    const activeIsLightbox = state.lightboxOpen;
    const hasVisibleViewer = !!state.selectedAssetId && (activeIsLightbox || !state.previewCollapsed);
    const canShowNow = hasVisibleViewer ? isGridVisibleForViewer(activeIsLightbox) : false;

    if (state.showPixelGrid && (!hasVisibleViewer || canShowNow)) {
      state.showPixelGrid = false;
    } else {
      state.showPixelGrid = true;
      if (hasVisibleViewer && !canShowNow) {
        if (activeIsLightbox) {
          state.lbZoomMode = 4;
          state.lbPanX = 0;
          state.lbPanY = 0;
          syncZoomButtons(el.lbZoomButtons, 4);
        } else {
          state.zoomMode = 4;
          state.panX = 0;
          state.panY = 0;
          syncZoomButtons(el.zoomButtons, 4);
        }
        showToast('已切换至 4× 显示像素网格');
      }
    }

    syncPreviewPrefButtons();
    applyPreviewTransform(false);
    if (state.lightboxOpen) applyPreviewTransform(true);
    saveUiPrefs();
  }

  function replayAnimation() {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (!asset) return;
    resetAnimPauseState();
    state.animNonce++;
    syncAnimPauseUi();
    applyAssetDisplay(asset, { forceReload: true });
    showToast('已重置动图到第 1 帧');
  }

  // Zoom, background & toggle bindings
  el.zoomButtons.addEventListener('click', (e) => {
    const btn = e.target.closest('.mini-btn');
    if (!btn) return;
    state.zoomMode = btn.dataset.zoom === 'fit' ? 'fit' : Number(btn.dataset.zoom);
    state.panX = 0;
    state.panY = 0;
    syncZoomButtons(el.zoomButtons, state.zoomMode);
    applyPreviewTransform(false);
  });

  el.lbZoomButtons.addEventListener('click', (e) => {
    const btn = e.target.closest('.mini-btn');
    if (!btn) return;
    setLightboxZoom(btn.dataset.zoom === 'fit' ? 'fit' : Number(btn.dataset.zoom));
  });

  function setLightboxZoom(mode) {
    state.lbZoomMode = mode;
    state.lbPanX = 0;
    state.lbPanY = 0;
    syncZoomButtons(el.lbZoomButtons, mode);
    applyPreviewTransform(true);
  }

  el.bgButtons.addEventListener('click', (e) => {
    const btn = e.target.closest('.bg-btn');
    if (btn) setCanvasBackground(btn.dataset.bg);
  });

  el.lbBgButtons.addEventListener('click', (e) => {
    const btn = e.target.closest('.swatch-btn');
    if (btn) setCanvasBackground(btn.dataset.bg);
  });

  el.dprAlignBtn.addEventListener('click', toggleDprAlign);
  el.lbDprAlignBtn.addEventListener('click', toggleDprAlign);
  el.pixelGridBtn.addEventListener('click', togglePixelGrid);
  el.lbPixelGridBtn.addEventListener('click', togglePixelGrid);
  el.pauseAnimBtn.addEventListener('click', toggleAnimPause);
  el.lbPauseAnimBtn.addEventListener('click', toggleAnimPause);
  el.resetAnimBtn.addEventListener('click', replayAnimation);
  el.lbResetAnimBtn.addEventListener('click', replayAnimation);

  el.smartKeyBtn.addEventListener('click', () => setSmartKeyEnabled(!state.smartKeyEnabled));
  el.lbSmartKeyBtn.addEventListener('click', () => setSmartKeyEnabled(!state.smartKeyEnabled));
  el.smartKeyTolButtons.addEventListener('click', (e) => {
    const btn = e.target.closest('.tol-btn');
    if (btn && !btn.disabled && btn.dataset.tol) setSmartKeyTolerance(btn.dataset.tol);
  });
  el.lbSmartKeyTolButtons.addEventListener('click', (e) => {
    const btn = e.target.closest('.tol-btn');
    if (btn && !btn.disabled && btn.dataset.tol) setSmartKeyTolerance(btn.dataset.tol);
  });

  // Wheel zoom + Drag pan on stage (shared for preview & lightbox)
  const ZOOM_STEPS = [0.5, 1, 2, 3, 4, 6, 8, 12, 16];
  function bindStageInteraction(stageEl, isLightbox) {
    let dragging = false;
    let startX = 0;
    let startY = 0;
    let initPanX = 0;
    let initPanY = 0;

    stageEl.addEventListener('wheel', (e) => {
      e.preventDefault();
      const imgEl = isLightbox ? el.lbImage : el.previewImage;
      const curMode = isLightbox ? state.lbZoomMode : state.zoomMode;
      const dpr = window.devicePixelRatio || 1;
      const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
      const curEff = curMode === 'fit'
        ? computeEffectiveScale(stageEl, imgEl, 'fit', asset) * (state.physicalDprAlign ? dpr : 1)
        : Number(curMode);

      let nextZoom;
      if (e.deltaY < 0) {
        nextZoom = ZOOM_STEPS.find((z) => z > curEff + 0.05) || ZOOM_STEPS[ZOOM_STEPS.length - 1];
      } else {
        const rev = [...ZOOM_STEPS].reverse();
        nextZoom = rev.find((z) => z < curEff - 0.05) || ZOOM_STEPS[0];
      }

      if (isLightbox) {
        state.lbZoomMode = nextZoom;
        syncZoomButtons(el.lbZoomButtons, nextZoom);
      } else {
        state.zoomMode = nextZoom;
        syncZoomButtons(el.zoomButtons, nextZoom);
      }
      applyPreviewTransform(isLightbox);
    }, { passive: false });

    stageEl.addEventListener('mousedown', (e) => {
      if (e.button !== 0) return;
      dragging = true;
      startX = e.clientX;
      startY = e.clientY;
      initPanX = isLightbox ? state.lbPanX : state.panX;
      initPanY = isLightbox ? state.lbPanY : state.panY;
    });

    window.addEventListener('mousemove', (e) => {
      if (!dragging) return;
      if (isLightbox) {
        state.lbPanX = initPanX + (e.clientX - startX);
        state.lbPanY = initPanY + (e.clientY - startY);
      } else {
        state.panX = initPanX + (e.clientX - startX);
        state.panY = initPanY + (e.clientY - startY);
      }
      applyPreviewTransform(isLightbox);
    });

    window.addEventListener('mouseup', () => { dragging = false; });

    stageEl.addEventListener('dblclick', () => {
      if (!isLightbox) {
        openLightbox();
      } else {
        setLightboxZoom('fit');
      }
    });
  }

  bindStageInteraction(el.previewStage, false);
  bindStageInteraction(el.lbStage, true);

  // ---------------- Lightbox & Asset Stepping ----------------
  function openLightbox() {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (!asset) return;
    state.lightboxOpen = true;
    state.lbZoomMode = 'fit';
    state.lbPanX = 0;
    state.lbPanY = 0;

    el.lbTitle.textContent = truncateMiddle(asset.relativePath, 54);
    el.lbTitle.title = asset.relativePath;
    el.lbMeta.textContent = `${asset.width}×${asset.height} · ${asset.format}${asset.isAnimated ? ` · ${asset.frameCount}帧` : ''}`;
    el.lbResetAnimBtn.classList.toggle('hidden', !asset.isAnimated);

    if (asset.docDescription) {
      el.lbFooterDesc.textContent = asset.docDescription;
      el.lbFooterDescWrap.classList.remove('hidden');
    } else {
      el.lbFooterDescWrap.classList.add('hidden');
    }

    el.lightbox.classList.remove('hidden');
    updateNavigationCounters();
    syncZoomButtons(el.lbZoomButtons, 'fit');
    syncPreviewPrefButtons();
    syncSmartKeyControls();
    syncAnimPauseUi();
    renderSmartKeyStatusBadges();

    if (asset.isAnimated) {
      el.lbImage.src = (isAnimPaused() && state.animFrozenUrl)
        ? state.animFrozenUrl
        : assetRawUrl(asset, state.animNonce);
    } else if (state.smartKeyEnabled) {
      const cached = getCachedSmartKey(smartKeyCacheKey(asset, state.smartKeyTolerance));
      if (cached) {
        el.lbImage.src = cached.objectUrl || assetRawUrl(asset);
      } else {
        applyAssetDisplay(asset);
      }
    } else {
      el.lbImage.src = assetRawUrl(asset);
    }

    requestAnimationFrame(() => applyPreviewTransform(true));
  }

  function closeLightbox() {
    state.lightboxOpen = false;
    el.lightbox.classList.add('hidden');
  }

  function stepSelectedAsset(delta) {
    if (!state.filteredAssets.length) return;
    const idx = state.selectedAssetId
      ? state.filteredAssets.findIndex((a) => a.id === state.selectedAssetId)
      : -1;
    const nextIdx = idx < 0
      ? (delta >= 0 ? 0 : state.filteredAssets.length - 1)
      : (idx + delta + state.filteredAssets.length) % state.filteredAssets.length;
    const nextAsset = state.filteredAssets[nextIdx];
    selectAsset(nextAsset.id);
    scrollSelectedCardIntoView(nextAsset.id);
    if (state.lightboxOpen) openLightbox();
  }

  el.prevAssetBtn.addEventListener('click', () => stepSelectedAsset(-1));
  el.nextAssetBtn.addEventListener('click', () => stepSelectedAsset(1));
  el.closePreviewBtn.addEventListener('click', () => setPreviewCollapsed(true));
  el.closeEmptyPreviewBtn.addEventListener('click', () => setPreviewCollapsed(true));
  el.togglePreviewBtn.addEventListener('click', () => setPreviewCollapsed(!state.previewCollapsed));

  el.lightboxBtn.addEventListener('click', openLightbox);
  el.lbCloseBtn.addEventListener('click', closeLightbox);
  el.lbPrevBtn.addEventListener('click', () => stepSelectedAsset(-1));
  el.lbNextBtn.addEventListener('click', () => stepSelectedAsset(1));
  el.lbLocateBtn.addEventListener('click', () => {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset) locatePath(asset.absolutePath);
  });

  // ---------------- File Actions & Clipboard ----------------
  function locatePath(path) {
    rpc('locateFile', { path })
      .then((r) => showToast(r.message || '已定位文件'))
      .catch((err) => showToast('定位失败：' + err.message));
  }

  let copyFeedbackTimer = null;
  function flashCopyButtonSuccess() {
    el.actCopyPathBtn.classList.add('copied');
    el.copyBtnIcon.outerHTML = ICONS.check.replace('<svg ', '<svg id="copyBtnIcon" ');
    el.copyBtnIcon = $('copyBtnIcon');
    el.copyBtnText.textContent = '已复制';
    clearTimeout(copyFeedbackTimer);
    copyFeedbackTimer = setTimeout(() => {
      el.actCopyPathBtn.classList.remove('copied');
      el.copyBtnIcon.outerHTML = ICONS.copy.replace('<svg ', '<svg id="copyBtnIcon" ');
      el.copyBtnIcon = $('copyBtnIcon');
      el.copyBtnText.textContent = '复制路径';
    }, 1200);
  }

  function copyString(text, label, withButtonFeedback = false) {
    const onDone = () => {
      showToast(`已复制${label}`);
      if (withButtonFeedback) flashCopyButtonSuccess();
    };
    rpc('copyText', { text })
      .then(onDone)
      .catch(() => {
        if (navigator.clipboard) navigator.clipboard.writeText(text).then(onDone);
      });
  }

  el.actLocateBtn.addEventListener('click', () => {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset) locatePath(asset.absolutePath);
  });

  el.actOpenFolderBtn.addEventListener('click', () => {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset) rpc('openFolder', { path: asset.absolutePath }).then((r) => showToast(r.message)).catch((err) => showToast(err.message));
  });

  el.actOpenDefaultBtn.addEventListener('click', () => {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset) rpc('openDefault', { path: asset.absolutePath }).then((r) => showToast(r.message)).catch((err) => showToast(err.message));
  });

  el.actCopyPathBtn.addEventListener('click', () => {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset) copyString(asset.absolutePath, '绝对路径', true);
  });

  el.metaAbsPath.addEventListener('click', () => {
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (asset) copyString(asset.absolutePath, '完整路径', true);
  });

  el.actCopyMenuBtn.addEventListener('click', (e) => {
    e.stopPropagation();
    el.copyMenu.classList.toggle('hidden');
  });

  el.copyMenu.addEventListener('click', (e) => {
    const btn = e.target.closest('button');
    if (!btn) return;
    el.copyMenu.classList.add('hidden');
    const asset = state.selectedAssetId ? state.assetsById.get(state.selectedAssetId) : null;
    if (!asset) return;

    if (btn.dataset.copy === 'abs') copyString(asset.absolutePath, '绝对路径', true);
    else if (btn.dataset.copy === 'rel') copyString(asset.projectRelativePath, '项目相对路径', true);
    else if (btn.dataset.copy === 'md') copyString(`![](${asset.projectRelativePath})`, ' Markdown 语法', true);
  });

  // ---------------- Sidebar Context Menu ----------------
  function openContextMenu(e, target) {
    e.preventDefault();
    state.ctxTarget = target;
    el.contextMenu.classList.remove('hidden');
    const x = Math.min(e.clientX, window.innerWidth - 214);
    const y = Math.min(e.clientY, window.innerHeight - 160);
    el.contextMenu.style.left = `${x}px`;
    el.contextMenu.style.top = `${y}px`;
  }

  el.contextMenu.addEventListener('click', (e) => {
    const btn = e.target.closest('button');
    if (!btn || !state.ctxTarget) return;
    el.contextMenu.classList.add('hidden');
    const t = state.ctxTarget;

    if (btn.dataset.ctx === 'open-folder') {
      rpc('openFolder', { path: t.absPath }).then((r) => showToast(r.message));
    } else if (btn.dataset.ctx === 'copy-path') {
      copyString(t.absPath, '目录路径');
    } else if (btn.dataset.ctx === 'open-doc') {
      selectProject(t.project, '', 'doc');
    } else if (btn.dataset.ctx === 'open-gallery') {
      selectProject(t.project, t.subfolder || '', 'gallery');
    }
  });

  document.addEventListener('click', () => {
    el.copyMenu.classList.add('hidden');
    el.contextMenu.classList.add('hidden');
  });

  // ---------------- Toolbar & Controls Events ----------------
  el.librarySelect.addEventListener('change', async () => {
    const path = el.librarySelect.value;
    if (!path) return;
    try {
      const res = await rpc('switchLibrary', { path });
      clearSmartKeyCache();
      applySettings(res.settings);
      applySnapshot(res.snapshot, false);
      showToast(`已切换资产库：${path}`);
    } catch (err) {
      showToast('切换失败：' + err.message);
    }
  });

  el.addLibraryBtn.addEventListener('click', async () => {
    try {
      const res = await rpc('addLibrary', {});
      if (res.cancelled) return;
      clearSmartKeyCache();
      applySettings(res.settings);
      applySnapshot(res.snapshot, false);
      showToast(`已添加并切换到：${res.settings.activeLibraryPath}`);
    } catch (err) {
      showToast('添加目录失败：' + err.message);
    }
  });

  el.removeLibraryBtn.addEventListener('click', async () => {
    const path = el.librarySelect.value;
    if (!path) return;
    try {
      const res = await rpc('removeLibrary', { path });
      clearSmartKeyCache();
      applySettings(res.settings);
      applySnapshot(res.snapshot, false);
      showToast('已从列表中移除该目录');
    } catch (err) {
      showToast(err.message);
    }
  });

  let searchTimer = null;
  function syncSearchAffordances() {
    const hasText = state.searchQuery.length > 0;
    el.clearSearchBtn.classList.toggle('hidden', !hasText);
    el.searchKbdHint.classList.toggle('hidden', hasText);
  }

  function onSearchOrFilterChanged() {
    const hasFilter = state.searchQuery.trim().length > 0 || state.filterType !== 'all';
    syncSearchAffordances();
    if (hasFilter && state.viewMode !== 'gallery') {
      state.viewMode = 'gallery';
      syncViewModeUi();
    }
    rebuildFilteredAssets();
    updateCenterHeader();
    updateNavigationCounters();
    if (state.viewMode === 'gallery') {
      el.galleryScrollContainer.scrollTop = 0;
      renderGallery(true);
    }
  }

  el.searchInput.addEventListener('input', () => {
    state.searchQuery = el.searchInput.value;
    syncSearchAffordances();
    clearTimeout(searchTimer);
    searchTimer = setTimeout(onSearchOrFilterChanged, 120);
  });

  el.clearSearchBtn.addEventListener('click', () => {
    el.searchInput.value = '';
    state.searchQuery = '';
    onSearchOrFilterChanged();
    el.searchInput.focus();
  });

  el.filterPills.addEventListener('click', (e) => {
    const pill = e.target.closest('.pill');
    if (!pill) return;
    state.filterType = pill.dataset.filter;
    for (const p of el.filterPills.querySelectorAll('.pill')) {
      p.classList.toggle('active', p === pill);
    }
    onSearchOrFilterChanged();
  });

  el.showHiddenToggle.addEventListener('change', async () => {
    el.showHiddenLabel.classList.toggle('active', el.showHiddenToggle.checked);
    try {
      const res = await rpc('setShowHidden', { show: el.showHiddenToggle.checked });
      applySettings(res.settings);
      applySnapshot(res.snapshot, true);
      showToast(el.showHiddenToggle.checked ? '已显示隐藏与忽略目录' : '已隐藏非美术与缓存目录');
    } catch (err) {
      showToast(err.message);
    }
  });

  el.refreshBtn.addEventListener('click', async () => {
    el.refreshBtn.disabled = true;
    try {
      const res = await rpc('refresh', {});
      applySnapshot(res.snapshot, true);
      showToast(`刷新完成（${res.snapshot.totalImages} 张图，${res.snapshot.scanElapsedMs} ms）`);
    } catch (err) {
      showToast('刷新失败：' + err.message);
    } finally {
      el.refreshBtn.disabled = false;
    }
  });

  el.viewModeSwitch.addEventListener('click', (e) => {
    const btn = e.target.closest('.seg-btn');
    if (!btn) return;
    state.viewMode = btn.dataset.mode;
    syncViewModeUi();
    if (state.viewMode === 'doc') {
      loadAndRenderDocument(false);
    } else {
      renderGallery(true);
    }
  });

  el.clearSubfolderBtn.addEventListener('click', () => {
    selectProject(state.selectedProject, '', 'gallery');
  });

  el.sortSelect.addEventListener('change', () => {
    state.sortBy = el.sortSelect.value;
    rebuildFilteredAssets();
    updateNavigationCounters();
    renderGallery(true);
  });

  el.groupByFolderToggle.addEventListener('change', () => {
    state.groupByFolder = el.groupByFolderToggle.checked;
    rebuildFilteredAssets();
    renderGallery(true);
  });

  el.densitySwitch.addEventListener('click', (e) => {
    const btn = e.target.closest('.seg-btn');
    if (!btn || !DENSITY_PRESETS[btn.dataset.density]) return;
    state.cardDensity = btn.dataset.density;
    writeLocalPref('meishu_density', state.cardDensity);
    applyLocalGalleryPrefs();
    renderGallery(true);
  });

  el.galleryBgSwatches.addEventListener('click', (e) => {
    const btn = e.target.closest('.swatch-btn');
    if (!btn || !btn.dataset.gbg) return;
    state.galleryBg = btn.dataset.gbg;
    writeLocalPref('meishu_gbg', state.galleryBg);
    applyLocalGalleryPrefs();
  });

  // ---------------- Resizable Right Splitter ----------------
  (() => {
    let dragging = false;
    let startX = 0;
    let startWidth = 420;

    el.rightSplitter.addEventListener('mousedown', (e) => {
      if (state.previewCollapsed) return;
      dragging = true;
      startX = e.clientX;
      startWidth = el.previewPane.getBoundingClientRect().width;
      el.rightSplitter.classList.add('dragging');
      document.body.style.cursor = 'col-resize';
    });

    window.addEventListener('mousemove', (e) => {
      if (!dragging) return;
      const nextWidth = clampPreviewWidth(startWidth - (e.clientX - startX));
      state.previewPanelWidth = nextWidth;
      el.previewPane.style.width = `${nextWidth}px`;
      if (state.viewMode === 'gallery') renderGallery(true);
      if (state.selectedAssetId) applyPreviewTransform(false);
    });

    window.addEventListener('mouseup', () => {
      if (!dragging) return;
      dragging = false;
      el.rightSplitter.classList.remove('dragging');
      document.body.style.cursor = '';
      saveUiPrefs();
    });
  })();

  // ---------------- Global Shortcuts & Resize ----------------
  function isTypingInField() {
    const a = document.activeElement;
    if (!a) return false;
    const tag = a.tagName;
    return tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT' || a.isContentEditable;
  }

  // Hold-to-Pause Ctrl detection for animated GIF/WebP (keydown = instant pause, keyup = resume)
  window.addEventListener('blur', cancelCtrlHoldPause);
  document.addEventListener('visibilitychange', () => {
    if (document.hidden) cancelCtrlHoldPause();
  });

  window.addEventListener('keydown', (e) => {
    if (e.key === 'Control') {
      if (e.altKey || e.shiftKey || e.metaKey) {
        cancelCtrlHoldPause();
        return;
      }
      if (!e.repeat && !isTypingInField()) {
        beginCtrlHoldPause();
      }
      return;
    }

    // Any non-Control key cancels hold-to-pause (protects Ctrl+F, Ctrl+C, Ctrl+A, etc.)
    cancelCtrlHoldPause();

    const lower = e.key.toLowerCase();

    if ((e.ctrlKey && lower === 'f') || (e.key === '/' && !isTypingInField())) {
      e.preventDefault();
      el.searchInput.focus();
      el.searchInput.select();
      return;
    }

    if (e.key === 'F5') {
      e.preventDefault();
      el.refreshBtn.click();
      return;
    }

    if (e.key === 'Escape') {
      if (state.lightboxOpen) closeLightbox();
      el.copyMenu.classList.add('hidden');
      el.contextMenu.classList.add('hidden');
      return;
    }

    if (state.lightboxOpen) {
      if (e.key === 'ArrowLeft') {
        e.preventDefault();
        stepSelectedAsset(-1);
      } else if (e.key === 'ArrowRight') {
        e.preventDefault();
        stepSelectedAsset(1);
      } else if (lower === 'f' || e.key === '0') {
        e.preventDefault();
        setLightboxZoom('fit');
      } else if (['1', '2', '4', '8'].includes(e.key)) {
        e.preventDefault();
        setLightboxZoom(Number(e.key));
      } else if (lower === 'g') {
        e.preventDefault();
        togglePixelGrid();
      }
      return;
    }

    // Outside lightbox: ArrowLeft / ArrowRight steps through filtered assets when an asset is selected
    if (!isTypingInField() && state.selectedAssetId && (e.key === 'ArrowLeft' || e.key === 'ArrowRight')) {
      e.preventDefault();
      stepSelectedAsset(e.key === 'ArrowLeft' ? -1 : 1);
    }
  });

  window.addEventListener('keyup', (e) => {
    if (e.key === 'Control') {
      cancelCtrlHoldPause();
    }
  });

  let resizeTimer = null;
  window.addEventListener('resize', () => {
    clearTimeout(resizeTimer);
    resizeTimer = setTimeout(() => {
      if (!state.previewCollapsed) {
        el.previewPane.style.width = `${clampPreviewWidth(state.previewPanelWidth)}px`;
      }
      if (state.viewMode === 'gallery') renderGallery(true);
      if (!state.previewCollapsed && state.selectedAssetId) applyPreviewTransform(false);
      if (state.lightboxOpen) applyPreviewTransform(true);
    }, 60);
  });

  // ---------------- Borderless Custom Window Chrome (WebView2 only) ----------------
  const TOPBAR_NO_DRAG_SELECTOR = 'button, input, select, a, label, [role="button"], .no-drag, #windowControls';

  function syncWindowMaximizedState(isMaximized) {
    state.isMaximized = Boolean(isMaximized);
    document.body.classList.toggle('window-maximized', state.isMaximized);
    if (!el.winMaxBtn) return;
    el.winMaxBtn.innerHTML = state.isMaximized ? ICONS.winRestore : ICONS.winMaximize;
    const label = state.isMaximized ? '向下还原' : '最大化';
    el.winMaxBtn.title = label;
    el.winMaxBtn.setAttribute('aria-label', label);
  }

  async function toggleWindowMaximize() {
    if (!isWebView2) return;
    try {
      const res = await rpc('windowToggleMaximize', {});
      if (res && typeof res.isMaximized === 'boolean') {
        syncWindowMaximizedState(res.isMaximized);
      }
    } catch {
      // Ignore transient IPC errors
    }
  }

  function initWindowChromeControls() {
    if (!isWebView2 || !el.windowControls || !el.topbar) return;

    el.topbar.classList.add('has-window-controls');
    el.windowControls.classList.remove('hidden');
    if (el.windowResizeHandles) {
      el.windowResizeHandles.classList.remove('hidden');
    }

    el.winMinBtn.addEventListener('click', () => {
      rpc('windowMinimize', {}).catch(() => {});
    });

    el.winMaxBtn.addEventListener('click', () => {
      toggleWindowMaximize();
    });

    el.winCloseBtn.addEventListener('click', () => {
      rpc('windowClose', {}).catch(() => {});
    });

    // Topbar drag (starts after >=4px movement so dblclick maximize is never swallowed)
    let dragPending = false;
    let dragStartX = 0;
    let dragStartY = 0;

    el.topbar.addEventListener('mousedown', (e) => {
      if (e.button !== 0) return;
      if (e.target.closest(TOPBAR_NO_DRAG_SELECTOR)) return;
      dragPending = true;
      dragStartX = e.clientX;
      dragStartY = e.clientY;
    });

    window.addEventListener('mousemove', (e) => {
      if (!dragPending) return;
      if ((e.buttons & 1) === 0) {
        dragPending = false;
        return;
      }
      if (Math.hypot(e.clientX - dragStartX, e.clientY - dragStartY) >= 4) {
        dragPending = false;
        rpc('windowDrag', {}).catch(() => {});
      }
    });

    const cancelPendingDrag = () => {
      dragPending = false;
    };
    window.addEventListener('mouseup', cancelPendingDrag);
    window.addEventListener('blur', cancelPendingDrag);

    el.topbar.addEventListener('dblclick', (e) => {
      if (e.button !== 0) return;
      if (e.target.closest(TOPBAR_NO_DRAG_SELECTOR)) return;
      dragPending = false;
      toggleWindowMaximize();
    });

    // Seamless Win32 edge/corner resize handles when normal (non-maximized)
    if (el.windowResizeHandles) {
      el.windowResizeHandles.addEventListener('mousedown', (e) => {
        if (e.button !== 0 || state.isMaximized) return;
        const edgeEl = e.target.closest('.win-resize-edge');
        if (!edgeEl || !edgeEl.dataset.edge) return;
        e.preventDefault();
        e.stopPropagation();
        rpc('windowResize', { edge: edgeEl.dataset.edge }).catch(() => {});
      });
    }

    rpc('getWindowState', {})
      .then((res) => {
        if (res && typeof res.isMaximized === 'boolean') {
          syncWindowMaximizedState(res.isMaximized);
        }
      })
      .catch(() => {});
  }

  // ---------------- Boot ----------------
  async function boot() {
    initWindowChromeControls();
    applyLocalGalleryPrefs();
    syncSmartKeyControls();
    syncAnimPauseUi();
    setPreviewCollapsed(true, { skipLayout: true });
    try {
      const data = await rpc('getState', {});
      applySettings(data.settings);
      applySnapshot(data.snapshot, false);
      selectProject('__root__', '', data.snapshot.hasRootDoc ? 'doc' : 'gallery');
    } catch (err) {
      el.docContent.innerHTML = `<div class="empty-state">初始化失败：${escapeHtml(err.message)}</div>`;
    }
  }

  boot();
})();
