/* LexiLearn - games.js : Match Pairs, Sentence Builder, Listening Challenge, Speed Round and Daily Challenge.
   The browser runs the game and reports the score; the server works out the XP. */
(function () {
  'use strict';
  document.addEventListener('DOMContentLoaded', function () {
    var root = document.querySelector('.game');
    var dataEl = document.getElementById('gameData');
    if (!root || !dataEl) return;

    var data = JSON.parse(dataEl.textContent);
    var game = data.game, lang = data.lang;
    var intro = document.getElementById('gameIntro');
    var stage = document.getElementById('gameStage');
    var note = document.getElementById('gameNote');

    /* ---------- helpers ---------- */
    function el(tag, cls, text) {
      var n = document.createElement(tag);
      if (cls) n.className = cls;
      if (text !== undefined) n.textContent = text;
      return n;
    }
    function shuffle(a) {
      a = a.slice();
      for (var i = a.length - 1; i > 0; i--) {
        var j = Math.floor(Math.random() * (i + 1));
        var t = a[i]; a[i] = a[j]; a[j] = t;
      }
      return a;
    }
    function shake(n) { n.classList.remove('shake'); void n.offsetWidth; n.classList.add('shake'); }
    function say(text) { LexiLearn.speak(text, lang, note); }
    function clear() { stage.innerHTML = ''; }

    function finishGame(score, total) {
      document.getElementById(root.getAttribute('data-score')).value = score;
      document.getElementById(root.getAttribute('data-total')).value = total;
      stage.innerHTML = '';
      stage.appendChild(el('p', 'muted', 'Saving your result...'));
      document.getElementById(root.getAttribute('data-btn')).click();
    }

    /* ---------- MATCH PAIRS ---------- */
    function startMatch() {
      var items = data.items, n = items.length;
      var mistakes = 0, matched = 0, selected = null;
      clear();
      var info = el('div', 'game-info');
      var mistakeLabel = el('span', '', 'Mistakes: 0');
      var leftLabel = el('span', '', 'Pairs left: ' + n);
      info.appendChild(mistakeLabel); info.appendChild(leftLabel);
      stage.appendChild(info);

      var cols = el('div', 'match-cols');
      var colA = el('div', 'match-col'), colB = el('div', 'match-col');
      cols.appendChild(colA); cols.appendChild(colB);
      stage.appendChild(cols);

      function makeTile(text, id, side) {
        var b = el('button', 'tile', text);
        b.type = 'button';
        b.setAttribute('data-id', id);
        b.setAttribute('data-side', side);
        if (side === 'w') b.setAttribute('lang', lang);
        b.addEventListener('click', function () { choose(b); });
        return b;
      }
      shuffle(items).forEach(function (it) { colA.appendChild(makeTile(it.w, it.id, 'w')); });
      shuffle(items).forEach(function (it) { colB.appendChild(makeTile(it.t, it.id, 't')); });

      function choose(tile) {
        if (tile.disabled) return;
        if (tile.getAttribute('data-side') === 'w') say(tile.textContent);
        if (!selected) { selected = tile; tile.classList.add('sel'); return; }
        if (selected === tile) { tile.classList.remove('sel'); selected = null; return; }
        if (selected.getAttribute('data-side') === tile.getAttribute('data-side')) {
          selected.classList.remove('sel'); selected = tile; tile.classList.add('sel'); return;
        }
        var first = selected; selected = null;
        first.classList.remove('sel');
        if (first.getAttribute('data-id') === tile.getAttribute('data-id')) {
          first.classList.add('ok'); tile.classList.add('ok');
          first.disabled = true; tile.disabled = true;
          matched++;
          leftLabel.textContent = 'Pairs left: ' + (n - matched);
          if (matched === n) {
            var accuracy = Math.round(100 * n / (n + mistakes));
            window.setTimeout(function () { finishGame(accuracy, 100); }, 600);
          }
        } else {
          mistakes++;
          mistakeLabel.textContent = 'Mistakes: ' + mistakes;
          first.classList.add('bad'); tile.classList.add('bad');
          shake(first); shake(tile);
          window.setTimeout(function () { first.classList.remove('bad'); tile.classList.remove('bad'); }, 450);
        }
      }
    }

    /* ---------- SENTENCE BUILDER ---------- */
    function tokenize(sentence) {
      sentence = sentence.trim();
      if (/^(zh|ja)/.test(lang)) {
        var toks = [];
        Array.from(sentence.replace(/\s+/g, '')).forEach(function (ch) {
          if (/[\u3002\uFF01\uFF1F\uFF0C\u3001.,!?]/.test(ch) && toks.length) toks[toks.length - 1] += ch;
          else toks.push(ch);
        });
        return toks;
      }
      return sentence.split(/\s+/);
    }

    function startSentence() {
      var items = data.items, index = 0, correct = 0;

      function showItem() {
        clear();
        var item = items[index];
        var tokens = tokenize(item.s);
        var order = shuffle(tokens), guard = 0;
        while (tokens.length > 1 && order.join('|') === tokens.join('|') && guard++ < 10) order = shuffle(tokens);
        var wrongTries = 0, locked = false;

        stage.appendChild(el('div', 'game-info', 'Sentence ' + (index + 1) + ' of ' + items.length));
        stage.appendChild(el('p', 'prompt-line', 'Build this sentence: "' + item.t + '"'));
        var answer = el('div', 'tiles answer-line');
        var bank = el('div', 'tiles bank');
        var feedback = el('p', 'feedback');
        feedback.setAttribute('aria-live', 'polite');
        stage.appendChild(answer); stage.appendChild(bank); stage.appendChild(feedback);

        function tile(text) {
          var b = el('button', 'tile', text);
          b.type = 'button';
          b.setAttribute('lang', lang);
          b.addEventListener('click', function () {
            if (locked) return;
            if (b.parentNode === bank) answer.appendChild(b); else bank.appendChild(b);
            feedback.textContent = '';
            answer.classList.remove('bad');
          });
          return b;
        }
        order.forEach(function (t) { bank.appendChild(tile(t)); });

        var bar = el('div', 'actions');
        var check = el('button', 'btn btn-coral', 'Check');
        var hear = el('button', 'btn btn-outline', 'Hear it');
        var next = el('button', 'btn btn-dark', index === items.length - 1 ? 'Finish' : 'Next');
        check.type = hear.type = next.type = 'button';
        next.hidden = true;
        bar.appendChild(check); bar.appendChild(hear); bar.appendChild(next);
        stage.appendChild(bar);

        hear.addEventListener('click', function () { say(item.s); });
        check.addEventListener('click', function () {
          if (locked) return;
          var built = Array.prototype.map.call(answer.children, function (c) { return c.textContent; });
          if (built.length !== tokens.length) { feedback.textContent = 'Use every piece first.'; shake(answer); return; }
          if (built.join('|') === tokens.join('|')) {
            if (wrongTries === 0) correct++;
            locked = true; answer.classList.add('ok');
            feedback.textContent = wrongTries === 0 ? 'Correct!' : 'Correct, but not on the first try.';
            check.hidden = true; next.hidden = false; next.focus();
          } else {
            wrongTries++;
            shake(answer); answer.classList.add('bad');
            if (wrongTries >= 2) {
              locked = true;
              feedback.textContent = 'The answer is: ' + (/^(zh|ja)/.test(lang) ? tokens.join('') : tokens.join(' '));
              check.hidden = true; next.hidden = false; next.focus();
            } else {
              feedback.textContent = 'Not quite. Try again.';
            }
          }
        });
        next.addEventListener('click', function () {
          index++;
          if (index >= items.length) finishGame(correct, 5); else showItem();
        });
      }
      showItem();
    }

    /* ---------- LISTENING / SPEED / DAILY (multiple choice) ---------- */
    function startChoice(mode) {
      var pool = data.pool, queue, total, i = 0, score = 0, answered = 0, locked = false;
      var timerId = null, endsAt = 0, timerBar = null, timerLabel = null, finished = false;

      if (mode === 'daily') {
        queue = data.questionIds.map(function (id) {
          for (var k = 0; k < pool.length; k++) if (pool[k].id === id) return pool[k];
          return pool[0];
        });
        total = queue.length;
      } else if (mode === 'listening') {
        queue = shuffle(pool).slice(0, 8);
        total = queue.length;
      } else {
        queue = shuffle(pool);
        total = 0;                       // speed round has no fixed length
      }

      function options(correct) {
        var wrong = shuffle(pool).filter(function (w) { return w.id !== correct.id && w.t !== correct.t; });
        var seen = {}, out = [];
        wrong.forEach(function (w) { if (out.length < 3 && !seen[w.t]) { seen[w.t] = true; out.push(w); } });
        return shuffle(out.concat([correct]));
      }

      function endSpeed() {
        if (finished) return;
        finished = true;
        window.clearInterval(timerId);
        finishGame(score, Math.max(answered, score, 1));
      }

      function startTimer() {
        endsAt = Date.now() + 60000;
        timerId = window.setInterval(function () {
          var left = Math.max(0, endsAt - Date.now());
          timerBar.style.width = (left / 600) + '%';
          timerLabel.textContent = Math.ceil(left / 1000) + 's';
          if (left <= 0) endSpeed();
        }, 200);
      }

      function showQuestion() {
        if (finished) return;
        clear();
        locked = false;
        if (mode !== 'speed' && i >= queue.length) { finished = true; finishGame(score, mode === 'daily' ? 5 : 8); return; }
        if (mode === 'speed' && i >= queue.length) { queue = queue.concat(shuffle(pool)); }
        var q = queue[i];

        var head = el('div', 'game-info');
        head.appendChild(el('span', '', mode === 'speed' ? 'Correct: ' + score : 'Question ' + (i + 1) + ' of ' + total));
        if (mode !== 'speed') head.appendChild(el('span', '', 'Score: ' + score));
        stage.appendChild(head);

        if (mode === 'speed') {
          var tb = el('div', 'bar'); timerBar = el('span', ''); timerBar.style.width = '100%'; tb.appendChild(timerBar);
          timerLabel = el('div', 'timer-label', '60s');
          stage.appendChild(timerLabel); stage.appendChild(tb);
        }

        var prompt = el('div', 'choice-prompt');
        if (mode === 'listening') {
          var play = el('button', 'btn btn-mint', 'Play the word again');
          play.type = 'button';
          play.addEventListener('click', function () { say(q.w); });
          prompt.appendChild(el('p', 'prompt-line', 'What does this word mean?'));
          prompt.appendChild(play);
          window.setTimeout(function () { say(q.w); }, 150);
        } else {
          var wordEl = el('div', 'fc-word choice-word', q.w);
          wordEl.setAttribute('lang', lang);
          prompt.appendChild(wordEl);
          if (q.p) prompt.appendChild(el('div', 'choice-pron', q.p));
          var hear = el('button', 'btn btn-outline btn-sm', 'Listen');
          hear.type = 'button';
          hear.addEventListener('click', function () { say(q.w); });
          prompt.appendChild(hear);
        }
        stage.appendChild(prompt);

        var list = el('div', 'choices');
        options(q).forEach(function (opt) {
          var b = el('button', 'tile choice', opt.t);
          b.type = 'button';
          b.addEventListener('click', function () {
            if (locked) return;
            locked = true;
            answered++;
            var right = opt.id === q.id;
            if (right) score++;
            b.classList.add(right ? 'ok' : 'bad');
            if (!right) {
              shake(b);
              Array.prototype.forEach.call(list.children, function (c) { if (c.textContent === q.t) c.classList.add('ok'); });
            }
            var wait = mode === 'speed' ? 350 : 1000;
            window.setTimeout(function () { i++; showQuestion(); }, wait);
          });
          list.appendChild(b);
        });
        stage.appendChild(list);
      }

      if (mode === 'speed') {
        showQuestion();
        startTimer();     // the timer reads timerBar/timerLabel, which always point at the newest elements
      } else {
        showQuestion();
      }
    }

    var starters = {
      match: startMatch,
      sentence: startSentence,
      listening: function () { startChoice('listening'); },
      speed: function () { startChoice('speed'); },
      daily: function () { startChoice('daily'); }
    };

    document.getElementById('gameStart').addEventListener('click', function () {
      intro.hidden = true;
      stage.hidden = false;
      if (starters[game]) starters[game]();
    });
  });
})();
