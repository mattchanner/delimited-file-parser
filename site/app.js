// The "Feed it a file" demo and the copy button.
// The sample files and their results are in demo-data.js, written by samples/SiteDemo from the real parser.
(() => {
  "use strict";

  const escapeHtml = (text) =>
    text.replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[c]);

  // Copy buttons
  for (const button of document.querySelectorAll("[data-copy]")) {
    button.addEventListener("click", async () => {
      const text = document.getElementById(button.dataset.copy).textContent;
      try {
        await navigator.clipboard.writeText(text);
        button.textContent = "Copied";
      } catch {
        button.textContent = "Press Ctrl+C";
        const range = document.createRange();
        range.selectNodeContents(document.getElementById(button.dataset.copy));
        getSelection().removeAllRanges();
        getSelection().addRange(range);
      }
      setTimeout(() => (button.textContent = "Copy"), 2000);
    });
  }

  const data = window.demoData;
  const samples = document.getElementById("samples");
  if (!data || !samples) {
    document.getElementById("demo")?.setAttribute("hidden", "");
    return;
  }

  const el = (id) => document.getElementById(id);

  // Splits the file into display lines, marking delimiters and quoted text. It follows the parser's rules
  // (a quote only opens a quoted field at the start of a field) so the picture matches what was parsed.
  function renderCsv(csv, delimiter, quote) {
    const lines = [[]];
    let run = "";
    let runClass = "";
    let state = "start"; // start | plain | quoted | closing

    const flush = () => {
      if (run) lines[lines.length - 1].push(runClass ? `<span class="${runClass}">${escapeHtml(run)}</span>` : escapeHtml(run));
      run = "";
    };
    const append = (ch, cls) => {
      if (cls !== runClass) {
        flush();
        runClass = cls;
      }
      run += ch;
    };

    for (const ch of csv.replace(/\r\n?/g, "\n")) {
      if (ch === "\n") {
        flush();
        lines.push([]);
        if (state !== "quoted") state = "start";
        continue;
      }

      if (state === "quoted") {
        append(ch, "quoted");
        if (ch === quote) state = "closing";
        continue;
      }

      if (state === "closing" && ch === quote) {
        append(ch, "quoted"); // a doubled quote: still inside the field
        state = "quoted";
        continue;
      }

      if (ch === delimiter) {
        flush();
        lines[lines.length - 1].push(`<span class="delim">${escapeHtml(ch)}</span>`);
        runClass = "";
        state = "start";
      } else if (state === "start" && ch === quote) {
        append(ch, "quoted");
        state = "quoted";
      } else {
        append(ch, "");
        if (state === "start" && ch.trim()) state = "plain";
      }
    }
    flush();

    return lines
      .map((parts, i) => `<span class="line${i === 0 ? " is-header" : ""}" data-line="${i + 1}">${parts.join("")}</span>`)
      .join("");
  }

  // A little C# colouring for the record class
  function renderSource(source, typeName) {
    const pattern = new RegExp(
      [
        /("(?:[^"\\]|\\.)*"|'(?:[^'\\]|\\.)')/.source, // strings and chars
        /(\[[A-Za-z]+(?:\((?:[^()"]|"(?:[^"\\]|\\.)*")*\))?\])/.source, // attributes
        /\b(public|class|get|set|string|decimal|int|bool|new)\b/.source, // keywords
        `\\b(DateTime|${typeName})\\b`, // types
      ].join("|"),
      "g",
    );

    let html = "";
    let last = 0;
    for (const match of source.matchAll(pattern)) {
      html += escapeHtml(source.slice(last, match.index));
      const cls = match[1] ? "st" : match[2] ? "at" : match[3] ? "kw" : "ty";
      html += `<span class="${cls}">${escapeHtml(match[0])}</span>`;
      last = match.index + match[0].length;
    }
    return html + escapeHtml(source.slice(last));
  }

  function renderObject(recordName, values) {
    const props = values
      .map((v) => {
        const value = v.value === "null" ? `<span class="null">null</span>` : escapeHtml(v.value);
        return `<span class="nm">${escapeHtml(v.name)}</span> = ${value}`;
      })
      .join(", ");
    return `<span class="ty">${escapeHtml(recordName)}</span> { ${props} }`;
  }

  // Lights up the file lines a result came from: from its line up to the line before the next result
  function lightLines(row, on) {
    const start = Number(row.dataset.from);
    const end = Number(row.dataset.to);
    for (let n = start; n <= end; n++) {
      const line = el("csv").querySelector(`[data-line="${n}"]`);
      line?.classList.toggle("is-lit", on);
      line?.classList.toggle("has-error", on && row.classList.contains("has-error"));
    }
  }

  function show(scenario) {
    for (const button of samples.querySelectorAll("button")) {
      button.setAttribute("aria-pressed", String(button.dataset.id === scenario.id));
    }

    el("blurb").textContent = scenario.blurb;
    el("file-name").textContent = scenario.fileName;
    el("csv").innerHTML = renderCsv(scenario.csv, scenario.delimiter, scenario.quote);
    el("record-name").textContent = scenario.recordName;
    el("record-source").innerHTML = renderSource(scenario.recordSource, scenario.recordName);

    const lineCount = scenario.csv.split("\n").length;
    const failed = scenario.rows.filter((r) => !r.success).length;
    const rowWord = scenario.rows.length === 1 ? "row" : "rows";
    el("tally").textContent =
      failed === 0 ? `${scenario.rows.length} ${rowWord}, all good` : `${scenario.rows.length} ${rowWord}, ${failed} with errors`;

    el("rows").innerHTML = scenario.rows
      .map((row, i) => {
        const next = scenario.rows[i + 1];
        const to = next ? next.lineNumber - 1 : lineCount;
        const errors = row.errors.length
          ? `<ul class="row-errors">${row.errors
              .map((e) => `<li>${escapeHtml(e.message)} <span class="column">(${escapeHtml(e.column)})</span></li>`)
              .join("")}</ul>`
          : "";
        const status = row.success ? "parsed" : "has errors";
        return `<li class="row${row.success ? "" : " has-error"}" style="--i: ${i}" tabindex="0"
                    data-from="${row.lineNumber}" data-to="${to}"
                    aria-label="Line ${row.lineNumber}, ${status}">
            <span class="row-line">line ${row.lineNumber}</span>
            <p class="row-object">${renderObject(scenario.recordName, row.values)}</p>
            ${errors}
          </li>`;
      })
      .join("");

    for (const row of el("rows").children) {
      row.addEventListener("mouseenter", () => lightLines(row, true));
      row.addEventListener("mouseleave", () => lightLines(row, false));
      row.addEventListener("focus", () => lightLines(row, true));
      row.addEventListener("blur", () => lightLines(row, false));
    }
  }

  samples.innerHTML = data.scenarios
    .map((s) => `<button type="button" class="sample" data-id="${s.id}" aria-pressed="false">${escapeHtml(s.label)}</button>`)
    .join("");

  for (const button of samples.querySelectorAll("button")) {
    button.addEventListener("click", () => show(data.scenarios.find((s) => s.id === button.dataset.id)));
  }

  show(data.scenarios.find((s) => s.id === "bad-number") ?? data.scenarios[0]);

  // The "one bad value" report shows the real errors from the same sample
  const badNumber = data.scenarios.find((s) => s.id === "bad-number");
  const report = document.querySelector(".report");
  if (badNumber && report) {
    report.innerHTML = badNumber.rows
      .flatMap((row) =>
        row.errors.map(
          (e) => `<li><span class="report-line">Line ${row.lineNumber}</span> ${escapeHtml(e.message)}</li>`,
        ),
      )
      .join("");
  }
})();
