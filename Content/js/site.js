/* LexiLearn - site.js : small client-side helpers (no libraries needed) */
(function () {
  'use strict';

  var LexiLearn = window.LexiLearn = window.LexiLearn || {};

  /* ---------- Speech: pronounce a word with the browser's built-in voices ---------- */
  LexiLearn.speak = function (text, lang, noteEl) {
    if (!('speechSynthesis' in window)) {
      if (noteEl) noteEl.textContent = 'Your browser cannot play spoken audio.';
      return;
    }
    var utter = new SpeechSynthesisUtterance(text);
    utter.lang = lang;
    utter.rate = 0.9;
    var voices = window.speechSynthesis.getVoices();
    var prefix = lang.split('-')[0].toLowerCase();
    var found = false;
    for (var i = 0; i < voices.length; i++) {
      if (voices[i].lang && voices[i].lang.toLowerCase().indexOf(prefix) === 0) { found = true; utter.voice = voices[i]; break; }
    }
    if (noteEl) {
      noteEl.textContent = (!found && voices.length > 0)
        ? 'This device has no voice installed for this language, so the sound may be off.'
        : '';
    }
    window.speechSynthesis.cancel();
    window.speechSynthesis.speak(utter);
  };

  /* ---------- Show / hide password ---------- */
  var toggles = document.querySelectorAll('[data-toggle-pw]');
  Array.prototype.forEach.call(toggles, function (btn) {
    btn.addEventListener('click', function () {
      var input = btn.parentNode.querySelector('input');
      if (!input) return;
      var show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      btn.textContent = show ? 'Hide' : 'Show';
    });
  });

  /* ---------- Password strength meter ---------- */
  function scorePassword(pw) {
    var score = 0;
    if (pw.length >= 8) score++;
    if (pw.length >= 12) score++;
    if (/[a-z]/.test(pw) && /[A-Z]/.test(pw)) score++;
    if (/\d/.test(pw)) score++;
    if (/[^A-Za-z0-9]/.test(pw)) score++;
    return Math.min(score, 4);
  }
  var meterInputs = document.querySelectorAll('input[data-strength]');
  Array.prototype.forEach.call(meterInputs, function (input) {
    var meter = document.getElementById(input.getAttribute('data-strength'));
    var label = document.getElementById(input.getAttribute('data-strength') + 'Label');
    if (!meter) return;
    var bar = meter.querySelector('span');
    var names = ['Too short', 'Weak', 'Okay', 'Good', 'Strong'];
    var colors = ['#B3261E', '#E0502B', '#C99A00', '#2BB6A3', '#0E7A6B'];
    var rules = document.getElementById(input.getAttribute('data-strength') + 'Rules');
    var paintRules = function (pw) {
      if (!rules) return;
      var tests = { len: pw.length >= 8 && pw.length <= 64, letter: /[A-Za-z]/.test(pw), digit: /\d/.test(pw) };
      Array.prototype.forEach.call(rules.querySelectorAll('li'), function (li) {
        li.className = tests[li.getAttribute('data-rule')] ? 'ok' : '';
      });
    };
    input.addEventListener('input', function () {
      var pw = input.value;
      paintRules(pw);
      if (!pw) { bar.style.width = '0'; if (label) label.textContent = ''; return; }
      var s = scorePassword(pw);
      bar.style.width = (20 + s * 20) + '%';
      bar.style.background = colors[s];
      if (label) label.textContent = names[s];
    });
  });

  /* ---------- OTP box: digits only ---------- */
  var otp = document.querySelector('.otp-input');
  if (otp) {
    otp.addEventListener('input', function () { otp.value = otp.value.replace(/\D/g, '').slice(0, 6); });
    otp.focus();
  }

  /* ---------- Resend countdown ---------- */
  var resend = document.getElementById('resendWrap');
  if (resend) {
    var left = parseInt(resend.getAttribute('data-seconds'), 10) || 0;
    var text = document.getElementById('resendText');
    var tick = function () {
      if (left > 0) {
        resend.className = 'resend is-waiting';
        if (text) text.textContent = 'You can request a new code in ' + left + 's.';
        left--;
        window.setTimeout(tick, 1000);
      } else {
        resend.className = 'resend';
        if (text) text.textContent = 'Did not get the code?';
      }
    };
    tick();
  }

  /* ---------- Home page flashcard preview ---------- */
  var demo = document.getElementById('demoCard');
  if (demo) {
    var answer = document.getElementById('demoAnswer');
    var note = document.getElementById('demoNote');
    document.getElementById('demoListen').addEventListener('click', function () {
      LexiLearn.speak('Selamat pagi', 'ms-MY', note);
    });
    document.getElementById('demoReveal').addEventListener('click', function () {
      answer.textContent = answer.textContent ? '' : 'Good morning';
    });
  }

  /* ---------- Mobile menu ---------- */
  var navToggle = document.getElementById('navToggle');
  var navMenu = document.getElementById('navMenu');
  if (navToggle && navMenu) {
    navToggle.addEventListener('click', function () {
      var open = navMenu.classList.toggle('open');
      navToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
      navToggle.textContent = open ? 'Close' : 'Menu';
    });
  }

  /* ---------- Listen buttons: any element with data-speak and data-lang ---------- */
  document.addEventListener('click', function (e) {
    var target = e.target;
    while (target && target !== document && !(target.getAttribute && target.getAttribute('data-speak'))) {
      target = target.parentNode;
    }
    if (!target || target === document) return;
    e.preventDefault();
    var noteId = target.getAttribute('data-note');
    var note = noteId ? document.getElementById(noteId) : null;
    LexiLearn.speak(target.getAttribute('data-speak'), target.getAttribute('data-lang') || 'en-US', note);
  });

  /* ---------- Visible feedback: shake and highlight wrong fields ---------- */
  function shake(el) {
    el.classList.remove('shake');
    void el.offsetWidth;            // restart the animation
    el.classList.add('shake');
  }
  function markInvalid(el) {
    el.classList.add('invalid');
    el.setAttribute('aria-invalid', 'true');
    shake(el);
  }
  // After a submit button is pressed, ASP.NET has already run its validators: highlight every failed field
  document.addEventListener('click', function (e) {
    var t = e.target;
    if (!t || t.tagName !== 'INPUT' || t.type !== 'submit') return;
    window.setTimeout(function () {
      if (typeof Page_Validators === 'undefined') return;
      var first = null;
      for (var i = 0; i < Page_Validators.length; i++) {
        var v = Page_Validators[i];
        if (v.isvalid === false && v.controltovalidate) {
          var ctl = document.getElementById(v.controltovalidate);
          if (ctl) { markInvalid(ctl); if (!first) first = ctl; }
        }
      }
      if (first && first.focus) first.focus();
    }, 0);
  }, false);
  // Typing in a field clears its red state
  document.addEventListener('input', function (e) {
    var t = e.target;
    if (t && t.classList) {
      t.classList.remove('invalid');
      t.classList.remove('has-error');
      t.removeAttribute('aria-invalid');
    }
  });

  /* ---------- "Do the two passwords match?" live check ---------- */
  var confirmBoxes = document.querySelectorAll('input[data-match]');
  Array.prototype.forEach.call(confirmBoxes, function (conf) {
    var other = document.getElementById(conf.getAttribute('data-match'));
    var field = conf.parentNode;
    while (field && field.className.indexOf('field') < 0) field = field.parentNode;
    var status = field ? field.querySelector('.match-status') : null;
    if (!other || !status) return;
    var check = function () {
      if (!conf.value) { status.className = 'match-status'; status.textContent = ''; return; }
      if (conf.value === other.value) {
        status.className = 'match-status good';
        status.textContent = 'Passwords match';
        conf.classList.remove('invalid');
      } else {
        status.className = 'match-status bad';
        status.textContent = 'Passwords do not match yet';
      }
    };
    conf.addEventListener('input', check);
    other.addEventListener('input', check);
    conf.addEventListener('blur', function () {
      if (conf.value && conf.value !== other.value) markInvalid(conf);
    });
  });

  /* ---------- Games hub: changing the course updates every game link ---------- */
  var courseSelect = document.querySelector('select[data-course-select]');
  if (courseSelect) {
    courseSelect.addEventListener('change', function () {
      var links = document.querySelectorAll('a[data-game-link]');
      Array.prototype.forEach.call(links, function (a) {
        a.href = a.href.replace(/course=\d+/, 'course=' + courseSelect.value);
      });
    });
  }

  /* ---------- Optional pop-up reminders (only while a LexiLearn tab is open) ---------- */
  var popupsSupported = 'Notification' in window;
  function popupsOn() {
    try { return window.localStorage.getItem('ll_popups') === '1' && Notification.permission === 'granted'; } catch (e) { return false; }
  }
  function showPopup(title, body) {
    try { new Notification(title, { body: body, tag: 'lexilearn-reminder' }); } catch (e) { /* ignore */ }
  }

  // Buttons on the profile page
  var bnOn = document.getElementById('bnOn');
  if (bnOn) {
    var status = document.getElementById('bnStatus');
    var say2 = function (text) { if (status) status.textContent = text; };
    var refresh = function () {
      if (!popupsSupported) { say2('This browser does not support pop-up notifications.'); return; }
      if (Notification.permission === 'denied') { say2('Pop-ups are blocked for this site in your browser settings.'); return; }
      say2(popupsOn() ? 'Pop-up reminders are ON in this browser.' : 'Pop-up reminders are off.');
    };
    bnOn.addEventListener('click', function () {
      if (!popupsSupported) { refresh(); return; }
      Notification.requestPermission().then(function (permission) {
        if (permission === 'granted') { try { window.localStorage.setItem('ll_popups', '1'); } catch (e) { } }
        refresh();
      });
    });
    document.getElementById('bnOff').addEventListener('click', function () {
      try { window.localStorage.setItem('ll_popups', '0'); } catch (e) { }
      refresh();
    });
    document.getElementById('bnTest').addEventListener('click', function () {
      if (popupsOn()) showPopup('LexiLearn', 'Pop-up reminders are working.'); else say2('Turn on pop-ups first.');
    });
    refresh();
  }

  // The reminder itself: at the member's reminder time, if they have not practised yet today
  var reminderBox = document.getElementById('reminderData');
  if (reminderBox && popupsSupported && reminderBox.getAttribute('data-enabled') === '1' &&
      reminderBox.getAttribute('data-practised') === '0' && popupsOn()) {
    var parts = (reminderBox.getAttribute('data-time') || '').split(':');
    if (parts.length === 2) {
      var now = new Date();
      var target = new Date(now.getFullYear(), now.getMonth(), now.getDate(), parseInt(parts[0], 10), parseInt(parts[1], 10), 0);
      var wait = target.getTime() - now.getTime();
      var todayKey = now.getFullYear() + '-' + (now.getMonth() + 1) + '-' + now.getDate();
      var fire = function () {
        try { if (window.localStorage.getItem('ll_popup_day') === todayKey) return; window.localStorage.setItem('ll_popup_day', todayKey); } catch (e) { }
        showPopup('Time to practise', 'Five minutes today keeps your streak alive.');
      };
      if (wait > 0 && wait < 12 * 3600 * 1000) window.setTimeout(fire, wait);
      else if (wait <= 0 && wait > -3 * 3600 * 1000) fire();
    }
  }
})();
