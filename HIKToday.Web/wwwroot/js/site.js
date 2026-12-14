(() => {
  const toastEl = document.getElementById('hik-toast');
  let toastTimer = null;

  function showToast(message) {
    if (!toastEl) return;
    toastEl.textContent = message;
    toastEl.classList.add('show');
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => {
      toastEl.classList.remove('show');
    }, 1800);
  }

  document.addEventListener('submit', async (event) => {
    const form = event.target.closest('.hik-rsvp-form');
    if (!form) return;

    event.preventDefault();
    const wrapper = form.closest('.hik-rsvp-switch');
    if (!wrapper) {
      form.submit();
      return;
    }

    const responseInput = form.querySelector('input[name="response"]');
    const nextState = responseInput ? responseInput.value : 'Going';
    const prevState = wrapper.getAttribute('data-state') || 'Going';
    const countEl = wrapper.querySelector('.hik-going-count');
    const prevCount = countEl ? parseInt(countEl.textContent || '0', 10) : 0;

    if (prevState !== nextState && countEl) {
      const delta = nextState === 'Going' ? 1 : -1;
      countEl.textContent = String(Math.max(0, prevCount + delta));
    }

    wrapper.setAttribute('data-state', nextState);
    wrapper.querySelectorAll('.hik-rsvp-btn').forEach((btn) => {
      const btnResponse = btn.closest('form')?.querySelector('input[name="response"]')?.value;
      btn.classList.toggle('active', btnResponse === nextState);
    });

    try {
      const res = await fetch(form.action, {
        method: 'POST',
        body: new FormData(form),
        headers: {
          'X-Requested-With': 'XMLHttpRequest',
          'Accept': 'application/json'
        }
      });

      if (!res.ok) {
        throw new Error('RSVP request failed');
      }

      const data = await res.json();
      if (countEl && typeof data.goingCount === 'number') {
        countEl.textContent = String(data.goingCount);
      }
      if (navigator.vibrate) {
        navigator.vibrate(10);
      }
      const goingMsg = wrapper.getAttribute('data-toast-going') || "You're going";
      const notGoingMsg = wrapper.getAttribute('data-toast-notgoing') || "Got it, you can't make it";
      showToast(nextState === 'Going' ? goingMsg : notGoingMsg);
    } catch {
      wrapper.setAttribute('data-state', prevState);
      if (countEl) countEl.textContent = String(prevCount);
      form.submit();
    }
  });

  document.addEventListener('click', (event) => {
    const toggle = event.target.closest('.hik-chip-icon');
    if (!toggle) return;
    const drawer = document.getElementById('hik-search-drawer');
    if (!drawer) return;

    const isOpen = drawer.classList.toggle('open');
    toggle.classList.toggle('active', isOpen);
    toggle.setAttribute('aria-expanded', isOpen ? 'true' : 'false');
    if (isOpen) {
      const input = drawer.querySelector('input[type="search"]');
      if (input) input.focus();
    }
  });
})();
