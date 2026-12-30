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

    const eventId = wrapper.getAttribute('data-event-id');
    const heroCountEl = eventId
      ? document.querySelector(`.hik-hero-count[data-hero-event-id="${eventId}"]`)
      : null;

    const responseInput = form.querySelector('input[name="response"]');
    const nextState = responseInput ? responseInput.value : 'Going';
    const prevState = wrapper.getAttribute('data-state') || 'Going';
    const countEl = wrapper.querySelector('.hik-going-count');
    const prevCount = countEl ? parseInt(countEl.textContent || '0', 10) : 0;

    if (prevState !== nextState && countEl) {
      const delta = nextState === 'Going' ? 1 : -1;
      const optimistic = Math.max(0, prevCount + delta);
      countEl.textContent = String(optimistic);
      if (heroCountEl) heroCountEl.textContent = String(optimistic);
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
      if (typeof data.goingCount === 'number') {
        if (countEl) countEl.textContent = String(data.goingCount);
        if (heroCountEl) heroCountEl.textContent = String(data.goingCount);
      }
      if (navigator.vibrate) {
        navigator.vibrate(10);
      }
      const goingMsg = wrapper.getAttribute('data-toast-going') || "You're going";
      const notGoingMsg = wrapper.getAttribute('data-toast-notgoing') || "Got it, you're out for this one";
      showToast(nextState === 'Going' ? goingMsg : notGoingMsg);
    } catch {
      wrapper.setAttribute('data-state', prevState);
      if (countEl) countEl.textContent = String(prevCount);
      if (heroCountEl) heroCountEl.textContent = String(prevCount);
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

  // Live attendance sync every 3 seconds so class taps appear in real time
  if (document.querySelector('.hik-rsvp-switch') || document.querySelector('.hik-hero-count')) {
    setInterval(async () => {
      if (document.visibilityState !== 'visible') return;
      try {
        const res = await fetch('/api/schedule/today', { cache: 'no-store' });
        if (!res.ok) return;
        const events = await res.json();
        if (!Array.isArray(events)) return;
        events.forEach((ev) => {
          const cardCount = document.querySelector(`.hik-rsvp-switch[data-event-id="${ev.id}"] .hik-going-count`);
          if (cardCount && typeof ev.goingCount === 'number') {
            cardCount.textContent = String(ev.goingCount);
          }
          const heroCount = document.querySelector(`.hik-hero-count[data-hero-event-id="${ev.id}"]`);
          if (heroCount && typeof ev.goingCount === 'number') {
            heroCount.textContent = String(ev.goingCount);
          }
        });
      } catch {
        // Ignore transient network errors during live polling
      }
    }, 3000);
  }

  // Show Location / address input when "Offsite / Non-football" is selected
  const pitchSelect = document.getElementById('hik-pitch-select');
  const customLocationWrap = document.getElementById('hik-custom-location-wrap');
  if (pitchSelect && customLocationWrap) {
    const syncCustomLocation = () => {
      const selectedText = pitchSelect.options[pitchSelect.selectedIndex]?.text || '';
      const input = customLocationWrap.querySelector('input');
      const isOffsite = selectedText.toLowerCase().includes('offsite');
      const hasValue = input && input.value.trim().length > 0;
      customLocationWrap.style.display = (isOffsite || hasValue) ? '' : 'none';
    };
    pitchSelect.addEventListener('change', syncCustomLocation);
    syncCustomLocation();
  }
})();
