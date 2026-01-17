const apiBase = 'https://localhost:5001/api/items';

async function fetchItems() {
  try {
    const res = await fetch(apiBase);
    const body = await res.json();
    return body.data || [];
  } catch (e) {
    console.error('Fetch items failed', e);
    return [];
  }
}

function render(items) {
  const list = document.getElementById('list');
  list.innerHTML = '';
  items.forEach(i => {
    const li = document.createElement('li');
    li.textContent = `${i.name} — ${i.quantity}`;
    list.appendChild(li);
  });
}

async function loadAndRender() {
  const items = await fetchItems();
  render(items);
}

// Debounced create to avoid excessive requests when user rapidly clicks
function debounce(fn, wait){
  let t;
  return function(...args){
    clearTimeout(t);
    t = setTimeout(()=> fn.apply(this,args), wait);
  }
}

async function createItem() {
  const name = document.getElementById('name').value;
  const quantity = parseInt(document.getElementById('quantity').value || '0', 10);
  const payload = { name, quantity };

  try {
    const res = await fetch(apiBase, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });
    if (!res.ok) {
      const body = await res.json();
      alert('Error: ' + JSON.stringify(body));
      return;
    }
    // refresh list
    loadAndRender();
  } catch (e) {
    console.error('Create failed', e);
  }
}

document.getElementById('create').addEventListener('click', debounce(createItem, 300));

// initial load
loadAndRender();
