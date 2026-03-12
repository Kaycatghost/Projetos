const taskInput = document.getElementById('task-input');
const addTaskForm = document.getElementById('add-task-form');
const taskListItems = document.getElementById('task-list-items');

addTaskForm.addEventListener('submit', addTask);

function addTask(event) {
  event.preventDefault();
  const taskText = taskInput.value.trim();
  if (taskText !== '') {
    const listItem = document.createElement('li');
    listItem.innerHTML = `
      <span>${taskText}</span>
      <div class="task-actions">
        <button class="done-button">Concluída</button>
        <button class="delete-button">Excluir</button>
      </div>
      <input type="date" class="due-date" />
      <input type="time" class="due-time" />
    `;
    taskListItems.appendChild(listItem);
    taskInput.value = '';

    const doneButton = listItem.querySelector('.done-button');
    const deleteButton = listItem.querySelector('.delete-button');
    const dueDateInput = listItem.querySelector('.due-date');
    const dueTimeInput = listItem.querySelector('.due-time');

    doneButton.addEventListener('click', markTaskAsDone);
    deleteButton.addEventListener('click', deleteTask);
    dueDateInput.addEventListener('change', setDueDate);
    dueTimeInput.addEventListener('change', setDueTime);
  }
}

function markTaskAsDone() {
  this.parentElement.parentElement.classList.toggle('done');
}

function deleteTask() {
  const listItem = this.parentElement.parentElement;
  taskListItems.removeChild(listItem);
}

function setDueDate() {
  this.parentElement.parentElement.dataset.dueDate = this.value;
}

function setDueTime() {
  this.parentElement.parentElement.dataset.dueTime = this.value;
}