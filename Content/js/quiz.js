/* LexiLearn - quiz.js : countdown for timed quizzes. When time runs out the answers given so far are submitted. */
(function () {
  'use strict';
  document.addEventListener('DOMContentLoaded', function () {
    var timer = document.querySelector('.quiz-timer[data-seconds]');
    if (!timer) return;
    var left = parseInt(timer.getAttribute('data-seconds'), 10) || 0;
    var button = document.getElementById(timer.getAttribute('data-btn'));

    function paint() {
      var m = Math.floor(left / 60), s = left % 60;
      timer.textContent = m + ':' + (s < 10 ? '0' : '') + s;
      timer.className = 'quiz-timer' + (left <= 30 ? ' low' : '');
    }
    paint();
    var id = window.setInterval(function () {
      left--;
      paint();
      if (left <= 0) {
        window.clearInterval(id);
        timer.textContent = 'Time is up';
        if (button) button.click();
      }
    }, 1000);
  });
})();
