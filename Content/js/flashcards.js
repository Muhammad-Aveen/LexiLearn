/* LexiLearn - flashcards.js : runs one flashcard session in the browser, then sends the ratings to the server */
(function () {
  'use strict';
  document.addEventListener('DOMContentLoaded', function () {
    var root = document.getElementById('fcRoot') || document.querySelector('.fc');
    var dataEl = document.getElementById('fcData');
    if (!root || !dataEl) return;

    var cards = JSON.parse(dataEl.textContent);
    var queue = cards.slice();
    var results = {};        // card id -> first rating ("again", "good" or "easy")
    var tries = {};          // card id -> times shown
    var total = cards.length, done = 0, current = null, flipped = false;

    var el = function (id) { return document.getElementById(id); };
    var card = el('fcCard'), front = el('fcFront'), back = el('fcBack'), rate = el('fcRate');

    function render() {
      current = queue[0];
      flipped = false;
      el('fcWord').textContent = current.w;
      el('fcWord').setAttribute('lang', current.lang);
      el('fcPron').textContent = current.p;
      el('fcMeaning').textContent = current.t;
      el('fcBox').textContent = 'Box ' + current.box + ' of 5';
      el('fcCount').textContent = 'Card ' + Math.min(done + 1, total) + ' of ' + total;
      el('fcBar').style.width = Math.round(done * 100 / total) + '%';
      var ex = el('fcEx');
      ex.innerHTML = '';
      if (current.e) {
        var s = document.createElement('div'); s.textContent = current.e; ex.appendChild(s);
        if (current.et) { var tr = document.createElement('small'); tr.textContent = current.et; ex.appendChild(tr); }
      }
      front.hidden = false; back.hidden = true; rate.hidden = true;
      el('fcNote').textContent = '';
      card.setAttribute('aria-label', 'Card. Press to see the meaning.');
    }

    function flip() {
      if (flipped || !current) return;
      flipped = true;
      front.hidden = true; back.hidden = false; rate.hidden = false;
      card.setAttribute('aria-label', 'Meaning shown. Choose Again, Good or Easy.');
    }

    function finish() {
      var parts = [];
      for (var id in results) { if (results.hasOwnProperty(id)) parts.push(id + ':' + results[id]); }
      document.getElementById(root.getAttribute('data-results')).value = parts.join(',');
      el('fcCount').textContent = 'Saving your session...';
      document.getElementById(root.getAttribute('data-btn')).click();
    }

    function answer(rating) {
      if (!flipped || !current) return;
      var id = current.id;
      if (!results.hasOwnProperty(id)) results[id] = rating;
      tries[id] = (tries[id] || 0) + 1;
      queue.shift();
      if (rating === 'again' && tries[id] < 3) {
        queue.push(current);           // show it again later in this session
      } else {
        done++;
      }
      if (queue.length === 0) finish(); else render();
    }

    card.addEventListener('click', flip);
    el('fcListen').addEventListener('click', function (e) {
      e.stopPropagation();
      LexiLearn.speak(current.w, current.lang, el('fcNote'));
    });
    Array.prototype.forEach.call(rate.querySelectorAll('button'), function (b) {
      b.addEventListener('click', function () { answer(b.getAttribute('data-rate')); });
    });
    document.addEventListener('keydown', function (e) {
      if (!current || e.target.tagName === 'INPUT' || e.target.tagName === 'TEXTAREA') return;
      if (e.key === ' ' || e.key === 'Enter') { if (e.target === card || e.target === document.body) { e.preventDefault(); flip(); } }
      else if (flipped && e.key === '1') answer('again');
      else if (flipped && e.key === '2') answer('good');
      else if (flipped && e.key === '3') answer('easy');
    });

    render();
  });
})();
