// Progress, practice mode and search. Pages are readable without this file.

const STORAGE_KEY = "whiteboard-ready:marks";
const LABELS = { known: "Known", review: "Review later" };

// Marks: { "csharp/some-question": "known" | "review" }

let marks = loadMarks();

function loadMarks() {
  try {
    return JSON.parse(localStorage.getItem(STORAGE_KEY)) ?? {};
  } catch {
    return {};
  }
}

function setMark(id, mark) {
  marks = loadMarks(); // another tab may have changed it
  if (mark) marks[id] = mark;
  else delete marks[id];
  try {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(marks));
  } catch {
    // Private mode: marks last until the page is closed.
  }
}

let indexRequest;
function loadIndex() {
  indexRequest ??= fetch("index.json").then(response => {
    if (!response.ok) throw new Error(`index.json returned ${response.status}`);
    return response.json();
  });
  return indexRequest;
}

function highlight(root) {
  root.querySelectorAll("pre code[class*='language-']").forEach(block => window.hljs?.highlightElement(block));
}

function levelBadge(level) {
  const badge = document.createElement("span");
  badge.className = `level level-${level}`;
  badge.textContent = level[0].toUpperCase() + level.slice(1);
  return badge;
}

// Topic page: show the mark next to each question

document.querySelectorAll("[data-question]").forEach(item => {
  const mark = marks[item.dataset.question];
  if (!mark) return;
  const label = item.querySelector("[data-mark-label]");
  label.textContent = LABELS[mark];
  label.classList.add(`mark-${mark}`);
});

// Question page: toggle the mark

const questionPage = document.querySelector("[data-question-page]");
if (questionPage) {
  const id = questionPage.dataset.questionPage;
  const buttons = [...questionPage.querySelectorAll("[data-mark]")];
  const refresh = () => buttons.forEach(b => b.setAttribute("aria-pressed", String(marks[id] === b.dataset.mark)));
  buttons.forEach(button => {
    button.hidden = false;
    button.addEventListener("click", () => {
      setMark(id, marks[id] === button.dataset.mark ? null : button.dataset.mark);
      refresh();
    });
  });
  refresh();
  highlight(questionPage);
}

// Home page: known questions per topic. Counted from the index so renamed questions do not inflate it.

async function refreshKnownCounts() {
  const labels = document.querySelectorAll("[data-progress]");
  if (labels.length === 0) return;
  const questions = await loadIndex();
  labels.forEach(label => {
    const inTopic = questions.filter(q => q.topic === label.dataset.progress);
    const known = inTopic.filter(q => marks[q.id] === "known").length;
    label.hidden = known === 0;
    label.textContent = `${known} known`;
    label.style.setProperty("--known", known / inTopic.length);
  });
}
refreshKnownCounts().catch(console.error);

// Practice card

const card = document.querySelector("[data-practice]");
if (card) startPractice(card).catch(console.error);

async function startPractice(card) {
  const find = name => card.querySelector(`[data-${name}]`);
  const title = find("title");
  const answer = find("answer");
  const reveal = find("reveal");
  const next = find("next");
  const status = find("status");
  const markButtons = [...card.querySelectorAll("[data-mark]")];
  const filters = document.querySelector("[data-practice-filters]");
  const questions = await loadIndex();
  let current = questions.find(q => q.id === card.dataset.id);

  if (filters) {
    const wanted = new URLSearchParams(location.search).get("topic");
    if (questions.some(q => q.topic === wanted)) filters.elements.topic.value = wanted;
    filters.addEventListener("change", () => pick(false));
    filters.addEventListener("submit", event => event.preventDefault());
  }

  function candidates() {
    if (!filters) return questions;
    const { topic, level, skipKnown } = filters.elements;
    return questions.filter(q =>
      (!topic.value || q.topic === topic.value) &&
      (!level.value || q.level === level.value) &&
      (!skipKnown.checked || marks[q.id] !== "known"));
  }

  function pick(moveFocus) {
    const pool = candidates();
    const others = pool.filter(q => q !== current);
    const choices = others.length > 0 ? others : pool;

    answer.hidden = true;
    answer.replaceChildren();
    markButtons.forEach(b => (b.hidden = true));
    reveal.hidden = choices.length === 0;
    next.hidden = choices.length === 0;
    find("level").hidden = find("topic").hidden = choices.length === 0;

    if (choices.length === 0) {
      current = null;
      title.textContent = "Nothing left to practice here";
      status.textContent = "Choose another topic or level, or include the ones you know.";
      return;
    }

    current = choices[Math.floor(Math.random() * choices.length)];
    title.textContent = current.title;
    find("level").replaceChildren(levelBadge(current.level));
    find("topic").textContent = current.topicTitle;
    find("topic").href = `topics/${current.topic}/`;
    reveal.href = `questions/${current.id}/`;
    status.textContent = filters ? `${pool.length} ${pool.length === 1 ? "question" : "questions"} in this selection` : "";
    if (moveFocus) title.focus();
  }

  reveal.addEventListener("click", async event => {
    if (event.ctrlKey || event.metaKey || event.shiftKey) return;
    event.preventDefault();
    const asked = current;
    try {
      const response = await fetch(reveal.href);
      if (!response.ok) throw new Error(`status ${response.status}`);
      const page = new DOMParser().parseFromString(await response.text(), "text/html");
      if (asked !== current) return; // moved on while loading
      answer.replaceChildren(...page.querySelector("[data-answer-source]").childNodes);
      answer.hidden = false;
      highlight(answer);
      reveal.hidden = true;
      markButtons.forEach(b => (b.hidden = false));
      markButtons[0].focus({ preventScroll: true });
    } catch {
      location.href = reveal.href;
    }
  });

  markButtons.forEach(button => button.addEventListener("click", () => {
    setMark(current.id, button.dataset.mark);
    refreshKnownCounts();
    pick(true);
  }));
  next.addEventListener("click", () => pick(true));

  pick(false);
}

// Search

const searchBox = document.querySelector("[data-search]");
if (searchBox) {
  const results = document.querySelector("[data-search-results]");
  const status = document.querySelector("[data-search-status]");
  const normalize = text => text.normalize("NFD").replace(/\p{M}/gu, "").toLowerCase();

  const search = async () => {
    try {
      const questions = await loadIndex();
      const words = normalize(searchBox.value).split(/\s+/).filter(Boolean);
      const found = words.length === 0 ? [] : questions.filter(q => {
        const text = normalize([q.title, q.summary, q.topicTitle, q.level, ...q.tags].join(" "));
        return words.every(word => text.includes(word));
      });
      results.replaceChildren(...found.map(q => {
        const item = document.createElement("li");
        const link = document.createElement("a");
        link.href = `questions/${q.id}/`;
        link.textContent = q.title;
        item.append(link, levelBadge(q.level));
        return item;
      }));
      status.textContent = words.length === 0 ? ""
        : found.length === 0 ? "No matches. Try fewer or shorter words."
        : `${found.length} ${found.length === 1 ? "match" : "matches"}`;
    } catch {
      status.textContent = "The question index did not load. Reload the page to try again.";
    }
  };
  searchBox.addEventListener("input", search);
  if (searchBox.value) search();
}
