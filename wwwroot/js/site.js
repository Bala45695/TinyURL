async function loadPublicUrls(term = "") {
    const resp = await fetch(`/api/urls?search=${encodeURIComponent(term)}`);
    const items = await resp.json();

    const list = document.getElementById('urlList');
    list.innerHTML = "";

    items.forEach(u => {
        const div = document.createElement('div');
        div.className = 'url-item';
        div.innerHTML = `
            <div class="url-row">
                <div class="url-info">
                    <a href="${u.shortUrl}" class="short-url" target="_blank">${u.shortUrl}</a>
                    <div class="original-url">${u.originalUrl}</div>
                </div>
                <div class="url-actions">
                    <button type="button" class="copy-btn" onclick="copyToClipboard('${u.shortUrl}')">Copy</button>
                    <span class="clicks">${u.clickCount} clicks</span>
                    <button type="button" class="delete-btn" onclick="deleteUrl('${u.shortCode}')">Delete</button>
                </div>
            </div>`;
        list.appendChild(div);
    });
}

window.addEventListener('DOMContentLoaded', () => loadPublicUrls());

document.getElementById('searchInput').addEventListener('input', function () {
    loadPublicUrls(this.value);
});

async function deleteUrl(code) {
    if (!confirm('Delete?')) return;
    const resp = await fetch(`/api/urls/${code}`, { method: 'DELETE' });
    if (resp.ok) {
        showAlert('URL deleted successfully', 'success');
        loadPublicUrls(document.getElementById('searchInput').value);
    } else {
        showAlert('Delete failed', 'error');
    }
}
