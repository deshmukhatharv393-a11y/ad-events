const { useState, useEffect } = React;

function getToken() {
  return sessionStorage.getItem('token');
}

function errorText(data) {
  if (!data) return 'Request failed.';
  if (data.detail) return data.detail;
  if (data.error) return data.error;
  if (Array.isArray(data.errors)) return data.errors.join(' ');
  if (data.errors && typeof data.errors === 'object') return Object.values(data.errors).flat().join(' ');
  return data.title || 'Request failed.';
}

async function api(path, { method = 'GET', body } = {}) {
  const token = getToken();
  const res = await fetch('/api' + path, {
    method,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: 'Bearer ' + token } : {})
    },
    body: body ? JSON.stringify(body) : undefined
  });

  const text = await res.text();
  const data = text ? JSON.parse(text) : null;

  if (res.status === 401 && token) {          // token expired: start again
    sessionStorage.clear();
    location.reload();
  }
  if (!res.ok) throw new Error(errorText(data));
  return data;
}

// The server sends UTC times without a "Z", so add it before showing local time.
function formatDate(value) {
  const utc = /Z|[+-]\d\d:\d\d$/.test(value) ? value : value + 'Z';
  return new Date(utc).toLocaleString();
}
