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
    winRestore: '<svg class="win-ico" width="10" height="10" viewBox="0 0 10 10" fill="none" stroke="currentColor" stroke-width="1" aria-hidden="true"><rect x="0.5" y="2.5" width="7" height="7" /><path d="M2.5 2.5V0.5H9.5V7.5H7.5" /></svg>',
    trash: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 4.5h10M6 4.5V3.25a.75.75 0 0 1 .75-.75h2.5a.75.75 0 0 1 .75.75V4.5M5 4.5l.5 8.25a1 1 0 0 0 1 .75h3a1 1 0 0 0 1-.75L11 4.5"/></svg>',
    related: '<svg class="ico" width="13" height="13" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="6.5" cy="5.5" r="2.5"/><path d="M2.5 13c0-2.1 1.8-3.5 4-3.5s4 1.4 4 3.5"/><circle cx="11.75" cy="6.25" r="1.75"/><path d="M10.8 10.2c1.6.2 2.9 1.2 2.9 2.8"/></svg>'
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
      if (msg && msg.event === 'colorIndexUpdated') {
        handleColorIndexBatchUpdate(msg);
        return;
      }
      if (msg && msg.event === 'visualIndexUpdated') {
        handleVisualIndexStatusUpdate(msg);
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
    projectsByKey: new Map(),
    projectsByName: new Map(),
    librariesByRoot: new Map(),

    selectedProject: '__root__', // '__root__' | '__root__|<rootPath>' | projectKey
    selectedSubfolder: '',       // '' or subfolder relPath
    viewMode: 'gallery',
    searchQuery: '',
    filterType: 'all',           // 'all'|'PNG'|'GIF'|'WEBP'|'animated'|'JPG'
    colorFilterHex: null,        // null or '#RRGGBB'
    colorSimilarity: Math.max(50, Math.min(95, Number(readLocalPref('meishu_color_sim', '75')) || 75)),
    colorPickerHsv: { h: 2, s: 0.77, v: 0.9 },
    sortBeforeColorFilter: null,
    colorScores: new Map(),      // assetId -> { score, matchPct, bestHex }
    colorIndex: { indexed: 0, total: 0, isIndexing: false, scanVersion: 0 },
    relatedSourceId: null,
    relatedMode: 'balanced',     // 'balanced' | 'visual' | 'recolor' | 'strict'
    relatedScope: 'all',         // 'all' | 'project' | 'external'
    relatedThreshold: 46,
    relatedScores: new Map(),    // assetId -> { score, matchPct, tags }
    relatedLoading: false,
    sortBeforeRelated: null,
    visualIndex: { indexed: 0, total: 0, isIndexing: false, scanVersion: 0 },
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
    libraryPickerBtn: $('libraryPickerBtn'),
    libraryPickerLabel: $('libraryPickerLabel'),
    libraryPopover: $('libraryPopover'),
    showAllLibrariesBtn: $('showAllLibrariesBtn'),
    libraryPopoverList: $('libraryPopoverList'),
    addLibraryBtn: $('addLibraryBtn'),
    searchInput: $('searchInput'),
    searchKbdHint: $('searchKbdHint'),
    clearSearchBtn: $('clearSearchBtn'),
    filterSelect: $('filterSelect'),
    colorFilterBtn: $('colorFilterBtn'),
    colorFilterSwatch: $('colorFilterSwatch'),
    colorFilterLabel: $('colorFilterLabel'),
    colorFilterTolBadge: $('colorFilterTolBadge'),
    colorFilterClearBtn: $('colorFilterClearBtn'),
    colorPopover: $('colorPopover'),
    colorPopMatchCount: $('colorPopMatchCount'),
    colorPopoverResetBtn: $('colorPopoverResetBtn'),
    colorPresetGrid: $('colorPresetGrid'),
    colorSvCanvas: $('colorSvCanvas'),
    colorSvCursor: $('colorSvCursor'),
    colorHueSlider: $('colorHueSlider'),
    colorPreviewChip: $('colorPreviewChip'),
    colorHexInput: $('colorHexInput'),
    colorEyedropperBtn: $('colorEyedropperBtn'),
    colorSimilaritySlider: $('colorSimilaritySlider'),
    colorSimilarityValue: $('colorSimilarityValue'),
    colorIndexProgress: $('colorIndexProgress'),
    colorIndexProgressText: $('colorIndexProgressText'),
    colorIndexProgressPct: $('colorIndexProgressPct'),
    colorIndexBarFill: $('colorIndexBarFill'),
    relatedFilterWrap: $('relatedFilterWrap'),
    relatedFilterBtn: $('relatedFilterBtn'),
    relatedFilterThumb: $('relatedFilterThumb'),
    relatedFilterLabel: $('relatedFilterLabel'),
    relatedFilterCountBadge: $('relatedFilterCountBadge'),
    relatedFilterClearBtn: $('relatedFilterClearBtn'),
    relatedPopover: $('relatedPopover'),
    relatedPopMatchCount: $('relatedPopMatchCount'),
    relatedPopoverResetBtn: $('relatedPopoverResetBtn'),
    relatedSourceThumb: $('relatedSourceThumb'),
    relatedSourceName: $('relatedSourceName'),
    relatedSourceProject: $('relatedSourceProject'),
    relatedModeGrid: $('relatedModeGrid'),
    relatedScopeRow: $('relatedScopeRow'),
    relatedThresholdSlider: $('relatedThresholdSlider'),
    relatedThresholdValue: $('relatedThresholdValue'),
    visualIndexProgress: $('visualIndexProgress'),
    visualIndexProgressText: $('visualIndexProgressText'),
    visualIndexProgressPct: $('visualIndexProgressPct'),
    visualIndexBarFill: $('visualIndexBarFill'),
    showHiddenLabel: $('showHiddenLabel'),
    showHiddenToggle: $('showHiddenToggle'),
    refreshBtn: $('refreshBtn'),
    statusBadge: $('statusBadge'),
    togglePreviewBtn: $('togglePreviewBtn'),
    sidebarStats: $('sidebarStats'),
    allFilesBtn: $('allFilesBtn'),
    allFilesCount: $('allFilesCount'),
    projectTree: $('projectTree'),

    currentViewTitle: $('currentViewTitle'),
    currentViewMeta: $('currentViewMeta'),
    currentViewSubtitle: $('currentViewSubtitle'),
    subfolderBreadcrumb: $('subfolderBreadcrumb'),
    subfolderBreadcrumbText: $('subfolderBreadcrumbText'),
    clearSubfolderBtn: $('clearSubfolderBtn'),
    sortSelect: $('sortSelect'),
    groupSelect: $('groupSelect'),
    densitySelect: $('densitySelect'),
    galleryBgSelect: $('galleryBgSelect'),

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
    actFindRelatedBtn: $('actFindRelatedBtn'),
    actOpenFolderBtn: $('actOpenFolderBtn'),
    actOpenDefaultBtn: $('actOpenDefaultBtn'),
    actCopyPathBtn: $('actCopyPathBtn'),
    copyBtnIcon: $('copyBtnIcon'),
    copyBtnText: $('copyBtnText'),
    actCopyMenuBtn: $('actCopyMenuBtn'),
    copyMenu: $('copyMenu'),

    metaFileName: $('metaFileName'),
    metaDecodeError: $('metaDecodeError'),
    metaPaletteSection: $('metaPaletteSection'),
    metaPaletteBar: $('metaPaletteBar'),
    metaPaletteChips: $('metaPaletteChips'),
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
    lbFindRelatedBtn: $('lbFindRelatedBtn'),
    lbLocateBtn: $('lbLocateBtn'),
    lbCloseBtn: $('lbCloseBtn'),
    lbStage: $('lbStage'),
    lbTransform: $('lbTransform'),
    lbImage: $('lbImage'),
    lbPixelGrid: $('lbPixelGrid'),
    lbFooter: $('lbFooter'),
    lbSmartKeyStatusBadge: $('lbSmartKeyStatusBadge'),
    lbAnimPausedBadge: $('lbAnimPausedBadge'),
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

  function getFolderBaseName(path) {
    const clean = String(path || '').replace(/[\\/]+$/, '');
    const idx = Math.max(clean.lastIndexOf('\\'), clean.lastIndexOf('/'));
    return idx >= 0 ? clean.slice(idx + 1) : clean;
  }

  function isRootScope(key) {
    return key === '__root__' || (typeof key === 'string' && key.startsWith('__root__|'));
  }

  function getRootScopePath(key) {
    return typeof key === 'string' && key.startsWith('__root__|') ? key.slice('__root__|'.length) : '';
  }

  function getLibrarySummary(rootPath) {
    return state.librariesByRoot.get(String(rootPath || '').toLowerCase()) || null;
  }

  function resolveProject(keyOrName) {
    if (!keyOrName || isRootScope(keyOrName)) return null;
    return state.projectsByKey.get(keyOrName) || state.projectsByName.get(keyOrName) || null;
  }

  function shouldShowCardSubpath() {
    if (isRootScope(state.selectedProject)) return true;
    return state.filteredAssets.some((a) => a.subfolder && a.subfolder !== state.selectedSubfolder);
  }

  function getCardSubpathLabel(asset) {
    const multiLib = (state.snapshot?.libraries?.length || 0) > 1;
    if (state.selectedProject === '__root__') {
      const libPrefix = multiLib && asset.libraryName ? `${asset.libraryName} / ` : '';
      return asset.subfolder ? `${libPrefix}${asset.projectName} / ${asset.subfolder}` : `${libPrefix}${asset.projectName}`;
    }
    if (isRootScope(state.selectedProject)) {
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

    if (el.filterSelect) el.filterSelect.value = state.filterType;
    if (el.sortSelect) el.sortSelect.value = state.sortBy;
    if (el.groupSelect) el.groupSelect.value = state.groupByFolder ? 'folder' : 'flat';
    if (el.densitySelect) el.densitySelect.value = state.cardDensity;
    if (el.galleryBgSelect) el.galleryBgSelect.value = state.galleryBg;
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
    state.projectsByKey.clear();
    state.projectsByName.clear();
    state.librariesByRoot.clear();

    for (const lib of snapshot.libraries || []) {
      state.librariesByRoot.set((lib.rootPath || '').toLowerCase(), lib);
    }
    for (const a of snapshot.assets || []) {
      state.assetsById.set(a.id, a);
    }
    syncColorIndexFromSnapshot(snapshot);
    for (const p of snapshot.projects || []) {
      const key = p.key || p.name;
      state.projectsByKey.set(key, p);
      if (!state.projectsByName.has(p.name)) {
        state.projectsByName.set(p.name, p);
      }
    }

    const libCount = (snapshot.libraries || []).length;
    el.statusBadge.textContent = `${snapshot.totalImages} 图 · ${snapshot.totalAnimated} 动图 · ${snapshot.scanElapsedMs}ms`;
    el.sidebarStats.textContent = libCount > 1
      ? `${libCount} 目录 · ${(snapshot.projects || []).length} 项目`
      : `${(snapshot.projects || []).length} 项目`;

    let selectionValid = state.selectedProject === '__root__';
    if (!selectionValid && isRootScope(state.selectedProject)) {
      selectionValid = !!getLibrarySummary(getRootScopePath(state.selectedProject));
    } else if (!selectionValid) {
      selectionValid = !!resolveProject(state.selectedProject);
    }

    if (!preserveSelection || !selectionValid) {
      const firstProj = (snapshot.projects || [])[0];
      state.selectedProject = firstProj ? (firstProj.key || firstProj.name) : '__root__';
      state.selectedSubfolder = '';
    }

    renderProjectTree();
    rebuildFilteredAssets();
    updateCenterHeader();
    renderGallery(true);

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

  function getActiveLibrariesFromSettings(settings) {
    if (settings && Array.isArray(settings.activeLibraries) && settings.activeLibraries.length > 0) {
      return settings.activeLibraries;
    }
    if (settings && settings.activeLibraryPath) {
      return [settings.activeLibraryPath];
    }
    return [];
  }

  function renderLibraryPopover() {
    const settings = state.settings;
    if (!settings) return;

    const libraries = settings.libraries || [];
    const activeLibs = getActiveLibrariesFromSettings(settings);
    const activeSet = new Set(activeLibs.map((p) => p.toLowerCase()));

    if (activeLibs.length <= 1) {
      el.libraryPickerLabel.textContent = activeLibs[0] || '未选择目录';
      el.libraryPickerBtn.title = activeLibs[0] || '选择资产库根目录';
    } else {
      el.libraryPickerLabel.textContent = `${activeLibs.length} 个目录共同显示`;
      el.libraryPickerBtn.title = activeLibs.join('\n');
    }

    el.showAllLibrariesBtn.disabled = libraries.length <= 1 || activeLibs.length >= libraries.length;

    const frag = document.createDocumentFragment();
    for (const libPath of libraries) {
      const isChecked = activeSet.has(libPath.toLowerCase());
      const row = document.createElement('div');
      row.className = 'library-pop-row' + (isChecked ? ' active' : '');

      const checkLabel = document.createElement('label');
      checkLabel.className = 'library-pop-check';
      checkLabel.title = isChecked ? '取消勾选以隐藏该目录' : '勾选以共同显示该目录';
      const cb = document.createElement('input');
      cb.type = 'checkbox';
      cb.checked = isChecked;
      cb.dataset.libToggle = libPath;
      checkLabel.appendChild(cb);

      const info = document.createElement('div');
      info.className = 'library-pop-info';
      info.dataset.libToggleTarget = libPath;
      info.innerHTML = `
        <div class="library-pop-name" title="${escapeHtml(libPath)}">${escapeHtml(getFolderBaseName(libPath))}</div>
        <div class="library-pop-path" title="${escapeHtml(libPath)}">${escapeHtml(libPath)}</div>
      `;

      const actions = document.createElement('div');
      actions.className = 'library-pop-actions';

      if (libraries.length > 1) {
        const soloBtn = document.createElement('button');
        soloBtn.type = 'button';
        soloBtn.className = 'mini-btn library-pop-solo';
        soloBtn.dataset.libSolo = libPath;
        soloBtn.title = '仅显示此目录';
        soloBtn.textContent = '仅看';
        actions.appendChild(soloBtn);

        const removeBtn = document.createElement('button');
        removeBtn.type = 'button';
        removeBtn.className = 'icon-btn library-pop-remove';
        removeBtn.dataset.libRemove = libPath;
        removeBtn.title = '从列表中移除（不删除磁盘文件）';
        removeBtn.setAttribute('aria-label', '移除目录');
        removeBtn.innerHTML = ICONS.trash;
        actions.appendChild(removeBtn);
      }

      row.appendChild(checkLabel);
      row.appendChild(info);
      row.appendChild(actions);
      frag.appendChild(row);
    }

    el.libraryPopoverList.innerHTML = '';
    el.libraryPopoverList.appendChild(frag);
  }

  function applySettings(settings) {
    state.settings = settings;
    el.showHiddenToggle.checked = !!settings.showHiddenDirectories;
    el.showHiddenLabel.classList.toggle('active', !!settings.showHiddenDirectories);

    renderLibraryPopover();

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
    const scrollTopGallery = el.galleryScrollContainer.scrollTop;
    applySnapshot(snapshot, true);
    el.galleryScrollContainer.scrollTop = scrollTopGallery;
    showToast(`已自动增量刷新（${snapshot.totalImages} 张图）`);
  }

  // ---------------- Sidebar Project Tree ----------------
  function renderProjectTree() {
    const snap = state.snapshot;
    if (!snap) return;
    if (el.allFilesBtn) {
      el.allFilesBtn.classList.toggle('active', state.selectedProject === '__root__');
    }
    if (el.allFilesCount) {
      el.allFilesCount.textContent = String(snap.totalImages || 0);
    }
    const frag = document.createDocumentFragment();
    const libs = snap.libraries && snap.libraries.length > 0
      ? snap.libraries
      : [{ rootPath: snap.rootPath, name: getFolderBaseName(snap.rootPath), imageCount: snap.totalImages }];
    const multiLib = libs.length > 1;

    const projects = snap.projects || [];

    for (const lib of libs) {
      if (multiLib) {
        const divider = document.createElement('div');
        divider.className = 'library-divider';
        const libKey = `__root__|${lib.rootPath}`;
        const isLibSelected = state.selectedProject === libKey;

        const divRow = document.createElement('div');
        divRow.className = 'library-divider-row' + (isLibSelected ? ' active' : '');
        divRow.title = `点击查看此目录：${lib.rootPath}`;
        divRow.innerHTML = `
          ${ICONS.folder}
          <span class="library-divider-title">${escapeHtml(lib.name)}</span>
          <span class="tree-count">${lib.imageCount}</span>
        `;
        divRow.addEventListener('click', () => selectProject(libKey, ''));
        divRow.addEventListener('contextmenu', (e) => openContextMenu(e, { project: libKey, subfolder: '', absPath: lib.rootPath }));
        divider.appendChild(divRow);

        const divPath = document.createElement('div');
        divPath.className = 'library-divider-path';
        divPath.title = lib.rootPath;
        divPath.textContent = lib.rootPath;
        divider.appendChild(divPath);

        frag.appendChild(divider);
      }

      const libProjects = multiLib
        ? projects.filter((p) => (p.libraryRoot || '').toLowerCase() === (lib.rootPath || '').toLowerCase())
        : projects;

      for (const proj of libProjects) {
        const projKey = proj.key || proj.name;
        const node = document.createElement('div');
        node.className = 'tree-node';

        const isSelected = state.selectedProject === projKey && !state.selectedSubfolder;
        const hasSubs = (proj.subfolders || []).length > 0;
        const isExpanded = state.expandedProjects.has(projKey);

        const row = document.createElement('div');
        row.className = 'tree-row' + (isSelected ? ' active' : '');

        const caret = document.createElement('span');
        caret.className = 'tree-caret-slot' + (hasSubs ? ' clickable' : '');
        if (hasSubs) {
          caret.innerHTML = isExpanded ? ICONS.chevronDown : ICONS.chevronRight;
          caret.title = isExpanded ? '收起子目录' : '展开子目录';
          caret.addEventListener('click', (e) => {
            e.stopPropagation();
            if (state.expandedProjects.has(projKey)) state.expandedProjects.delete(projKey);
            else state.expandedProjects.add(projKey);
            renderProjectTree();
          });
        }

        const main = document.createElement('div');
        main.className = 'tree-main';
        const badgeHtml = proj.isHiddenOrIgnored
          ? '<span class="tree-micro hidden-tag">隐藏</span>'
          : '';

        main.innerHTML = `
          <div class="tree-top">
            <span class="tree-name" title="${escapeHtml(proj.name)}">${escapeHtml(proj.name)}</span>
            ${badgeHtml}
            <span class="tree-count">${proj.imageCount}</span>
          </div>
        `;

        row.appendChild(caret);
        row.appendChild(main);
        row.addEventListener('click', () => selectProject(projKey, ''));
        row.addEventListener('contextmenu', (e) => openContextMenu(e, { project: projKey, subfolder: '', absPath: proj.absolutePath }));
        node.appendChild(row);

        if (hasSubs && isExpanded) {
          const childrenWrap = document.createElement('div');
          childrenWrap.className = 'tree-children';
          renderSubfolderNodes(childrenWrap, proj, proj.subfolders);
          node.appendChild(childrenWrap);
        }

        frag.appendChild(node);
      }
    }

    el.projectTree.innerHTML = '';
    el.projectTree.appendChild(frag);
  }

  function renderSubfolderNodes(container, proj, folders) {
    const projKey = proj.key || proj.name;
    for (const f of folders) {
      const subRow = document.createElement('div');
      const active = state.selectedProject === projKey && state.selectedSubfolder === f.relativePath;
      subRow.className = 'subfolder-row' + (active ? ' active' : '');
      subRow.innerHTML = `
        ${ICONS.folder}
        <span class="subfolder-name" title="${escapeHtml(f.relativePath)}">${escapeHtml(f.name)}</span>
        <span class="tree-count">${f.imageCount}</span>
      `;
      subRow.addEventListener('click', (e) => {
        e.stopPropagation();
        selectProject(projKey, f.relativePath, 'gallery');
      });
      subRow.addEventListener('contextmenu', (e) => openContextMenu(e, { project: projKey, subfolder: f.relativePath, absPath: f.absolutePath }));
      container.appendChild(subRow);

      if (f.children && f.children.length > 0) {
        const nested = document.createElement('div');
        nested.className = 'tree-children';
        renderSubfolderNodes(nested, proj, f.children);
        container.appendChild(nested);
      }
    }
  }

  function selectProject(projectKey, subfolder = '') {
    const resolvedProj = resolveProject(projectKey);
    const normalizedKey = resolvedProj ? (resolvedProj.key || resolvedProj.name) : projectKey;

    state.selectedProject = normalizedKey;
    state.selectedSubfolder = subfolder;
    state.viewMode = 'gallery';
    if (!isRootScope(normalizedKey) && subfolder) {
      state.expandedProjects.add(normalizedKey);
    }

    syncViewModeUi();
    renderProjectTree();
    rebuildFilteredAssets();
    updateCenterHeader();
    updateNavigationCounters();

    el.galleryScrollContainer.scrollTop = 0;
    renderGallery(true);

    if (state.colorIndex.isIndexing) {
      rpc('prioritizeColorIndex', { projectKey: normalizedKey }).catch(() => {});
    }
  }

  function syncViewModeUi() {
    el.galleryView.classList.remove('hidden');
  }

  function updateCenterHeader() {
    const snap = state.snapshot;
    if (!snap) return;
    const multiLib = (snap.libraries?.length || 0) > 1;

    if (state.selectedProject === '__root__') {
      el.currentViewTitle.textContent = state.relatedSourceId
        ? '相关角色（跨目录）'
        : (multiLib ? `全部图片 (${snap.libraries.length})` : '全部图片');
      el.currentViewSubtitle.textContent = snap.rootPath;
      const fmtText = formatCountsSummary(snap.formatCounts);
      el.currentViewMeta.textContent = `${state.filteredAssets.length} / ${snap.totalImages} 张${fmtText ? ' · ' + fmtText : ''}`;
    } else if (isRootScope(state.selectedProject)) {
      const lib = getLibrarySummary(getRootScopePath(state.selectedProject));
      el.currentViewTitle.textContent = lib ? `${lib.name} 总览` : '目录总览';
      el.currentViewSubtitle.textContent = lib?.rootPath || '';
      const fmtText = lib ? formatCountsSummary(lib.formatCounts) : '';
      el.currentViewMeta.textContent = lib
        ? `${state.filteredAssets.length} / ${lib.imageCount} 张${fmtText ? ' · ' + fmtText : ''}`
        : `${state.filteredAssets.length} 张`;
    } else {
      const proj = resolveProject(state.selectedProject);
      el.currentViewTitle.textContent = proj ? proj.name : state.selectedProject;
      const prefix = multiLib && proj?.libraryName ? `[${proj.libraryName}] ` : '';
      el.currentViewSubtitle.textContent = prefix + (proj?.absolutePath || '');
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
    const targetLibRoot = isRootScope(projKey) ? getRootScopePath(projKey).toLowerCase() : '';
    const multiLib = (snap.libraries?.length || 0) > 1;
    const colorCtx = state.colorFilterHex ? buildColorFilterContext(state.colorFilterHex, state.colorSimilarity) : null;
    state.colorScores.clear();

    const list = snap.assets.filter((a) => {
      if (projKey !== '__root__') {
        if (targetLibRoot) {
          if ((a.libraryRoot || '').toLowerCase() !== targetLibRoot) return false;
        } else {
          const aKey = a.projectKey || a.projectName;
          if (aKey !== projKey && a.projectName !== projKey) return false;
        }
      }
      if (sub) {
        if (a.subfolder !== sub && !a.subfolder.startsWith(sub + '/')) return false;
      }
      if (filter === 'animated') {
        if (!a.isAnimated) return false;
      } else if (filter !== 'all') {
        if (a.format !== filter) return false;
      }
      if (q) {
        const hay = `${a.fileName}\n${a.relativePath}\n${a.projectName}\n${a.libraryName || ''}`.toLowerCase();
        if (!hay.includes(q)) return false;
      }
      if (colorCtx) {
        const match = evaluateAssetColorMatch(a, colorCtx);
        if (!match) return false;
        state.colorScores.set(a.id, match);
      }
      if (state.relatedSourceId) {
        if (!state.relatedScores.has(a.id)) return false;
      }
      return true;
    });

    list.sort((a, b) => {
      if (state.groupByFolder) {
        const aFolder = (multiLib && a.libraryName ? a.libraryName + '/' : '') + a.projectName + '/' + a.subfolder;
        const bFolder = (multiLib && b.libraryName ? b.libraryName + '/' : '') + b.projectName + '/' + b.subfolder;
        const folderCmp = aFolder.localeCompare(bFolder, 'zh-CN');
        if (folderCmp !== 0) return folderCmp;
      }
      switch (state.sortBy) {
        case 'related': {
          const ra = state.relatedScores.get(a.id)?.score || 0;
          const rb = state.relatedScores.get(b.id)?.score || 0;
          if (Math.abs(rb - ra) > 1e-6) return rb - ra;
          return a.relativePath.localeCompare(b.relativePath, 'zh-CN', { numeric: true });
        }
        case 'color': {
          const sa = state.colorScores.get(a.id)?.score || 0;
          const sb = state.colorScores.get(b.id)?.score || 0;
          if (Math.abs(sb - sa) > 1e-6) return sb - sa;
          return a.relativePath.localeCompare(b.relativePath, 'zh-CN', { numeric: true });
        }
        case 'mtime': return b.lastWriteTicks - a.lastWriteTicks;
        case 'pixels': return (b.width * b.height) - (a.width * a.height);
        case 'size': return b.fileSize - a.fileSize;
        default: {
          if (multiLib) {
            const libCmp = (a.libraryName || '').localeCompare(b.libraryName || '', 'zh-CN', { numeric: true });
            if (libCmp !== 0) return libCmp;
          }
          return a.relativePath.localeCompare(b.relativePath, 'zh-CN', { numeric: true });
        }
      }
    });

    state.filteredAssets = list;
    updateColorMatchCountBadge();
    updateRelatedMatchCountBadge();
  }

  // ---------------- Virtual Scrolling Gallery ----------------
  const GROUP_HEADER_HEIGHT = 42;
  let lastRenderedRange = '';

  function renderGallerySummaryBanner() {
    const proj = resolveProject(state.selectedProject);
    if (!proj || !proj.subfolders?.length) {
      el.gallerySummaryBanner.classList.add('hidden');
      return;
    }

    const parts = [];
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
      const multiLib = (state.snapshot?.libraries?.length || 0) > 1;
      for (const a of state.filteredAssets) {
        let key;
        if (state.selectedProject === '__root__') {
          const libPrefix = multiLib && a.libraryName ? `${a.libraryName}/` : '';
          key = a.subfolder ? `${libPrefix}${a.projectName}/${a.subfolder}` : `${libPrefix}${a.projectName}`;
        } else if (isRootScope(state.selectedProject)) {
          key = a.subfolder ? `${a.projectName}/${a.subfolder}` : a.projectName;
        } else {
          key = a.subfolder || '(项目根目录)';
        }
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

    const rangeKey = `${startIdx}:${endIdx}:${state.selectedAssetId || ''}:${state.snapshot?.scanVersion || 0}:${state.cardDensity}:${state.colorFilterHex || ''}:${state.colorSimilarity}:${state.colorIndex.indexed}:${state.relatedSourceId || ''}:${state.relatedScores.size}:${state.relatedMode}:${state.relatedThreshold}`;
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
        const colorMatch = state.colorFilterHex ? state.colorScores.get(asset.id) : null;
        const colorBadge = colorMatch
          ? `<span class="card-badge color-match tabular" title="色彩相似度 ${colorMatch.matchPct}%"><span class="card-badge-dot" style="background:${colorMatch.bestHex}"></span>${colorMatch.matchPct}%</span>`
          : '';
        const relatedMatch = state.relatedSourceId ? state.relatedScores.get(asset.id) : null;
        const relatedBadge = relatedMatch
          ? `<span class="card-badge related-match tabular" title="角色相关度 ${relatedMatch.matchPct}% · ${(relatedMatch.tags || []).join(' / ')}">${relatedMatch.matchPct}%</span>${(relatedMatch.tags && relatedMatch.tags[0]) ? `<span class="card-badge related-tag">${escapeHtml(relatedMatch.tags[0])}</span>` : ''}`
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
            <div class="card-badges">${relatedBadge}${colorBadge}${animBadge}</div>
            <div class="card-quick-actions">
              <button type="button" class="card-related-btn" data-related-id="${escapeHtml(asset.id)}" title="一键查找相关角色图片" aria-label="查找相关角色">${ICONS.related}</button>
              <button type="button" class="card-locate-btn" data-locate-id="${escapeHtml(asset.id)}" title="在资源管理器中定位高亮" aria-label="定位文件">${ICONS.locate}</button>
            </div>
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
    const relBtn = e.target.closest('[data-related-id]');
    if (relBtn) {
      e.stopPropagation();
      const id = relBtn.dataset.relatedId;
      if (id) findRelatedCharacters(id);
      return;
    }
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
    const multiLib = (state.snapshot?.libraries?.length || 0) > 1;
    const libPrefix = multiLib && asset.libraryName ? `${asset.libraryName} / ` : '';
    el.metaProject.textContent = libPrefix + asset.projectName + (asset.subfolder ? ` / ${asset.subfolder}` : '');
    el.metaAbsPath.textContent = asset.absolutePath;
    renderInspectorPalette(asset);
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
  if (el.lbFindRelatedBtn) {
    el.lbFindRelatedBtn.addEventListener('click', () => {
      if (!state.selectedAssetId) return;
      const targetId = state.selectedAssetId;
      closeLightbox();
      findRelatedCharacters(targetId);
    });
  }
  if (el.actFindRelatedBtn) {
    el.actFindRelatedBtn.addEventListener('click', () => {
      if (!state.selectedAssetId) return;
      findRelatedCharacters(state.selectedAssetId);
    });
  }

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
    }
  });

  function closeLibraryPopover() {
    el.libraryPopover.classList.add('hidden');
    el.libraryPickerBtn.setAttribute('aria-expanded', 'false');
  }

  function closeColorPopover() {
    el.colorPopover.classList.add('hidden');
    el.colorFilterBtn.setAttribute('aria-expanded', 'false');
  }

  function closeRelatedPopover() {
    if (!el.relatedPopover) return;
    el.relatedPopover.classList.add('hidden');
    el.relatedFilterBtn?.setAttribute('aria-expanded', 'false');
  }

  document.addEventListener('click', (e) => {
    el.copyMenu.classList.add('hidden');
    el.contextMenu.classList.add('hidden');
    if (!e.target.closest('.library-picker-wrap')) {
      closeLibraryPopover();
    }
    if (!e.target.closest('.color-filter-wrap') && !e.target.closest('#colorPopover')) {
      closeColorPopover();
    }
    if (!e.target.closest('.related-filter-wrap') && !e.target.closest('#relatedPopover')) {
      closeRelatedPopover();
    }
  });

  // ---------------- Eagle-Style Color Filter Engine & Palette UI ----------------
  const COLOR_PRESETS = [
    { hex: '#E53935', name: '红' },
    { hex: '#FB8C00', name: '橙' },
    { hex: '#FDD835', name: '黄' },
    { hex: '#8BC34A', name: '嫩绿' },
    { hex: '#2E7D32', name: '深绿' },
    { hex: '#00ACC1', name: '青' },
    { hex: '#29B6F6', name: '天蓝' },
    { hex: '#1E88E5', name: '蓝' },
    { hex: '#3949AB', name: '靛蓝' },
    { hex: '#8E24AA', name: '紫' },
    { hex: '#D81B60', name: '品红' },
    { hex: '#795548', name: '棕' },
    { hex: '#F5F5F5', name: '白' },
    { hex: '#9E9E9E', name: '浅灰' },
    { hex: '#424242', name: '深灰' },
    { hex: '#141414', name: '黑' }
  ];

  const paletteLabCache = new Map(); // `${id}:${ticks}` -> [{ r, g, b, hex, weight, L, a, bLab, chroma }]
  let colorPollTimer = null;
  const webpPendingSet = new Set();
  const webpQueue = [];
  let webpActiveWorkers = 0;
  let webpSaveBuffer = [];
  let webpSaveTimer = null;

  function srgbToLinear(c) {
    return c <= 0.04045 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4);
  }

  function rgbToOklab(r255, g255, b255) {
    const lr = srgbToLinear(r255 / 255);
    const lg = srgbToLinear(g255 / 255);
    const lb = srgbToLinear(b255 / 255);
    const l = 0.4122214708 * lr + 0.5363325363 * lg + 0.0514459929 * lb;
    const m = 0.2119034982 * lr + 0.6806995451 * lg + 0.1073969566 * lb;
    const s = 0.0883024619 * lr + 0.2817188376 * lg + 0.6299787005 * lb;
    const lc = Math.cbrt(l);
    const mc = Math.cbrt(m);
    const sc = Math.cbrt(s);
    return {
      L: 0.2104542553 * lc + 0.7936177850 * mc - 0.0040720468 * sc,
      a: 1.9779984951 * lc - 2.4285922050 * mc + 0.4505937099 * sc,
      b: 0.0259040371 * lc + 0.7827717662 * mc - 0.8086757660 * sc
    };
  }

  function normalizeHex(raw) {
    if (!raw) return null;
    let s = String(raw).trim().toUpperCase();
    if (!s.startsWith('#')) s = '#' + s;
    if (/^#[0-9A-F]{3}$/.test(s)) {
      s = '#' + s[1] + s[1] + s[2] + s[2] + s[3] + s[3];
    }
    return /^#[0-9A-F]{6}$/.test(s) ? s : null;
  }

  function hexToRgb(hex) {
    const clean = normalizeHex(hex);
    if (!clean) return null;
    const n = parseInt(clean.slice(1), 16);
    return { r: (n >> 16) & 255, g: (n >> 8) & 255, b: n & 255 };
  }

  function rgbToHsv(r, g, b) {
    const rn = r / 255, gn = g / 255, bn = b / 255;
    const max = Math.max(rn, gn, bn);
    const min = Math.min(rn, gn, bn);
    const d = max - min;
    let h = 0;
    if (d > 1e-6) {
      if (max === rn) h = ((gn - bn) / d) % 6;
      else if (max === gn) h = (bn - rn) / d + 2;
      else h = (rn - gn) / d + 4;
      h = (h * 60 + 360) % 360;
    }
    const s = max === 0 ? 0 : d / max;
    return { h, s, v: max };
  }

  function hsvToRgb(h, s, v) {
    const hn = ((h % 360) + 360) % 360;
    const c = v * s;
    const x = c * (1 - Math.abs(((hn / 60) % 2) - 1));
    const m = v - c;
    let rn = 0, gn = 0, bn = 0;
    if (hn < 60) { rn = c; gn = x; }
    else if (hn < 120) { rn = x; gn = c; }
    else if (hn < 180) { gn = c; bn = x; }
    else if (hn < 240) { gn = x; bn = c; }
    else if (hn < 300) { rn = x; bn = c; }
    else { rn = c; bn = x; }
    return {
      r: Math.round((rn + m) * 255),
      g: Math.round((gn + m) * 255),
      b: Math.round((bn + m) * 255)
    };
  }

  function packSwatch(r, g, b, weight) {
    const w = Math.max(1, Math.min(100, Math.round(weight)));
    return ((((r & 255) << 24) | ((g & 255) << 16) | ((b & 255) << 8) | (w & 255)) >>> 0);
  }

  function unpackSwatch(packed) {
    const u = packed >>> 0;
    const r = (u >>> 24) & 255;
    const g = (u >>> 16) & 255;
    const b = (u >>> 8) & 255;
    const weight = u & 255;
    return { r, g, b, weight, hex: rgbToHex(r, g, b) };
  }

  function getDecodedPalette(asset) {
    if (!asset || !Array.isArray(asset.palette) || asset.palette.length === 0) return null;
    const key = `${asset.id}:${asset.lastWriteTicks}`;
    const cached = paletteLabCache.get(key);
    if (cached) return cached;

    const decoded = [];
    for (const packed of asset.palette) {
      const sw = unpackSwatch(packed);
      const lab = rgbToOklab(sw.r, sw.g, sw.b);
      decoded.push({
        r: sw.r,
        g: sw.g,
        b: sw.b,
        hex: sw.hex,
        weight: sw.weight,
        L: lab.L,
        a: lab.a,
        bLab: lab.b,
        chroma: Math.hypot(lab.a, lab.b)
      });
    }
    paletteLabCache.set(key, decoded);
    return decoded;
  }

  function buildColorFilterContext(hex, similarity) {
    const rgb = hexToRgb(hex);
    if (!rgb) return null;
    const lab = rgbToOklab(rgb.r, rgb.g, rgb.b);
    const chroma = Math.hypot(lab.a, lab.b);
    const simClamped = Math.max(50, Math.min(95, Number(similarity) || 75));
    const maxDist = 0.04 + Math.pow((100 - simClamped) / 50, 1.15) * 0.26;
    return {
      hex: normalizeHex(hex),
      L: lab.L,
      a: lab.a,
      b: lab.b,
      chroma,
      isNeutral: chroma < 0.038,
      isVivid: chroma > 0.08,
      maxDist
    };
  }

  function evaluateAssetColorMatch(asset, ctx) {
    const swatches = getDecodedPalette(asset);
    if (!swatches || swatches.length === 0) return null;

    const minWeight = swatches.length <= 2 ? 1 : 3;
    let bestSim = -1;
    let bestDist = Infinity;
    let bestHex = null;
    let matchedWeight = 0;

    for (const sw of swatches) {
      if (sw.weight < minWeight) continue;
      const dl = ctx.L - sw.L;
      const da = ctx.a - sw.a;
      const db = ctx.b - sw.bLab;

      let dist;
      if (ctx.isNeutral) {
        // Penalize chromatic tint when filtering black/white/gray
        dist = Math.hypot(dl, da * 1.85, db * 1.85);
      } else {
        dist = Math.hypot(dl, da, db);
        if (ctx.isVivid && sw.chroma < 0.028) {
          dist += 0.065;
        }
      }

      if (dist <= ctx.maxDist) {
        const sim = 1 - dist / ctx.maxDist;
        matchedWeight += sw.weight;
        if (sim > bestSim) {
          bestSim = sim;
          bestDist = dist;
          bestHex = sw.hex;
        }
      }
    }

    if (bestSim < 0) return null;
    const coverageBoost = Math.min(1, matchedWeight / 55);
    const score = bestSim * 0.68 + coverageBoost * 0.32;
    const matchPct = Math.round(Math.max(1, Math.min(99, (1 - bestDist / Math.max(0.28, ctx.maxDist * 1.15)) * 100)));
    return { score, matchPct, bestHex };
  }

  function syncColorIndexFromSnapshot(snapshot) {
    const assets = snapshot?.assets || [];
    let indexed = 0;
    for (const a of assets) {
      if (Array.isArray(a.palette)) indexed++;
    }
    const total = assets.length;
    state.colorIndex = {
      indexed,
      total,
      isIndexing: indexed < total,
      scanVersion: snapshot?.scanVersion || 0
    };
    updateColorIndexProgressUi();
    scheduleWebpFallbackExtraction();
    if (!isWebView2 && state.colorIndex.isIndexing) {
      startFallbackColorPolling();
    }
  }

  function handleColorIndexBatchUpdate(msg) {
    if (!msg || !state.snapshot) return;
    if (msg.scanVersion && state.snapshot.scanVersion && msg.scanVersion !== state.snapshot.scanVersion) {
      return;
    }

    let touchedSelected = false;
    let updatedCount = 0;
    const palettes = msg.palettes || {};
    for (const [assetId, pal] of Object.entries(palettes)) {
      const asset = state.assetsById.get(assetId);
      if (!asset || !Array.isArray(pal)) continue;
      asset.palette = pal;
      paletteLabCache.delete(`${asset.id}:${asset.lastWriteTicks}`);
      updatedCount++;
      if (asset.id === state.selectedAssetId) {
        touchedSelected = true;
      }
    }

    state.colorIndex = {
      indexed: typeof msg.indexed === 'number' ? msg.indexed : state.colorIndex.indexed,
      total: typeof msg.total === 'number' ? msg.total : state.colorIndex.total,
      isIndexing: Boolean(msg.isIndexing),
      scanVersion: msg.scanVersion || state.colorIndex.scanVersion
    };

    updateColorIndexProgressUi();

    if (touchedSelected && state.selectedAssetId) {
      const sel = state.assetsById.get(state.selectedAssetId);
      if (sel) renderInspectorPalette(sel);
    }

    if (state.colorFilterHex && updatedCount > 0) {
      rebuildFilteredAssets();
      updateCenterHeader();
      updateNavigationCounters();
      if (state.viewMode === 'gallery') renderGallery(true);
    }

    if (!state.colorIndex.isIndexing) {
      scheduleWebpFallbackExtraction();
    }
  }

  function startFallbackColorPolling() {
    clearTimeout(colorPollTimer);
    if (isWebView2 || !state.colorIndex.isIndexing) return;
    colorPollTimer = setTimeout(async () => {
      try {
        const res = await rpc('getColorIndexStatus', { includePalettes: true });
        if (res && res.status) {
          handleColorIndexBatchUpdate({
            scanVersion: res.status.scanVersion,
            indexed: res.status.indexed,
            total: res.status.total,
            isIndexing: res.status.isIndexing,
            palettes: res.palettes || {}
          });
        }
      } catch {
        // Ignore transient poll error
      }
      if (state.colorIndex.isIndexing) {
        startFallbackColorPolling();
      }
    }, 1200);
  }

  function updateColorIndexProgressUi() {
    const ci = state.colorIndex;
    const show = ci.total > 0 && ci.indexed < ci.total;
    el.colorIndexProgress.classList.toggle('hidden', !show);
    if (!show) return;
    const pct = Math.min(99, Math.round((ci.indexed / Math.max(1, ci.total)) * 100));
    el.colorIndexProgressText.textContent = `正在建立色彩索引 ${ci.indexed} / ${ci.total}`;
    el.colorIndexProgressPct.textContent = `${pct}%`;
    el.colorIndexBarFill.style.width = `${pct}%`;
  }

  function updateColorMatchCountBadge() {
    if (!state.colorFilterHex) {
      el.colorPopMatchCount.classList.add('hidden');
      return;
    }
    el.colorPopMatchCount.textContent = `命中 ${state.filteredAssets.length} 张`;
    el.colorPopMatchCount.classList.remove('hidden');
  }

  function syncColorFilterButtonUi() {
    const active = !!state.colorFilterHex;
    el.colorFilterBtn.classList.toggle('has-color', active);
    el.colorFilterBtn.classList.toggle('active', active);
    el.colorFilterSwatch.classList.toggle('rainbow', !active);
    el.colorFilterSwatch.style.background = active ? state.colorFilterHex : '';
    el.colorFilterLabel.textContent = active ? state.colorFilterHex : '颜色';
    el.colorFilterTolBadge.textContent = `${state.colorSimilarity}%`;
    el.colorFilterTolBadge.classList.toggle('hidden', !active);
    el.colorFilterClearBtn.classList.toggle('hidden', !active);
    el.colorPopoverResetBtn.disabled = !active;

    for (const btn of el.colorPresetGrid.querySelectorAll('.color-preset-swatch')) {
      btn.classList.toggle('active', active && btn.dataset.hex === state.colorFilterHex);
    }

    updateColorMatchCountBadge();
  }

  function renderColorSvCanvas() {
    const canvas = el.colorSvCanvas;
    if (!canvas) return;
    const ctx = canvas.getContext('2d');
    const w = canvas.width;
    const h = canvas.height;
    const hueRgb = hsvToRgb(state.colorPickerHsv.h, 1, 1);

    ctx.fillStyle = `rgb(${hueRgb.r}, ${hueRgb.g}, ${hueRgb.b})`;
    ctx.fillRect(0, 0, w, h);

    const whiteGrad = ctx.createLinearGradient(0, 0, w, 0);
    whiteGrad.addColorStop(0, 'rgba(255,255,255,1)');
    whiteGrad.addColorStop(1, 'rgba(255,255,255,0)');
    ctx.fillStyle = whiteGrad;
    ctx.fillRect(0, 0, w, h);

    const blackGrad = ctx.createLinearGradient(0, 0, 0, h);
    blackGrad.addColorStop(0, 'rgba(0,0,0,0)');
    blackGrad.addColorStop(1, 'rgba(0,0,0,1)');
    ctx.fillStyle = blackGrad;
    ctx.fillRect(0, 0, w, h);

    const cx = Math.max(0, Math.min(1, state.colorPickerHsv.s)) * w;
    const cy = Math.max(0, Math.min(1, 1 - state.colorPickerHsv.v)) * h;
    el.colorSvCursor.style.left = `${cx}px`;
    el.colorSvCursor.style.top = `${cy}px`;
    el.colorHueSlider.value = String(Math.round(state.colorPickerHsv.h));

    const curRgb = hsvToRgb(state.colorPickerHsv.h, state.colorPickerHsv.s, state.colorPickerHsv.v);
    const curHex = rgbToHex(curRgb.r, curRgb.g, curRgb.b);
    el.colorPreviewChip.style.background = curHex;
    if (document.activeElement !== el.colorHexInput) {
      el.colorHexInput.value = curHex;
    }
  }

  function applyColorFilter(hex, { fromPicker = false, switchToGallery = true } = {}) {
    const norm = normalizeHex(hex);
    if (!norm) return;

    const wasActive = !!state.colorFilterHex;
    state.colorFilterHex = norm;

    if (!fromPicker) {
      const rgb = hexToRgb(norm);
      if (rgb) {
        state.colorPickerHsv = rgbToHsv(rgb.r, rgb.g, rgb.b);
        renderColorSvCanvas();
      }
    }

    // Automatically sort by color match when entering color filter (remember prior sort)
    if (!wasActive && state.sortBy !== 'color') {
      state.sortBeforeColorFilter = state.sortBy;
      state.sortBy = 'color';
      el.sortSelect.value = 'color';
    }

    syncColorFilterButtonUi();
    if (switchToGallery && state.viewMode !== 'gallery') {
      state.viewMode = 'gallery';
      syncViewModeUi();
    }
    onSearchOrFilterChanged();
  }

  function clearColorFilter() {
    if (!state.colorFilterHex) return;
    state.colorFilterHex = null;
    state.colorScores.clear();

    if (state.sortBy === 'color') {
      const restore = state.sortBeforeColorFilter || 'name';
      state.sortBy = restore;
      el.sortSelect.value = restore;
    }
    state.sortBeforeColorFilter = null;

    syncColorFilterButtonUi();
    onSearchOrFilterChanged();
  }

  function positionColorPopover() {
    const btnRect = el.colorFilterBtn.getBoundingClientRect();
    const popW = 260;
    const popH = el.colorPopover.offsetHeight || 355;
    let left = btnRect.left;
    let top = btnRect.bottom + 6;

    if (left + popW > window.innerWidth - 10) {
      left = Math.max(10, window.innerWidth - popW - 10);
    }
    if (top + popH > window.innerHeight - 10) {
      top = Math.max(10, btnRect.top - popH - 6);
    }

    el.colorPopover.style.left = `${Math.round(left)}px`;
    el.colorPopover.style.top = `${Math.round(top)}px`;
  }

  function openColorPopover() {
    closeLibraryPopover();
    closeRelatedPopover();
    el.colorPopover.classList.remove('hidden');
    el.colorFilterBtn.setAttribute('aria-expanded', 'true');
    if (state.colorFilterHex) {
      const rgb = hexToRgb(state.colorFilterHex);
      if (rgb) state.colorPickerHsv = rgbToHsv(rgb.r, rgb.g, rgb.b);
    }
    el.colorSimilaritySlider.value = String(state.colorSimilarity);
    el.colorSimilarityValue.textContent = `${state.colorSimilarity}%`;
    renderColorSvCanvas();
    updateColorIndexProgressUi();
    updateColorMatchCountBadge();
    positionColorPopover();
  }

  function renderInspectorPalette(asset) {
    if (!el.metaPaletteSection) return;
    if (!asset) {
      el.metaPaletteSection.classList.add('hidden');
      return;
    }

    // Not yet indexed
    if (!Array.isArray(asset.palette)) {
      el.metaPaletteSection.classList.remove('hidden');
      el.metaPaletteBar.innerHTML = '';
      el.metaPaletteChips.innerHTML = '<span class="meta-palette-loading">正在提取主色调...</span>';
      if (asset.format === 'WEBP') {
        enqueueWebpFallbackAsset(asset, true);
      }
      return;
    }

    // Indexed but empty (e.g. fully transparent)
    if (asset.palette.length === 0) {
      el.metaPaletteSection.classList.add('hidden');
      return;
    }

    const swatches = asset.palette.map(unpackSwatch);
    el.metaPaletteSection.classList.remove('hidden');

    const barFrag = document.createDocumentFragment();
    const chipFrag = document.createDocumentFragment();

    for (const sw of swatches) {
      const seg = document.createElement('button');
      seg.type = 'button';
      seg.className = 'meta-palette-seg';
      seg.style.flex = `${Math.max(4, sw.weight)} 1 0%`;
      seg.style.background = sw.hex;
      seg.dataset.filterHex = sw.hex;
      seg.title = `点击按 ${sw.hex} (${sw.weight}%) 筛选相似素材`;
      seg.setAttribute('aria-label', `按颜色 ${sw.hex} 筛选`);
      barFrag.appendChild(seg);

      const chip = document.createElement('button');
      chip.type = 'button';
      chip.className = 'meta-palette-chip';
      chip.dataset.copyHex = sw.hex;
      chip.title = `单击复制 ${sw.hex} · 双击筛选同色素材`;
      chip.innerHTML = `<span class="meta-palette-chip-dot" style="background:${sw.hex}"></span><span>${sw.hex}</span><span class="meta-palette-chip-pct">${sw.weight}%</span>`;
      chipFrag.appendChild(chip);
    }

    el.metaPaletteBar.innerHTML = '';
    el.metaPaletteBar.appendChild(barFrag);
    el.metaPaletteChips.innerHTML = '';
    el.metaPaletteChips.appendChild(chipFrag);
  }

  // ---- WebP Frontend Canvas Fallback Palette Extractor (Zero Extra NuGet Deps) ----
  function extractPaletteFromImageData(imgData) {
    const data = imgData.data;
    const totalPixels = imgData.width * imgData.height;
    const step = Math.max(1, Math.floor(Math.max(imgData.width, imgData.height) / 96));
    const buckets = new Map();
    let totalOpaque = 0;

    for (let y = 0; y < imgData.height; y += step) {
      const row = y * imgData.width;
      for (let x = 0; x < imgData.width; x += step) {
        const idx = (row + x) * 4;
        if (data[idx + 3] < 128) continue;
        const r = data[idx], g = data[idx + 1], b = data[idx + 2];
        const key = ((r >> 3) << 10) | ((g >> 3) << 5) | (b >> 3);
        let acc = buckets.get(key);
        if (!acc) {
          acc = { sr: 0, sg: 0, sb: 0, c: 0 };
          buckets.set(key, acc);
        }
        acc.sr += r; acc.sg += g; acc.sb += b; acc.c++;
        totalOpaque++;
      }
    }

    if (totalOpaque === 0 || totalPixels === 0) return [];

    const pts = [];
    for (const acc of buckets.values()) {
      const r = acc.sr / acc.c, g = acc.sg / acc.c, b = acc.sb / acc.c;
      const lab = rgbToOklab(r, g, b);
      pts.push({ r, g, b, L: lab.L, a: lab.a, bLab: lab.b, c: acc.c });
    }

    const packAll = (list) => list.map((p) => packSwatch(
      Math.round(p.r),
      Math.round(p.g),
      Math.round(p.b),
      Math.max(1, Math.min(100, Math.round((p.c * 100) / totalOpaque)))
    ));

    if (pts.length <= 6) {
      pts.sort((a, b) => b.c - a.c);
      return packAll(pts);
    }

    // Deterministic K-Means++ in OKLab (K=8)
    const k = Math.min(8, pts.length);
    const centers = [];
    let bestFirst = 0;
    for (let i = 1; i < pts.length; i++) if (pts[i].c > pts[bestFirst].c) bestFirst = i;
    centers.push({ L: pts[bestFirst].L, a: pts[bestFirst].a, b: pts[bestFirst].bLab });
    const minD2 = new Float64Array(pts.length).fill(Infinity);

    for (let c = 1; c < k; c++) {
      const prev = centers[c - 1];
      let bestScore = -1, bestIdx = 0;
      for (let i = 0; i < pts.length; i++) {
        const dl = pts[i].L - prev.L, da = pts[i].a - prev.a, db = pts[i].bLab - prev.b;
        const d2 = dl * dl + da * da + db * db;
        if (d2 < minD2[i]) minD2[i] = d2;
        const sc = minD2[i] * pts[i].c;
        if (sc > bestScore) { bestScore = sc; bestIdx = i; }
      }
      centers.push({ L: pts[bestIdx].L, a: pts[bestIdx].a, b: pts[bestIdx].bLab });
    }

    const assign = new Int32Array(pts.length);
    for (let iter = 0; iter < 12; iter++) {
      let changed = false;
      for (let i = 0; i < pts.length; i++) {
        let bestC = 0, bestD2 = Infinity;
        for (let c = 0; c < k; c++) {
          const dl = pts[i].L - centers[c].L, da = pts[i].a - centers[c].a, db = pts[i].bLab - centers[c].b;
          const d2 = dl * dl + da * da + db * db;
          if (d2 < bestD2) { bestD2 = d2; bestC = c; }
        }
        if (assign[i] !== bestC) { assign[i] = bestC; changed = true; }
      }
      const sL = new Float64Array(k), sA = new Float64Array(k), sB = new Float64Array(k), cnt = new Float64Array(k);
      for (let i = 0; i < pts.length; i++) {
        const c = assign[i], w = pts[i].c;
        cnt[c] += w; sL[c] += pts[i].L * w; sA[c] += pts[i].a * w; sB[c] += pts[i].bLab * w;
      }
      for (let c = 0; c < k; c++) {
        if (cnt[c] > 0) { centers[c].L = sL[c] / cnt[c]; centers[c].a = sA[c] / cnt[c]; centers[c].b = sB[c] / cnt[c]; }
      }
      if (!changed && iter > 0) break;
    }

    const sums = Array.from({ length: k }, () => ({ sr: 0, sg: 0, sb: 0, c: 0 }));
    for (let i = 0; i < pts.length; i++) {
      const s = sums[assign[i]], w = pts[i].c;
      s.sr += pts[i].r * w; s.sg += pts[i].g * w; s.sb += pts[i].b * w; s.c += w;
    }

    let clusters = sums.filter((s) => s.c > 0).map((s) => {
      const r = s.sr / s.c, g = s.sg / s.c, b = s.sb / s.c;
      const lab = rgbToOklab(r, g, b);
      return { r, g, b, L: lab.L, a: lab.a, bLab: lab.b, c: s.c };
    });

    clusters.sort((a, b) => b.c - a.c);
    const merged = [];
    for (const cand of clusters) {
      let target = null;
      for (const ex of merged) {
        if (Math.hypot(cand.L - ex.L, cand.a - ex.a, cand.bLab - ex.bLab) < 0.042) { target = ex; break; }
      }
      if (target) {
        const tot = target.c + cand.c;
        target.r = (target.r * target.c + cand.r * cand.c) / tot;
        target.g = (target.g * target.c + cand.g * cand.c) / tot;
        target.b = (target.b * target.c + cand.b * cand.c) / tot;
        const lab = rgbToOklab(target.r, target.g, target.b);
        target.L = lab.L; target.a = lab.a; target.bLab = lab.b; target.c = tot;
      } else {
        merged.push(cand);
      }
    }

    const sig = merged.filter((m) => m.c * 200 >= totalOpaque);
    const pool = sig.length > 0 ? sig : merged;
    pool.sort((a, b) => {
      const sa = (a.c / totalOpaque) * (1 + 1.95 * Math.hypot(a.a, a.bLab));
      const sb = (b.c / totalOpaque) * (1 + 1.95 * Math.hypot(b.a, b.bLab));
      return sb - sa;
    });
    const top6 = pool.slice(0, 6).sort((a, b) => b.c - a.c);
    return packAll(top6);
  }

  function enqueueWebpFallbackAsset(asset, highPriority = false) {
    if (!asset || asset.format !== 'WEBP' || Array.isArray(asset.palette)) return;
    if (webpPendingSet.has(asset.id)) return;
    webpPendingSet.add(asset.id);
    if (highPriority) webpQueue.unshift(asset.id);
    else webpQueue.push(asset.id);
    pumpWebpFallbackQueue();
  }

  function scheduleWebpFallbackExtraction() {
    if (!state.snapshot) return;
    for (const a of state.snapshot.assets || []) {
      if (a.format === 'WEBP' && !Array.isArray(a.palette)) {
        enqueueWebpFallbackAsset(a, a.id === state.selectedAssetId);
      }
    }
  }

  function flushWebpSaveBuffer() {
    clearTimeout(webpSaveTimer);
    webpSaveTimer = null;
    if (webpSaveBuffer.length === 0) return;
    const batch = webpSaveBuffer.splice(0, webpSaveBuffer.length);
    rpc('saveAssetPalettes', { items: batch }).catch(() => {});
  }

  function pumpWebpFallbackQueue() {
    while (webpActiveWorkers < 2 && webpQueue.length > 0) {
      const assetId = webpQueue.shift();
      const asset = state.assetsById.get(assetId);
      if (!asset || Array.isArray(asset.palette)) {
        webpPendingSet.delete(assetId);
        continue;
      }
      webpActiveWorkers++;
      extractWebpAssetPaletteClient(asset)
        .then((palette) => {
          asset.palette = palette;
          paletteLabCache.delete(`${asset.id}:${asset.lastWriteTicks}`);
          webpSaveBuffer.push({ assetId: asset.id, palette });
          if (webpSaveBuffer.length >= 10) flushWebpSaveBuffer();
          else if (!webpSaveTimer) webpSaveTimer = setTimeout(flushWebpSaveBuffer, 450);

          if (asset.id === state.selectedAssetId) renderInspectorPalette(asset);
          if (state.colorFilterHex) {
            rebuildFilteredAssets();
            updateCenterHeader();
            if (state.viewMode === 'gallery') renderGallery(true);
          }
        })
        .catch(() => {})
        .finally(() => {
          webpPendingSet.delete(assetId);
          webpActiveWorkers--;
          if (webpQueue.length === 0 && webpActiveWorkers === 0) {
            flushWebpSaveBuffer();
          } else {
            pumpWebpFallbackQueue();
          }
        });
    }
  }

  function extractWebpAssetPaletteClient(asset) {
    return new Promise((resolve) => {
      const img = new Image();
      img.decoding = 'async';
      img.onload = () => {
        try {
          const nw = img.naturalWidth || 0;
          const nh = img.naturalHeight || 0;
          if (!nw || !nh) { resolve([]); return; }
          const small = nw <= 256 && nh <= 256;
          const scale = small ? 1 : Math.min(1, 96 / Math.max(nw, nh));
          const cw = Math.max(1, Math.round(nw * scale));
          const ch = Math.max(1, Math.round(nh * scale));
          const canvas = document.createElement('canvas');
          canvas.width = cw;
          canvas.height = ch;
          const ctx = canvas.getContext('2d', { willReadFrequently: true });
          ctx.imageSmoothingEnabled = !small;
          ctx.drawImage(img, 0, 0, cw, ch);
          const imgData = ctx.getImageData(0, 0, cw, ch);
          resolve(extractPaletteFromImageData(imgData));
        } catch {
          resolve([]);
        }
      };
      img.onerror = () => resolve([]);
      img.src = assetRawUrl(asset);
    });
  }

  // ---------------- Related Character Search Engine UI ----------------
  const RELATED_MODE_DEFAULTS = {
    balanced: 46,
    visual: 52,
    recolor: 48,
    strict: 68
  };

  let relatedReqSeq = 0;
  let visualPollTimer = null;
  let relatedRefreshTimer = null;

  function updateVisualIndexProgressUi() {
    if (!el.visualIndexProgress) return;
    const { indexed, total, isIndexing } = state.visualIndex;
    if (!total || !isIndexing || indexed >= total) {
      el.visualIndexProgress.classList.add('hidden');
      return;
    }
    const pct = Math.min(99, Math.round((indexed / total) * 100));
    el.visualIndexProgress.classList.remove('hidden');
    el.visualIndexProgressText.textContent = `视觉轮廓索引 ${indexed} / ${total}`;
    el.visualIndexProgressPct.textContent = `${pct}%`;
    el.visualIndexBarFill.style.width = `${pct}%`;
  }

  function updateRelatedMatchCountBadge() {
    if (!el.relatedFilterCountBadge) return;
    if (!state.relatedSourceId) {
      el.relatedPopMatchCount?.classList.add('hidden');
      return;
    }
    const count = state.filteredAssets.length;
    el.relatedFilterCountBadge.textContent = state.relatedLoading ? '...' : String(count);
    if (el.relatedPopMatchCount) {
      el.relatedPopMatchCount.textContent = state.relatedLoading ? '检索中...' : `命中 ${count} 张`;
      el.relatedPopMatchCount.classList.remove('hidden');
    }
  }

  function syncRelatedFilterUi() {
    if (!el.relatedFilterWrap) return;
    const active = !!state.relatedSourceId;
    el.relatedFilterWrap.classList.toggle('hidden', !active);
    if (!active) {
      closeRelatedPopover();
      return;
    }

    const src = state.assetsById.get(state.relatedSourceId);
    if (src) {
      const thumbUrl = assetThumbUrl(src);
      el.relatedFilterThumb.src = thumbUrl;
      el.relatedSourceThumb.src = thumbUrl;
      el.relatedFilterLabel.textContent = '相关角色';
      el.relatedSourceName.textContent = src.fileName;
      el.relatedSourceName.title = src.relativePath;
      el.relatedSourceProject.textContent = `${src.projectName}${src.subfolder ? ' / ' + src.subfolder : ''}`;
    }

    for (const btn of el.relatedModeGrid.querySelectorAll('.related-opt-btn')) {
      btn.classList.toggle('active', btn.dataset.rmode === state.relatedMode);
    }
    for (const btn of el.relatedScopeRow.querySelectorAll('.related-opt-btn')) {
      btn.classList.toggle('active', btn.dataset.rscope === state.relatedScope);
    }
    el.relatedThresholdSlider.value = String(state.relatedThreshold);
    el.relatedThresholdValue.textContent = `${state.relatedThreshold}%`;
    updateRelatedMatchCountBadge();
    updateVisualIndexProgressUi();
  }

  function positionRelatedPopover() {
    if (!el.relatedPopover || !el.relatedFilterBtn) return;
    const btnRect = el.relatedFilterBtn.getBoundingClientRect();
    const popW = 276;
    const popH = el.relatedPopover.offsetHeight || 310;
    let left = btnRect.left;
    let top = btnRect.bottom + 6;
    if (left + popW > window.innerWidth - 10) left = Math.max(10, window.innerWidth - popW - 10);
    if (top + popH > window.innerHeight - 10) top = Math.max(10, btnRect.top - popH - 6);
    el.relatedPopover.style.left = `${Math.round(left)}px`;
    el.relatedPopover.style.top = `${Math.round(top)}px`;
  }

  function openRelatedPopover() {
    if (!state.relatedSourceId) return;
    closeLibraryPopover();
    closeColorPopover();
    el.relatedPopover.classList.remove('hidden');
    el.relatedFilterBtn.setAttribute('aria-expanded', 'true');
    syncRelatedFilterUi();
    positionRelatedPopover();
  }

  function handleVisualIndexStatusUpdate(msg) {
    if (!msg || !state.snapshot) return;
    if (msg.scanVersion && state.snapshot.scanVersion && msg.scanVersion !== state.snapshot.scanVersion) {
      return;
    }
    const prevIndexed = state.visualIndex.indexed;
    state.visualIndex = {
      indexed: typeof msg.indexed === 'number' ? msg.indexed : state.visualIndex.indexed,
      total: typeof msg.total === 'number' ? msg.total : state.visualIndex.total,
      isIndexing: Boolean(msg.isIndexing),
      scanVersion: msg.scanVersion || state.visualIndex.scanVersion
    };
    updateVisualIndexProgressUi();

    // Incrementally re-run active related search as visual indexing finishes more items
    if (state.relatedSourceId && (state.visualIndex.indexed > prevIndexed || !state.visualIndex.isIndexing)) {
      clearTimeout(relatedRefreshTimer);
      relatedRefreshTimer = setTimeout(() => {
        if (state.relatedSourceId) executeRelatedSearch({ silent: true, switchScope: false });
      }, state.visualIndex.isIndexing ? 650 : 80);
    }
  }

  function startFallbackVisualPolling() {
    clearTimeout(visualPollTimer);
    if (isWebView2 || !state.visualIndex.isIndexing || !state.relatedSourceId) return;
    visualPollTimer = setTimeout(async () => {
      try {
        const res = await rpc('getVisualIndexStatus');
        if (res && res.status) {
          handleVisualIndexStatusUpdate(res.status);
        }
      } catch {
        // Ignore transient poll errors
      }
      if (state.visualIndex.isIndexing && state.relatedSourceId) {
        startFallbackVisualPolling();
      }
    }, 900);
  }

  async function executeRelatedSearch({ silent = false, switchScope = false } = {}) {
    if (!state.relatedSourceId) return;
    const seq = ++relatedReqSeq;
    if (!silent) {
      state.relatedLoading = true;
      updateRelatedMatchCountBadge();
    }

    try {
      const res = await rpc('findRelatedCharacters', {
        assetId: state.relatedSourceId,
        mode: state.relatedMode,
        scope: state.relatedScope,
        threshold: state.relatedThreshold,
        limit: 400
      });
      if (seq !== relatedReqSeq) return;

      state.relatedScores.clear();
      const matches = Array.isArray(res?.matches) ? res.matches : [];
      for (const m of matches) {
        state.relatedScores.set(m.assetId, {
          score: m.score,
          matchPct: m.matchPct,
          tags: m.tags || []
        });
      }

      state.visualIndex = {
        indexed: typeof res?.visualIndexed === 'number' ? res.visualIndexed : state.visualIndex.indexed,
        total: typeof res?.visualTotal === 'number' ? res.visualTotal : state.visualIndex.total,
        isIndexing: Boolean(res?.isVisualIndexing),
        scanVersion: state.snapshot?.scanVersion || state.visualIndex.scanVersion
      };

      state.relatedLoading = false;
      syncRelatedFilterUi();

      if (switchScope && state.relatedScope !== 'project' && state.selectedProject !== '__root__') {
        state.selectedProject = '__root__';
        state.selectedSubfolder = '';
        renderProjectTree();
      }
      if (switchScope && state.viewMode !== 'gallery') {
        state.viewMode = 'gallery';
        syncViewModeUi();
      }

      onSearchOrFilterChanged();

      if (!silent) {
        const src = state.assetsById.get(state.relatedSourceId);
        const suffix = state.visualIndex.isIndexing ? '（视觉索引仍在补全中）' : '';
        showToast(`找到 ${matches.length} 张与「${src?.fileName || ''}」相关的素材${suffix}`);
      }
      if (!isWebView2 && state.visualIndex.isIndexing) {
        startFallbackVisualPolling();
      }
    } catch (err) {
      if (seq !== relatedReqSeq) return;
      state.relatedLoading = false;
      updateRelatedMatchCountBadge();
      if (!silent) showToast('查找相关角色失败：' + err.message);
    }
  }

  function findRelatedCharacters(assetId) {
    const asset = state.assetsById.get(assetId);
    if (!asset) return;

    const wasActive = !!state.relatedSourceId;
    state.relatedSourceId = assetId;
    state.selectedAssetId = assetId;

    if (!wasActive) {
      state.sortBeforeRelated = state.sortBy;
      state.sortBy = 'related';
      el.sortSelect.value = 'related';
      state.relatedMode = 'balanced';
      state.relatedScope = 'all';
      state.relatedThreshold = RELATED_MODE_DEFAULTS.balanced;
    }

    syncRelatedFilterUi();
    executeRelatedSearch({ silent: false, switchScope: true });
  }

  function clearRelatedFilter() {
    if (!state.relatedSourceId) return;
    relatedReqSeq++;
    clearTimeout(visualPollTimer);
    clearTimeout(relatedRefreshTimer);
    state.relatedSourceId = null;
    state.relatedLoading = false;
    state.relatedScores.clear();

    if (state.sortBy === 'related') {
      const restore = state.sortBeforeRelated || 'name';
      state.sortBy = restore;
      el.sortSelect.value = restore;
    }
    state.sortBeforeRelated = null;

    syncRelatedFilterUi();
    onSearchOrFilterChanged();
  }

  function initRelatedCharacterControls() {
    if (!el.relatedFilterBtn || !el.relatedPopover) return;

    el.relatedFilterBtn.addEventListener('click', (e) => {
      if (e.target.closest('#relatedFilterClearBtn')) {
        e.stopPropagation();
        clearRelatedFilter();
        return;
      }
      e.stopPropagation();
      if (el.relatedPopover.classList.contains('hidden')) openRelatedPopover();
      else closeRelatedPopover();
    });

    el.relatedPopover.addEventListener('click', (e) => e.stopPropagation());

    el.relatedPopoverResetBtn.addEventListener('click', () => {
      clearRelatedFilter();
    });

    el.relatedModeGrid.addEventListener('click', (e) => {
      const btn = e.target.closest('[data-rmode]');
      if (!btn) return;
      const mode = btn.dataset.rmode;
      state.relatedMode = mode;
      state.relatedThreshold = RELATED_MODE_DEFAULTS[mode] ?? 46;
      syncRelatedFilterUi();
      executeRelatedSearch({ silent: true, switchScope: false });
    });

    el.relatedScopeRow.addEventListener('click', (e) => {
      const btn = e.target.closest('[data-rscope]');
      if (!btn) return;
      state.relatedScope = btn.dataset.rscope;
      syncRelatedFilterUi();
      executeRelatedSearch({ silent: true, switchScope: false });
    });

    let relatedSliderTimer = null;
    el.relatedThresholdSlider.addEventListener('input', () => {
      state.relatedThreshold = Number(el.relatedThresholdSlider.value) || 46;
      el.relatedThresholdValue.textContent = `${state.relatedThreshold}%`;
      clearTimeout(relatedSliderTimer);
      relatedSliderTimer = setTimeout(() => {
        executeRelatedSearch({ silent: true, switchScope: false });
      }, 110);
    });
  }

  function initColorFilterControls() {
    // 1) Populate 16 preset swatches
    const frag = document.createDocumentFragment();
    for (const preset of COLOR_PRESETS) {
      const btn = document.createElement('button');
      btn.type = 'button';
      btn.className = 'color-preset-swatch';
      btn.dataset.hex = preset.hex;
      btn.style.background = preset.hex;
      btn.title = `${preset.name} ${preset.hex}`;
      btn.setAttribute('aria-label', `${preset.name} ${preset.hex}`);
      frag.appendChild(btn);
    }
    el.colorPresetGrid.innerHTML = '';
    el.colorPresetGrid.appendChild(frag);

    // 2) Show EyeDropper button if Chromium/WebView2 supports it
    if (typeof window.EyeDropper === 'function') {
      el.colorEyedropperBtn.classList.remove('hidden');
    }

    // 3) Trigger button & inline clear button
    el.colorFilterBtn.addEventListener('click', (e) => {
      e.stopPropagation();
      if (e.target.closest('#colorFilterClearBtn')) {
        clearColorFilter();
        return;
      }
      if (el.colorPopover.classList.contains('hidden')) openColorPopover();
      else closeColorPopover();
    });

    el.colorPopover.addEventListener('click', (e) => e.stopPropagation());

    el.colorPopoverResetBtn.addEventListener('click', () => {
      clearColorFilter();
    });

    // 4) Preset swatch clicks
    el.colorPresetGrid.addEventListener('click', (e) => {
      const btn = e.target.closest('.color-preset-swatch');
      if (!btn || !btn.dataset.hex) return;
      if (state.colorFilterHex === btn.dataset.hex) {
        clearColorFilter();
      } else {
        applyColorFilter(btn.dataset.hex);
      }
    });

    // 5) SV Canvas dragging
    let svDragging = false;
    const updateSvFromPointer = (clientX, clientY) => {
      const rect = el.colorSvCanvas.getBoundingClientRect();
      const s = Math.max(0, Math.min(1, (clientX - rect.left) / Math.max(1, rect.width)));
      const v = Math.max(0, Math.min(1, 1 - (clientY - rect.top) / Math.max(1, rect.height)));
      state.colorPickerHsv.s = s;
      state.colorPickerHsv.v = v;
      renderColorSvCanvas();
      const rgb = hsvToRgb(state.colorPickerHsv.h, s, v);
      applyColorFilter(rgbToHex(rgb.r, rgb.g, rgb.b), { fromPicker: true });
    };

    el.colorSvCanvas.addEventListener('pointerdown', (e) => {
      if (e.button !== 0) return;
      svDragging = true;
      el.colorSvCanvas.setPointerCapture(e.pointerId);
      updateSvFromPointer(e.clientX, e.clientY);
    });
    el.colorSvCanvas.addEventListener('pointermove', (e) => {
      if (!svDragging) return;
      updateSvFromPointer(e.clientX, e.clientY);
    });
    const endSvDrag = () => { svDragging = false; };
    el.colorSvCanvas.addEventListener('pointerup', endSvDrag);
    el.colorSvCanvas.addEventListener('pointercancel', endSvDrag);

    // 6) Hue slider
    el.colorHueSlider.addEventListener('input', () => {
      state.colorPickerHsv.h = Number(el.colorHueSlider.value) || 0;
      renderColorSvCanvas();
      const rgb = hsvToRgb(state.colorPickerHsv.h, state.colorPickerHsv.s, state.colorPickerHsv.v);
      applyColorFilter(rgbToHex(rgb.r, rgb.g, rgb.b), { fromPicker: true });
    });

    // 7) HEX input
    el.colorHexInput.addEventListener('input', () => {
      const norm = normalizeHex(el.colorHexInput.value);
      if (norm) applyColorFilter(norm);
    });
    el.colorHexInput.addEventListener('keydown', (e) => {
      if (e.key === 'Enter') {
        const norm = normalizeHex(el.colorHexInput.value);
        if (norm) {
          el.colorHexInput.value = norm;
          applyColorFilter(norm);
        }
      }
    });

    // 8) EyeDropper
    el.colorEyedropperBtn.addEventListener('click', async () => {
      if (typeof window.EyeDropper !== 'function') return;
      try {
        const dropper = new window.EyeDropper();
        const result = await dropper.open();
        if (result && result.sRGBHex) {
          applyColorFilter(result.sRGBHex);
        }
      } catch {
        // User cancelled eyedropper
      }
    });

    // 9) Similarity / tolerance slider
    el.colorSimilaritySlider.value = String(state.colorSimilarity);
    el.colorSimilarityValue.textContent = `${state.colorSimilarity}%`;
    el.colorSimilaritySlider.addEventListener('input', () => {
      state.colorSimilarity = Math.max(50, Math.min(95, Number(el.colorSimilaritySlider.value) || 75));
      el.colorSimilarityValue.textContent = `${state.colorSimilarity}%`;
      writeLocalPref('meishu_color_sim', String(state.colorSimilarity));
      syncColorFilterButtonUi();
      if (state.colorFilterHex) {
        onSearchOrFilterChanged();
      }
    });

    // 10) Inspector Palette interactions (bar click -> filter similar; chip click -> copy HEX, dblclick -> filter similar)
    el.metaPaletteBar.addEventListener('click', (e) => {
      const seg = e.target.closest('[data-filter-hex]');
      if (!seg) return;
      const hex = seg.dataset.filterHex;
      applyColorFilter(hex);
      showToast(`已按主色 ${hex} 筛选相似素材`);
    });

    el.metaPaletteChips.addEventListener('click', (e) => {
      const chip = e.target.closest('[data-copy-hex]');
      if (!chip) return;
      copyString(chip.dataset.copyHex, `色值 ${chip.dataset.copyHex}`);
    });

    el.metaPaletteChips.addEventListener('dblclick', (e) => {
      const chip = e.target.closest('[data-copy-hex]');
      if (!chip) return;
      const hex = chip.dataset.copyHex;
      applyColorFilter(hex);
      showToast(`已按主色 ${hex} 筛选相似素材`);
    });

    syncColorFilterButtonUi();
    renderColorSvCanvas();
  }

  // ---------------- Toolbar & Controls Events ----------------
  async function applyActiveLibraries(nextActive) {
    if (!nextActive || nextActive.length === 0) {
      showToast('至少保留一个显示目录');
      renderLibraryPopover();
      return;
    }
    try {
      const res = await rpc('setActiveLibraries', { paths: nextActive });
      clearSmartKeyCache();
      applySettings(res.settings);
      applySnapshot(res.snapshot, true);
      if (nextActive.length > 1) {
        showToast(`已共同显示 ${nextActive.length} 个目录（共 ${res.snapshot.totalImages} 张图）`);
      } else {
        showToast(`已切换显示目录：${nextActive[0]}`);
      }
    } catch (err) {
      showToast('更新显示目录失败：' + err.message);
      renderLibraryPopover();
    }
  }

  el.libraryPickerBtn.addEventListener('click', (e) => {
    e.stopPropagation();
    const willOpen = el.libraryPopover.classList.contains('hidden');
    el.libraryPopover.classList.toggle('hidden', !willOpen);
    el.libraryPickerBtn.setAttribute('aria-expanded', willOpen ? 'true' : 'false');
  });

  el.libraryPopover.addEventListener('click', (e) => {
    e.stopPropagation();
  });

  el.showAllLibrariesBtn.addEventListener('click', async () => {
    const allLibs = state.settings?.libraries || [];
    if (allLibs.length === 0) return;
    await applyActiveLibraries([...allLibs]);
  });

  el.libraryPopoverList.addEventListener('change', async (e) => {
    const cb = e.target.closest('input[data-lib-toggle]');
    if (!cb) return;
    const targetPath = cb.dataset.libToggle;
    const active = getActiveLibrariesFromSettings(state.settings);
    let nextActive;
    if (cb.checked) {
      nextActive = active.some((p) => p.toLowerCase() === targetPath.toLowerCase())
        ? active
        : [...active, targetPath];
    } else {
      nextActive = active.filter((p) => p.toLowerCase() !== targetPath.toLowerCase());
    }
    await applyActiveLibraries(nextActive);
  });

  el.libraryPopoverList.addEventListener('click', async (e) => {
    const soloBtn = e.target.closest('[data-lib-solo]');
    if (soloBtn) {
      const targetPath = soloBtn.dataset.libSolo;
      closeLibraryPopover();
      await applyActiveLibraries([targetPath]);
      return;
    }

    const removeBtn = e.target.closest('[data-lib-remove]');
    if (removeBtn) {
      const targetPath = removeBtn.dataset.libRemove;
      try {
        const res = await rpc('removeLibrary', { path: targetPath });
        clearSmartKeyCache();
        applySettings(res.settings);
        applySnapshot(res.snapshot, false);
        showToast('已从列表中移除该目录');
      } catch (err) {
        showToast(err.message);
      }
      return;
    }

    const infoEl = e.target.closest('[data-lib-toggle-target]');
    if (infoEl) {
      const targetPath = infoEl.dataset.libToggleTarget;
      const row = infoEl.closest('.library-pop-row');
      const cb = row?.querySelector('input[data-lib-toggle]');
      if (cb) {
        cb.checked = !cb.checked;
        cb.dispatchEvent(new Event('change', { bubbles: true }));
      } else {
        await applyActiveLibraries([targetPath]);
      }
    }
  });

  el.addLibraryBtn.addEventListener('click', async () => {
    try {
      const res = await rpc('addLibrary', {});
      if (res.cancelled) return;
      clearSmartKeyCache();
      applySettings(res.settings);
      applySnapshot(res.snapshot, true);
      const activeCount = getActiveLibrariesFromSettings(res.settings).length;
      showToast(activeCount > 1
        ? `已添加并共同显示 ${activeCount} 个目录（共 ${res.snapshot.totalImages} 张图）`
        : `已添加并切换到：${res.settings.activeLibraryPath}`);
    } catch (err) {
      showToast('添加目录失败：' + err.message);
    }
  });

  let searchTimer = null;
  function syncSearchAffordances() {
    const hasText = state.searchQuery.length > 0;
    el.clearSearchBtn.classList.toggle('hidden', !hasText);
    el.searchKbdHint.classList.toggle('hidden', hasText);
  }

  function onSearchOrFilterChanged() {
    const hasFilter = state.searchQuery.trim().length > 0 || state.filterType !== 'all' || !!state.colorFilterHex;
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

  el.filterSelect.addEventListener('change', () => {
    state.filterType = el.filterSelect.value || 'all';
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

  el.clearSubfolderBtn.addEventListener('click', () => {
    selectProject(state.selectedProject, '', 'gallery');
  });

  if (el.allFilesBtn) {
    el.allFilesBtn.addEventListener('click', () => {
      selectProject('__root__', '');
    });
  }

  el.sortSelect.addEventListener('change', () => {
    state.sortBy = el.sortSelect.value;
    rebuildFilteredAssets();
    updateNavigationCounters();
    renderGallery(true);
  });

  el.groupSelect.addEventListener('change', () => {
    state.groupByFolder = el.groupSelect.value === 'folder';
    rebuildFilteredAssets();
    renderGallery(true);
  });

  el.densitySelect.addEventListener('change', () => {
    const val = el.densitySelect.value;
    if (!DENSITY_PRESETS[val]) return;
    state.cardDensity = val;
    writeLocalPref('meishu_density', state.cardDensity);
    applyLocalGalleryPrefs();
    renderGallery(true);
  });

  el.galleryBgSelect.addEventListener('change', () => {
    const val = el.galleryBgSelect.value;
    if (!val) return;
    state.galleryBg = val;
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
      closeLibraryPopover();
      closeColorPopover();
      closeRelatedPopover();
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
      } else if (lower === 'r' && state.selectedAssetId) {
        e.preventDefault();
        const targetId = state.selectedAssetId;
        closeLightbox();
        findRelatedCharacters(targetId);
      }
      return;
    }

    // Outside lightbox: R finds related characters for selected asset
    if (!isTypingInField() && !e.ctrlKey && !e.altKey && !e.metaKey && lower === 'r' && state.selectedAssetId) {
      e.preventDefault();
      findRelatedCharacters(state.selectedAssetId);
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
      if (!el.colorPopover.classList.contains('hidden')) positionColorPopover();
      if (el.relatedPopover && !el.relatedPopover.classList.contains('hidden')) positionRelatedPopover();
    }, 60);
  });

  // ---------------- Borderless Custom Window Chrome (WebView2 only) ----------------
  const TOPBAR_NO_DRAG_SELECTOR = 'button, input, select, a, label, [role="button"], .no-drag, .library-popover, #windowControls';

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
    initColorFilterControls();
    initRelatedCharacterControls();
    applyLocalGalleryPrefs();
    syncSmartKeyControls();
    syncAnimPauseUi();
    setPreviewCollapsed(true, { skipLayout: true });
    try {
      const data = await rpc('getState', {});
      applySettings(data.settings);
      applySnapshot(data.snapshot, false);
      if (data.colorIndexStatus) {
        state.colorIndex = data.colorIndexStatus;
        updateColorIndexProgressUi();
      }
      if (data.visualIndexStatus) {
        state.visualIndex = data.visualIndexStatus;
        updateVisualIndexProgressUi();
      }
      const firstProj = (data.snapshot.projects || [])[0];
      selectProject(firstProj ? (firstProj.key || firstProj.name) : '__root__', '');
    } catch (err) {
      el.galleryEmptyState.textContent = `初始化失败：${err.message}`;
      el.galleryEmptyState.classList.remove('hidden');
    }
  }

  boot();
})();
