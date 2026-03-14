window.addEventListener('load', () => {
  const topbarLink = document.querySelector('.swagger-ui .topbar-wrapper a');
  if (topbarLink) {
    topbarLink.style.display = 'none';
  }

  const info = document.querySelector('.swagger-ui .info');
  if (info) {
    const badge = document.createElement('div');
    badge.textContent = 'Student project version with custom branding';
    badge.style.margin = '10px 0 0 0';
    badge.style.padding = '8px 12px';
    badge.style.display = 'inline-block';
    badge.style.borderRadius = '999px';
    badge.style.background = '#dbeafe';
    badge.style.color = '#1e3a8a';
    badge.style.fontWeight = '600';
    info.prepend(badge);
  }
});
