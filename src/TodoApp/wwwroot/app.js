const list = document.querySelector("#todos");
const form = document.querySelector("#add-form");
const titleInput = document.querySelector("#title");
const error = document.querySelector("#error");

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  error.textContent = "";
  const response = await send("/api/todos", "POST", { title: titleInput.value });
  if (!response.ok) {
    const body = await response.json();
    error.textContent = body.error ?? "Could not add that todo.";
    return;
  }
  titleInput.value = "";
  await load();
});

async function load() {
  const response = await fetch("/api/todos");
  const items = await response.json();
  list.replaceChildren();
  if (items.length === 0) {
    const empty = document.createElement("li");
    empty.className = "empty";
    empty.textContent = "Nothing to do yet.";
    list.append(empty);
    return;
  }
  for (const item of items) {
    list.append(renderItem(item));
  }
}

function renderItem(item) {
  const li = document.createElement("li");
  if (item.isComplete) {
    li.classList.add("complete");
  }

  const checkbox = document.createElement("input");
  checkbox.type = "checkbox";
  checkbox.checked = item.isComplete;
  checkbox.setAttribute("aria-label", `Mark ${item.title} complete`);
  checkbox.addEventListener("change", async () => {
    const response = await send(`/api/todos/${item.id}`, "PATCH", { isComplete: checkbox.checked });
    if (response.ok) {
      await load();
    }
  });

  const title = document.createElement("span");
  title.textContent = item.title;

  const remove = document.createElement("button");
  remove.type = "button";
  remove.textContent = "Delete";
  remove.addEventListener("click", async () => {
    const response = await send(`/api/todos/${item.id}`, "DELETE");
    if (response.ok) {
      await load();
    }
  });

  li.append(checkbox, title, remove);
  return li;
}

async function send(url, method, body) {
  return fetch(url, {
    method,
    headers: body ? { "Content-Type": "application/json" } : undefined,
    body: body ? JSON.stringify(body) : undefined
  });
}

load();
