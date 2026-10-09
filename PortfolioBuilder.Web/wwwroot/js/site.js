/* ===================================================
   Portfolio Builder — Site-wide JS Utilities
   =================================================== */

// ── Auto-close mobile sidebar on nav click ──
document.querySelectorAll('#sidebar .nav-link').forEach(link => {
  link.addEventListener('click', () => {
    if (window.innerWidth < 768) {
      document.getElementById('sidebar').classList.remove('open');
    }
  });
});

// ── Tooltip initialization ──
document.addEventListener('DOMContentLoaded', () => {
  if (typeof bootstrap !== 'undefined') {
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
      new bootstrap.Tooltip(el, { trigger: 'hover' });
    });
  }
});

// ── Format numbers with commas ──
function formatNumber(n) {
  return n.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
}

// ── Debounce ──
function debounce(fn, delay = 300) {
  let timer;
  return (...args) => { clearTimeout(timer); timer = setTimeout(() => fn(...args), delay); };
}

// ── Copy to clipboard with feedback ──
function copyToClipboard(text, label = 'Copied!') {
  navigator.clipboard.writeText(text).then(() => {
    Swal.fire({ icon: 'success', title: label, timer: 1200, showConfirmButton: false });
  });
}

// ── Table row highlight on hover ──
document.querySelectorAll('.pb-table tbody tr').forEach(row => {
  row.style.cursor = 'default';
});
